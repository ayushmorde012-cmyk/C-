using System;
public class Product
{
    public int id;
    public string Name;
    public double Price;

    public Product(int id, string name, double price)
    {
        this.id = id;
        this.Name = name;
        this.Price = price;
    }

    public override string ToString()
    {
        return id + " " + Name + " " + Price;
    }
}