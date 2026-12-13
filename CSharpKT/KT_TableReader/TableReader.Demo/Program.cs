using System.Globalization;
using System.Text;

namespace TableReader.Demo;

public class Product
{
    public string Article { get; set; } = "";
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
    public string Category { get; set; } = "";

    public override string ToString() => $"{Article} | {Name,-12} | {Price,8} | {Category}";
}


public static class Program
{
    private const string Csv =
        "Артикул;Название;Цена;Категория\n" +
        "A1;Молоко;89.90;Молочные\n" +
        "A2;Хлеб;25.50;Выпечка\n" +
        "A3;Сыр;-5.00;Молочные\n" +     // не пройдёт валидацию цены
        "A1;Молоко 3.2;95.00;Молочные"; // дубликат артикула

    public static void Main()
    {
        var stream = new MemoryStream(Encoding.UTF8.GetBytes(Csv));

        var products = TableReading.TableReader
            .For<Product>()
            .FromCsv(stream)
            .WithHeader()
            .Delimiter(';')
            .Encoding(Encoding.UTF8)
            .Map(x => x.Article).FromColumn("Артикул").Required()
            .Map(x => x.Name).FromColumn("Название").Required()
            .Map(x => x.Price).FromColumn("Цена").Required()
                .Convert(v => decimal.Parse(v, CultureInfo.InvariantCulture))
            .Map(x => x.Category).FromColumn("Категория").Default("Без категории")
            .Validate(x => x.Price > 0, "Цена должна быть больше нуля")
            .OnErrors().SkipInvalidRows()
            .OnConflict(x => x.Article).UpdateExisting()
            .ToList();

        Console.WriteLine("Прочитано товаров: " + products.Count);
        foreach (var p in products) Console.WriteLine(p);

        // демонстрация ThrowOnFirstError: сыр с ценой -5 уронит чтение
        var stream2 = new MemoryStream(Encoding.UTF8.GetBytes(Csv));
              try
        {
            TableReading.TableReader
                .For<Product>()
                .FromCsv(stream2)
                .WithHeader().Delimiter(';')
                .Map(x => x.Price).FromColumn("Цена").Required()
                    .Convert(v => decimal.Parse(v, CultureInfo.InvariantCulture))
                .Validate(x => x.Price > 0, "Цена должна быть больше нуля")
                .OnErrors().ThrowOnFirstError()
                .ToList();
        }
        catch (TableReading.TableReaderException ex)
        {
            Console.WriteLine("\nИсключение: " + ex.Message);
        }

    }
}
