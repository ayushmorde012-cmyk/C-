using System;
using System.IO;
using System.Text.Json;

class Program
{
    public static void Main(string [] args)
    {
        Product p1=new Product(1,"Laptop",1250);
        Product p2=new Product(2,"Mobile",500);
        Product p3=new Product(3,"Tablet",750);

        Product[] products={p1,p2,p3};

        string json=JsonSerializer.Serialize(products,new JsonSerializerOptions{WriteIndented=true});
        Console.WriteLine("Serialized JSON Data:");
        Console.WriteLine(json);

        File.WriteAllText("products.json",json);
        Console.WriteLine("\nData saved successfully!");
        string data=File.ReadAllText("products.json");

        Product[] result=JsonSerializer.Deserialize<Product[]>(data);
        Console.WriteLine("\nDeserialized Product Data:");
        foreach(Product p in result)
        {
            Console.WriteLine(p);
        }

    }
}