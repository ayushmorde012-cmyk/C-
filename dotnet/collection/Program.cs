using System;
class Prog
{
    static void Main()
    {
        Catalog cat = new Catalog();

        cat.AddProduct(new Product(101, "Mouse", 500));
        cat.AddProduct(new Product(102, "Keyboard", 800));
        cat.AddProduct(new Product(103, "Monitor", 7000));

        Console.WriteLine("First Product: " + cat[0]);

     
     
        cat[1] = new Product(202, "Mechanical Keyboard", 1500);

        Console.WriteLine("\nAll Products:");

        for (int i = 0; i < cat.Count; i++)
        {
            Console.WriteLine(cat[i]);
        }
    }
}