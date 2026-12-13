using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using ClosedXML.Excel;

namespace TableReading
{
    public class TableReaderException : Exception
    {
        public TableReaderException(string message) : base(message) { }
    }

    public interface ITableReader<T>
    {
        ISourceConfig<T> FromCsv(string path);
        ISourceConfig<T> FromCsv(Stream stream);
        ISourceConfig<T> FromXlsx(string path);
        ISourceConfig<T> FromXlsx(Stream stream);
        IMapBuilder<T, R> Map<R>(Expression<Func<T, R>> selector);
        ITableReader<T> Validate(Func<T, bool> predicate, string errorMessage);
        IErrorsConfig<T> OnErrors();
        IConflictConfig<T> OnConflict<R>(Func<T, R> keySelector);
        List<T> ToList();
    }

    // методы, доступные после выбора источника
    public interface ISourceConfig<T> : ITableReader<T>
    {
        ISourceConfig<T> WithHeader();
        ISourceConfig<T> Delimiter(char delimiter);
        ISourceConfig<T> Encoding(System.Text.Encoding encoding);
    }

    public interface IErrorsConfig<T> : ITableReader<T>
    {
        ITableReader<T> StopOnFirstError();
        ITableReader<T> ThrowOnFirstError();
        ITableReader<T> SkipInvalidRows();
    }

    public interface IConflictConfig<T> : ITableReader<T>
    {
        ITableReader<T> SkipExisting();
        ITableReader<T> UpdateExisting();
        ITableReader<T> UpdateExisting(Func<T, T, T> transform);
        ITableReader<T> Fail();
    }

    // методы настройки конкретного поля после Map
    public interface IMapBuilder<T, R> : ITableReader<T>
    {
        IMapBuilder<T, R> FromColumn(string columnName);
        IMapBuilder<T, R> FromColumn(int index);
        IMapBuilder<T, R> Required();
        IMapBuilder<T, R> Default(R value);
        IMapBuilder<T, R> Convert(Func<string, R> converter);
        IMapBuilder<T, R> Validate(Predicate<R> predicate, string errorMessage);
        IMapBuilder<T, R> Validate(Func<R, T, bool> predicate, string errorMessage);
    }

    // единое состояние конфигурации и чтения
    public sealed class TableReaderCore<T> : ITableReader<T>, ISourceConfig<T>, IErrorsConfig<T>, IConflictConfig<T>
    {
        private enum SourceKind { None, Csv, Xlsx }
        private enum ErrorStrategy { Stop, Throw, Skip }
        private enum ConflictStrategy { None, Skip, Update, Merge, Fail }

        private SourceKind _kind = SourceKind.None;
        private string _path;
        private Stream _stream;
        private bool _useHeader;
        private char _delimiter = ',';
        private System.Text.Encoding _encoding = System.Text.Encoding.UTF8;
        private readonly List<FieldConfig<T>> _fields = new();
        private readonly List<(Func<T, bool> Check, string Message)> _recordChecks = new();
        private ErrorStrategy _errors = ErrorStrategy.Stop;
        private Func<T, object> _conflictKey;
        private ConflictStrategy _conflict = ConflictStrategy.None;
        private Func<T, T, T> _mergeConflict;

        public ISourceConfig<T> FromCsv(string path) { _kind = SourceKind.Csv; _path = path; return this; }
        public ISourceConfig<T> FromCsv(Stream stream) { _kind = SourceKind.Csv; _stream = stream; return this; }
        public ISourceConfig<T> FromXlsx(string path) { _kind = SourceKind.Xlsx; _path = path; return this; }
        public ISourceConfig<T> FromXlsx(Stream stream) { _kind = SourceKind.Xlsx; _stream = stream; return this; }

        public ISourceConfig<T> WithHeader() { _useHeader = true; return this; }
        public ISourceConfig<T> Delimiter(char delimiter) { _delimiter = delimiter; return this; }
        public ISourceConfig<T> Encoding(System.Text.Encoding encoding) { _encoding = encoding; return this; }

        // селектор x => x.Prop даёт имя свойства, которое заполняем при чтении
        public IMapBuilder<T, R> Map<R>(Expression<Func<T, R>> selector)
        {
            var body = selector.Body;
            while (body.NodeType == ExpressionType.Convert || body.NodeType == ExpressionType.ConvertChecked)
                body = ((UnaryExpression)body).Operand;

            var property = (PropertyInfo)((MemberExpression)body).Member;
            var field = new FieldConfig<T> { Property = property };
            _fields.Add(field);
            return new MapWrapper<T, R>(this, field);
        }

        // валидация записи целиком
        public ITableReader<T> Validate(Func<T, bool> predicate, string errorMessage)
        {
            _recordChecks.Add((predicate, errorMessage));
            return this;
        }

        public IErrorsConfig<T> OnErrors() => this;
        public ITableReader<T> StopOnFirstError() { _errors = ErrorStrategy.Stop; return this; }
        public ITableReader<T> ThrowOnFirstError() { _errors = ErrorStrategy.Throw; return this; }
        public ITableReader<T> SkipInvalidRows() { _errors = ErrorStrategy.Skip; return this; }

        public IConflictConfig<T> OnConflict<R>(Func<T, R> keySelector) { _conflictKey = x => keySelector(x); return this; }
        public ITableReader<T> SkipExisting() { _conflict = ConflictStrategy.Skip; return this; }
        public ITableReader<T> UpdateExisting() { _conflict = ConflictStrategy.Update; return this; }
        public ITableReader<T> UpdateExisting(Func<T, T, T> transform) { _conflict = ConflictStrategy.Merge; _mergeConflict = transform; return this; }
        public ITableReader<T> Fail() { _conflict = ConflictStrategy.Fail; return this; }

        public List<T> ToList()
        {
            if (_kind == SourceKind.None)
                throw new TableReaderException("Источник данных не задан");

            using ITableSource source = _kind == SourceKind.Csv
                ? new CsvSource(_path, _stream, _useHeader, _delimiter, _encoding)
                : (ITableSource)new XlsxSource(_path, _stream, _useHeader);

            Dictionary<string, int> columns = null;
            if (_useHeader)
            {
                columns = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
                for (int i = 0; i < source.Header.Count; i++)
                    if (!columns.ContainsKey(source.Header[i])) columns.Add(source.Header[i], i);
            }

            var result = new List<T>();
            var seenKeys = new Dictionary<object, int>();
            int rowIndex = 0;

            foreach (var row in source.ReadRows())
            {
                rowIndex++;
                var record = Activator.CreateInstance<T>();
                string error = null;

                // заполнение полей записи
                for (int i = 0; i < _fields.Count && error == null; i++)
                {
                    var f = _fields[i];
                    string cell = GetCell(row, columns, f, i, rowIndex);

                    if (string.IsNullOrEmpty(cell))
                    {
                        if (f.Required) { error = $"Поле \"{f.Property.Name}\": пустая ячейка (строка {rowIndex})"; break; }
                        if (f.HasDefault) f.Property.SetValue(record, f.DefaultValue);
                        continue;
                    }

                    object value;
                    try { value = f.Converter != null ? f.Converter(cell) : cell; }
                    catch
                    {
                        error = $"Поле \"{f.Property.Name}\": ошибка преобразования значения \"{cell}\" (строка {rowIndex})";
                        break;
                    }

                    if (f.Validator != null && !f.Validator(value, record))
                    {
                        error = $"Поле \"{f.Property.Name}\": {f.ValidatorMessage} (строка {rowIndex})";
                        break;
                    }

                    f.Property.SetValue(record, value);
                }

                // валидация записи целиком
                if (error == null)
                    foreach (var (check, message) in _recordChecks)
                        if (!check(record)) { error = $"{message} (строка {rowIndex})"; break; }

                // стратегия ошибок
                if (error != null)
                {
                    switch (_errors)
                    {
                        case ErrorStrategy.Throw: throw new TableReaderException(error);
                        case ErrorStrategy.Skip: continue;
                        default: return result;
                    }
                }

                // стратегия дубликатов
                if (_conflictKey != null && _conflict != ConflictStrategy.None)
                {
                    object key = _conflictKey(record);
                    if (seenKeys.TryGetValue(key, out int index))
                    {
                        switch (_conflict)
                        {
                            case ConflictStrategy.Skip: continue;
                            case ConflictStrategy.Update: result[index] = record; continue;
                            case ConflictStrategy.Merge: result[index] = _mergeConflict(result[index], record); continue;
                            case ConflictStrategy.Fail:
                                throw new TableReaderException($"Дубликат по ключу \"{key}\" (строка {rowIndex})");
                        }
                    }
                    seenKeys[key] = result.Count;
                }

                result.Add(record);
            }

            return result;
        }

        // столбец по имени (только с WithHeader), по индексу либо по порядку Map
        private string GetCell(List<string> row, Dictionary<string, int> columns, FieldConfig<T> f, int order, int rowIndex)
        {
            int index;
            if (f.ColumnName != null)
            {
                if (columns == null)
                    throw new TableReaderException($"FromColumn(\"{f.ColumnName}\") требует вызова WithHeader");
                if (!columns.TryGetValue(f.ColumnName, out index))
                    throw new TableReaderException($"Столбец \"{f.ColumnName}\" не найден (строка {rowIndex})");
            }
            else if (f.ColumnIndex.HasValue) index = f.ColumnIndex.Value;
            else index = order;

            return index >= 0 && index < row.Count ? row[index] : null;
        }
    }

    internal sealed class FieldConfig<T>
    {
        public PropertyInfo Property;
        public int? ColumnIndex;
        public string ColumnName;
        public bool Required;
        public bool HasDefault;
        public object DefaultValue;
        public Func<string, object> Converter;
        public Func<object, T, bool> Validator;
        public string ValidatorMessage;
    }

    // источник данных: заголовок + перечисление строк
    internal interface ITableSource : IDisposable
    {
        List<string> Header { get; }
        IEnumerable<List<string>> ReadRows();
    }

    // разбор CSV с учётом кавычек
    internal sealed class CsvSource : ITableSource
    {
        private readonly StreamReader _reader;
        private readonly char _delimiter;
        public List<string> Header { get; }

        public CsvSource(string path, Stream stream, bool useHeader, char delimiter, System.Text.Encoding encoding)
        {
            _delimiter = delimiter;
            _reader = new StreamReader(stream ?? File.OpenRead(path), encoding);

            if (!useHeader) { Header = new List<string>(); return; }
            var line = _reader.ReadLine();
            Header = line != null ? Split(line) : new List<string>();
        }

        public IEnumerable<List<string>> ReadRows()
        {
            string line;
            while ((line = _reader.ReadLine()) != null)
            {
                if (line.Trim().Length == 0) continue;
                yield return Split(line);
            }
        }

        public void Dispose() => _reader.Dispose();

        private List<string> Split(string line)
        {
            var cells = new List<string>();
            var sb = new StringBuilder();
            bool quoted = false;

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                if (quoted)
                {
                    if (c == '"')
                    {
                        if (i + 1 < line.Length && line[i + 1] == '"') { sb.Append('"'); i++; }
                        else quoted = false;
                    }
                    else sb.Append(c);
                }
                else if (c == '"' && sb.Length == 0) quoted = true;
                else if (c == _delimiter) { cells.Add(sb.ToString().Trim()); sb.Clear(); }
                else sb.Append(c);
            }

            cells.Add(sb.ToString().Trim());
            return cells;
        }
    }

    // чтение xlsx через ClosedXML
    internal sealed class XlsxSource : ITableSource
    {
        private readonly XLWorkbook _workbook;
        private readonly IXLWorksheet _sheet;
        public List<string> Header { get; }

        public XlsxSource(string path, Stream stream, bool useHeader)
        {
            _workbook = stream != null ? new XLWorkbook(stream) : new XLWorkbook(path);
            _sheet = _workbook.Worksheets.First();

            Header = useHeader ? ReadRow(1) : new List<string>();
        }

        public IEnumerable<List<string>> ReadRows()
        {
            int lastRow = _sheet.LastRowUsed()?.RowNumber() ?? 0;
            for (int r = Header.Count > 0 ? 2 : 1; r <= lastRow; r++)
            {
                var row = ReadRow(r);
                if (row.All(string.IsNullOrEmpty)) continue;
                yield return row;
            }
        }

        private List<string> ReadRow(int number)
        {
            var row = new List<string>();
            int last = _sheet.Row(number).LastCellUsed()?.Address.ColumnNumber ?? 0;
            for (int c = 1; c <= last; c++)
                row.Add(_sheet.Cell(number, c).GetString().Trim());
            return row;
        }

        public void Dispose() => _workbook.Dispose();
    }

    // прокси, транслирующий вызовы в общее состояние
    internal abstract class ReaderProxy<T> : ITableReader<T>
    {
        protected readonly TableReaderCore<T> Core;
        protected ReaderProxy(TableReaderCore<T> core) { Core = core; }

        public ISourceConfig<T> FromCsv(string path) => Core.FromCsv(path);
        public ISourceConfig<T> FromCsv(Stream stream) => Core.FromCsv(stream);
        public ISourceConfig<T> FromXlsx(string path) => Core.FromXlsx(path);
        public ISourceConfig<T> FromXlsx(Stream stream) => Core.FromXlsx(stream);
        public IMapBuilder<T, R> Map<R>(Expression<Func<T, R>> selector) => Core.Map(selector);
        public ITableReader<T> Validate(Func<T, bool> predicate, string errorMessage) => Core.Validate(predicate, errorMessage);
        public IErrorsConfig<T> OnErrors() => Core.OnErrors();
        public IConflictConfig<T> OnConflict<R>(Func<T, R> keySelector) => Core.OnConflict(keySelector);
        public List<T> ToList() => Core.ToList();
    }

    internal sealed class MapWrapper<T, R> : ReaderProxy<T>, IMapBuilder<T, R>
    {
        private readonly FieldConfig<T> _field;

        public MapWrapper(TableReaderCore<T> core, FieldConfig<T> field) : base(core) { _field = field; }

        public IMapBuilder<T, R> FromColumn(string columnName) { _field.ColumnName = columnName; return this; }
        public IMapBuilder<T, R> FromColumn(int index) { _field.ColumnIndex = index; return this; }
        public IMapBuilder<T, R> Required() { _field.Required = true; return this; }
        public IMapBuilder<T, R> Default(R value) { _field.HasDefault = true; _field.DefaultValue = value; return this; }
        public IMapBuilder<T, R> Convert(Func<string, R> converter) { _field.Converter = s => converter(s); return this; }

        public IMapBuilder<T, R> Validate(Predicate<R> predicate, string errorMessage)
        {
            _field.Validator = (value, _) => predicate((R)value);
            _field.ValidatorMessage = errorMessage;
            return this;
        }

        public IMapBuilder<T, R> Validate(Func<R, T, bool> predicate, string errorMessage)
        {
            _field.Validator = (value, record) => predicate((R)value, record);
            _field.ValidatorMessage = errorMessage;
            return this;
        }
    }

    public static class TableReader
    {
        public static ITableReader<T> For<T>() => new TableReaderCore<T>();
    }
}
