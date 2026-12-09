using System.Reflection;

var person = new Person
{
    Name = "Ivan",
    Age = 25,
    City = "Saint Petersburg"
};

var product = new Product
{
    Id = 1,
    Title = "Laptop",
    Price = 999.99m,
    InStock = true
};

Console.WriteLine(SimpleSerialize(person));
Console.WriteLine(SimpleSerialize(product));

string SimpleSerialize(object obj)
{
    PropertyInfo[] properties = obj.GetType().GetProperties();

    string[] parts = new string[properties.Length];
    for (int i = 0; i < properties.Length; i++)
    {
        parts[i] = $"{properties[i].Name}: {properties[i].GetValue(obj)}";
    }

    return string.Join(", ", parts);
}

public class Person
{
    public string Name { get; set; }
    public int Age { get; set; }
    public string City { get; set; }
}

public class Product
{
    public int Id { get; set; }
    public string Title { get; set; }
    public decimal Price { get; set; }
    public bool InStock { get; set; }
}
