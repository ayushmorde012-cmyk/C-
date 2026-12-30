using System;
public class Product
{
    public int id { get; set;}
    public string name { get; set;}
    public  double price{ get; set;}

    public Product(int id,string name, double price)
    {
        this.id=id;
        this.name=name;
        this.price=price;
    }
    public override string ToString()
    {
        return id + " " + name + " " + price;
        // return $"ID: {Id}, Name: {Name}, Price: {Price}";
    }
}