using System;
using cal;
using Anim;

public class Program
{
    public static void Main()
    {
        Calculator c = new Calculator();
        Console.WriteLine(c.Add(10, 20));
        Console.WriteLine(c.Add(10, 20, 30));
        Console.WriteLine(c.Add(5.5, 4.5));

        Animal a = new Animal();
        a = new Dog();
        a.Sound();

        a = new Cat();
        a.Sound();
       
       
    }
}
