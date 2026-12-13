using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using ClosedXML.Excel;
using TableReading;
using Xunit;

namespace TableReading.Tests
{
    public class Product
    {
        public string Article { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Category { get; set; }
    }

    public class TableReaderTests
    {
        private const string Csv =
            "Артикул;Название;Цена;Категория\n" +
            "A1;Молоко;89.90;Молочные\n" +
            "A2;Хлеб;25.50;Выпечка\n";

        private static Stream ToStream(string text, Encoding enc = null)
        {
            var ms = new MemoryStream();
            ms.Write((enc ?? Encoding.UTF8).GetBytes(text));
            ms.Position = 0;
            return ms;
        }

        private static List<Product> DefaultRead(Stream s) =>
            TableReader.For<Product>()
                .FromCsv(s)
                .WithHeader()
                .Delimiter(';')
                .Map(x => x.Article).FromColumn("Артикул").Required()
                .Map(x => x.Name).FromColumn("Название")
                .Map(x => x.Price).FromColumn("Цена").Convert(v => decimal.Parse(v, CultureInfo.InvariantCulture))
                .Map(x => x.Category).FromColumn("Категория")
                .ToList();

        [Fact]
        public void ReadCsv_FromStream_WithHeader()
        {
            var list = DefaultRead(ToStream(Csv));
            Assert.Equal(2, list.Count);
            Assert.Equal("A1", list[0].Article);
            Assert.Equal("Молоко", list[0].Name);
            Assert.Equal("Выпечка", list[1].Category);
        }

        [Fact]
        public void ReadCsv_FromPath()
        {
            string path = Path.GetTempFileName();
            File.WriteAllText(path, Csv, Encoding.UTF8);
            try
            {
                var list = TableReader.For<Product>()
                    .FromCsv(path).WithHeader().Delimiter(';')
                    .Map(x => x.Article).FromColumn("Артикул").Required()
                    .Map(x => x.Name).FromColumn("Название")
                    .Map(x => x.Price).FromColumn("Цена").Convert(v => decimal.Parse(v, CultureInfo.InvariantCulture))
                    .ToList();

                Assert.Equal(2, list.Count);
                Assert.Equal(25.50m, list[1].Price);
            }
            finally { File.Delete(path); }
        }

        [Fact]
        public void WithoutHeader_MapsByIndex()
        {
            var list = TableReader.For<Product>()
                .FromCsv(ToStream("A1;Молоко;89.90\nA2;Хлеб;25.50\n"))
                .Delimiter(';')
                .Map(x => x.Article).FromColumn(0).Required()
                .Map(x => x.Name).FromColumn(1)
                .Map(x => x.Price).FromColumn(2).Convert(v => decimal.Parse(v, CultureInfo.InvariantCulture))
                .ToList();

            Assert.Equal("A2", list[1].Article);
            Assert.Equal(89.90m, list[0].Price);
        }

        [Fact]
        public void Delimiter_SupportsComma()
        {
            var list = TableReader.For<Product>()
                .FromCsv(ToStream("Артикул,Название,Цена\nA1,Молоко,89.90\n"))
                .WithHeader()
                .Delimiter(',')
                .Map(x => x.Article).FromColumn("Артикул").Required()
                .Map(x => x.Name).FromColumn("Название")
                .Map(x => x.Price).FromColumn("Цена").Convert(v => decimal.Parse(v, CultureInfo.InvariantCulture))
                .ToList();

            Assert.Single(list);
            Assert.Equal("Молоко", list[0].Name);
        }

        [Fact]
        public void Encoding_SupportsUnicode()
        {
            var list = TableReader.For<Product>()
                .FromCsv(ToStream(Csv, Encoding.Unicode))
                .Encoding(Encoding.Unicode)
                .WithHeader().Delimiter(';')
                .Map(x => x.Article).FromColumn("Артикул").Required()
                .Map(x => x.Name).FromColumn("Название")
                .ToList();

            Assert.Equal("Молоко", list[0].Name);
        }

        [Fact]
        public void Required_EmptyCell_SkipInvalidRows()
        {
            var csv = Csv + "A3;;50.00;Молочные\n";
            var list = TableReader.For<Product>()
                .FromCsv(ToStream(csv))
                .WithHeader().Delimiter(';')
                .OnErrors().SkipInvalidRows()
                .Map(x => x.Article).FromColumn("Артикул").Required()
                .Map(x => x.Name).FromColumn("Название").Required()
                .Map(x => x.Price).FromColumn("Цена").Convert(v => decimal.Parse(v, CultureInfo.InvariantCulture))
                .ToList();

            Assert.Equal(2, list.Count);
        }

        [Fact]
        public void Required_EmptyCell_ThrowOnFirstError()
        {
            var csv = Csv + "A3;;50.00;Молочные\n";
            var ex = Assert.Throws<TableReaderException>(() =>
                TableReader.For<Product>()
                    .FromCsv(ToStream(csv))
                    .WithHeader().Delimiter(';')
                    .OnErrors().ThrowOnFirstError()
                    .Map(x => x.Article).FromColumn("Артикул").Required()
                    .Map(x => x.Name).FromColumn("Название").Required()
                    .ToList());

            Assert.Contains("пустая ячейка", ex.Message);
        }

        [Fact]
        public void Convert_ParsesDecimal()
        {
            var list = DefaultRead(ToStream(Csv));
            Assert.Equal(89.90m, list[0].Price);
        }

        [Fact]
        public void Convert_Failure_SkipsRow()
        {
            var csv = Csv + "A3;Сыр;abc;Молочные\n";
            var list = TableReader.For<Product>()
                .FromCsv(ToStream(csv))
                .WithHeader().Delimiter(';')
                .OnErrors().SkipInvalidRows()
                .Map(x => x.Article).FromColumn("Артикул").Required()
                .Map(x => x.Price).FromColumn("Цена").Convert(v => decimal.Parse(v, CultureInfo.InvariantCulture))
                .ToList();

            Assert.Equal(2, list.Count);
        }

        [Fact]
        public void Default_UsedForEmptyCell()
        {
            var csv = Csv + "A3;Кефир;60.00;\n";
            var list = TableReader.For<Product>()
                .FromCsv(ToStream(csv))
                .WithHeader().Delimiter(';')
                .Map(x => x.Article).FromColumn("Артикул").Required()
                .Map(x => x.Name).FromColumn("Название")
                .Map(x => x.Price).FromColumn("Цена").Convert(v => decimal.Parse(v, CultureInfo.InvariantCulture))
                .Map(x => x.Category).FromColumn("Категория").Default("Без категории")
                .ToList();

            Assert.Equal(3, list.Count);
            Assert.Equal("Без категории", list[2].Category);
        }

        [Fact]
        public void FieldValidate_SingleValue_SkipsRow()
        {
            var csv = Csv + "A3;Торт;-10.00;Кондитерка\n";
            var list = TableReader.For<Product>()
                .FromCsv(ToStream(csv))
                .WithHeader().Delimiter(';')
                .OnErrors().SkipInvalidRows()
                .Map(x => x.Article).FromColumn("Артикул").Required()
                .Map(x => x.Price).FromColumn("Цена").Required()
                    .Convert(v => decimal.Parse(v, CultureInfo.InvariantCulture))
                    .Validate(v => v > 0, "Цена должна быть больше нуля")
                .ToList();

            Assert.Equal(2, list.Count);
        }

        [Fact]
        public void FieldValidate_ValueAndRecord()
        {
            var csv = Csv + "A1;A1;60.00;Молочные\n";
            var list = TableReader.For<Product>()
                .FromCsv(ToStream(csv))
                .WithHeader().Delimiter(';')
                .OnErrors().SkipInvalidRows()
                .Map(x => x.Article).FromColumn("Артикул").Required()
                .Map(x => x.Name).FromColumn("Название").Required()
                    .Validate((name, record) => record.Article != name, "Название совпадает с артикулом")
                .ToList();

            Assert.Equal(2, list.Count);
            Assert.All(list, p => Assert.NotEqual(p.Article, p.Name));
        }

        [Fact]
        public void ReaderValidate_AppliesToWholeRecord()
        {
            var csv = Csv + "A3;Торт;-10.00;Кондитерка\n";
            var list = TableReader.For<Product>()
                .FromCsv(ToStream(csv))
                .WithHeader().Delimiter(';')
                .OnErrors().SkipInvalidRows()
                .Map(x => x.Article).FromColumn("Артикул").Required()
                .Map(x => x.Price).FromColumn("Цена").Convert(v => decimal.Parse(v, CultureInfo.InvariantCulture))
                .Validate(x => x.Price > 0, "Цена должна быть больше нуля")
                .ToList();

            Assert.Equal(2, list.Count);
        }

        [Fact]
        public void StopOnFirstError_ReturnsValidPrefix()
        {
            var csv = Csv + "A3;;50.00;Молочные\nA4;Сыр;70.00;Молочные\n";
            var list = TableReader.For<Product>()
                .FromCsv(ToStream(csv))
                .WithHeader().Delimiter(';')
                .OnErrors().StopOnFirstError()
                .Map(x => x.Article).FromColumn("Артикул").Required()
                .Map(x => x.Name).FromColumn("Название").Required()
                .ToList();

            Assert.Equal(2, list.Count);
        }

        [Fact]
        public void DefaultErrorStrategy_IsStop()
        {
            var csv = Csv + "A3;;50.00;Молочные\nA4;Сыр;70.00;Молочные\n";
            var list = TableReader.For<Product>()
                .FromCsv(ToStream(csv))
                .WithHeader().Delimiter(';')
                .Map(x => x.Article).FromColumn("Артикул").Required()
                .Map(x => x.Name).FromColumn("Название").Required()
                .ToList();

            Assert.Equal(2, list.Count);
        }

        [Fact]
        public void FromColumn_ByNameWithoutHeader_Throws()
        {
            var ex = Assert.Throws<TableReaderException>(() =>
                TableReader.For<Product>()
                    .FromCsv(ToStream(Csv))
                    .Map(x => x.Article).FromColumn("Артикул")
                    .ToList());

            Assert.Contains("WithHeader", ex.Message);
        }

        [Fact]
        public void UnknownColumnName_Throws()
        {
            var ex = Assert.Throws<TableReaderException>(() =>
                TableReader.For<Product>()
                    .FromCsv(ToStream(Csv))
                    .WithHeader().Delimiter(';')
                    .Map(x => x.Article).FromColumn("Нет такого столбца")
                    .ToList());

            Assert.Contains("не найден", ex.Message);
        }

        [Fact]
        public void EmptyCsv_ReturnsEmptyList()
        {
            var list = TableReader.For<Product>()
                .FromCsv(ToStream(""))
                .WithHeader()
                .Map(x => x.Article).FromColumn(0)
                .ToList();

            Assert.Empty(list);
        }

        [Fact]
        public void Conflict_SkipExisting()
        {
            var csv = Csv + "A1;Молоко 3.2;95.00;Молочные\n";
            var list = TableReader.For<Product>()
                .FromCsv(ToStream(csv))
                .WithHeader().Delimiter(';')
                .Map(x => x.Article).FromColumn("Артикул").Required()
                .Map(x => x.Price).FromColumn("Цена").Required().Convert(v => decimal.Parse(v, CultureInfo.InvariantCulture))
                .OnConflict(x => x.Article).SkipExisting()
                .ToList();

            Assert.Equal(2, list.Count);
            Assert.Equal(89.90m, list[0].Price);
        }

        [Fact]
        public void Conflict_UpdateExisting()
        {
            var csv = Csv + "A1;Молоко 3.2;95.00;Молочные\n";
            var list = TableReader.For<Product>()
                .FromCsv(ToStream(csv))
                .WithHeader().Delimiter(';')
                .Map(x => x.Article).FromColumn("Артикул").Required()
                .Map(x => x.Name).FromColumn("Название").Required()
                .Map(x => x.Price).FromColumn("Цена").Required().Convert(v => decimal.Parse(v, CultureInfo.InvariantCulture))
                .OnConflict(x => x.Article).UpdateExisting()
                .ToList();

            Assert.Equal(2, list.Count);
            Assert.Equal(95.00m, list[0].Price);
            Assert.Equal("Молоко 3.2", list[0].Name);
        }

        [Fact]
        public void Conflict_UpdateExisting_Transform()
        {
            var csv = Csv + "A1;Молоко 3.2;95.00;Молочные\n";
            var list = TableReader.For<Product>()
                .FromCsv(ToStream(csv))
                .WithHeader().Delimiter(';')
                .Map(x => x.Article).FromColumn("Артикул").Required()
                .Map(x => x.Name).FromColumn("Название").Required()
                .Map(x => x.Price).FromColumn("Цена").Required().Convert(v => decimal.Parse(v, CultureInfo.InvariantCulture))
                .OnConflict(x => x.Article)
                    .UpdateExisting((oldRow, read) => new Product
                    {
                        Article = oldRow.Article,
                        Name = oldRow.Name,
                        Price = Math.Max(oldRow.Price, read.Price)
                    })
                .ToList();

            Assert.Equal(2, list.Count);
            Assert.Equal(95.00m, list[0].Price);
            Assert.Equal("Молоко", list[0].Name);
        }

        [Fact]
        public void Conflict_Fail_Throws()
        {
            var csv = Csv + "A1;Молоко 3.2;95.00;Молочные\n";
            var ex = Assert.Throws<TableReaderException>(() =>
                TableReader.For<Product>()
                    .FromCsv(ToStream(csv))
                    .WithHeader().Delimiter(';')
                    .Map(x => x.Article).FromColumn("Артикул").Required()
                    .OnConflict(x => x.Article).Fail()
                    .ToList());

            Assert.Contains("Дубликат", ex.Message);
        }

        private static Stream Xlsx(Action<IXLWorksheet> fill)
        {
            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Sheet1");
            fill(ws);
            var ms = new MemoryStream();
            wb.SaveAs(ms);
            ms.Position = 0;
            return ms;
        }

        [Fact]
        public void Xlsx_FromStream_WithHeader()
        {
            var stream = Xlsx(ws =>
            {
                ws.Cell(1, 1).Value = "Артикул";
                ws.Cell(1, 2).Value = "Название";
                ws.Cell(1, 3).Value = "Цена";
                ws.Cell(2, 1).Value = "A1";
                ws.Cell(2, 2).Value = "Молоко";
                ws.Cell(2, 3).Value = "89.90";
            });

            var list = TableReader.For<Product>()
                .FromXlsx(stream)
                .WithHeader()
                .Map(x => x.Article).FromColumn("Артикул").Required()
                .Map(x => x.Name).FromColumn("Название").Required()
                .Map(x => x.Price).FromColumn("Цена").Convert(v => decimal.Parse(v, CultureInfo.InvariantCulture))
                .ToList();

            Assert.Single(list);
            Assert.Equal("Молоко", list[0].Name);
            Assert.Equal(89.90m, list[0].Price);
        }

        [Fact]
        public void Xlsx_FromPath()
        {
            string path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName() + ".xlsx");
            using (var wb = new XLWorkbook())
            {
                var ws = wb.Worksheets.Add("Sheet1");
                ws.Cell(1, 1).Value = "Артикул";
                ws.Cell(1, 2).Value = "Название";
                ws.Cell(2, 1).Value = "A1";
                ws.Cell(2, 2).Value = "Молоко";
                wb.SaveAs(path);
            }
            try
            {
                var list = TableReader.For<Product>()
                    .FromXlsx(path)
                    .WithHeader()
                    .Map(x => x.Article).FromColumn("Артикул").Required()
                    .Map(x => x.Name).FromColumn("Название")
                    .ToList();

                Assert.Single(list);
                Assert.Equal("A1", list[0].Article);
            }
            finally { File.Delete(path); }
        }

        [Fact]
        public void Xlsx_ValidationAndConflict()
        {
            var stream = Xlsx(ws =>
            {
                ws.Cell(1, 1).Value = "Артикул";
                ws.Cell(1, 2).Value = "Цена";
                ws.Cell(2, 1).Value = "A1";
                ws.Cell(2, 2).Value = "10";
                ws.Cell(3, 1).Value = "A2";
                ws.Cell(3, 2).Value = "-5";
                ws.Cell(4, 1).Value = "A1";
                ws.Cell(4, 2).Value = "99";
            });

            var list = TableReader.For<Product>()
                .FromXlsx(stream)
                .WithHeader()
                .OnErrors().SkipInvalidRows()
                .Map(x => x.Article).FromColumn("Артикул").Required()
                .Map(x => x.Price).FromColumn("Цена").Required().Convert(v => decimal.Parse(v, CultureInfo.InvariantCulture))
                .Validate(x => x.Price > 0, "Цена должна быть больше нуля")
                .OnConflict(x => x.Article).UpdateExisting()
                .ToList();

            Assert.Single(list);
            Assert.Equal(99m, list[0].Price);
        }

        [Fact]
        public void Xlsx_EmptyRows_Skipped()
        {
            var stream = Xlsx(ws =>
            {
                ws.Cell(1, 1).Value = "Артикул";
                ws.Cell(3, 1).Value = "A1";
            });

            var list = TableReader.For<Product>()
                .FromXlsx(stream)
                .WithHeader()
                .Map(x => x.Article).FromColumn("Артикул").Required()
                .ToList();

            Assert.Single(list);
        }
    }
}
