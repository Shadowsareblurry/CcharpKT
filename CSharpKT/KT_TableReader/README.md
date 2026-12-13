# TableReader

Текучий (fluent) API для чтения табличных данных: CSV и XLSX (КТ 10-12).

## Возможности
- Источники: FromCsv(path), FromCsv(stream), FromXlsx(path), FromXlsx(stream)
- Заголовки, разделитель, кодировка: WithHeader(), Delimiter(char), Encoding(...)
- Маппинг полей: Map(x => x.Prop) + FromColumn(name|index), Required(), Default(v), Convert(...)
- Валидация поля и записи целиком: Validate(...)
- Стратегии ошибок: OnErrors().StopOnFirstError() | ThrowOnFirstError() | SkipInvalidRows()
- Стратегии дубликатов: OnConflict(key).SkipExisting() | UpdateExisting() | UpdateExisting(transform) | Fail()

## Сборка и тесты
```
dotnet build
dotnet test
```
