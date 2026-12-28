using System;
namespace demo;

public abstract class Employee
{
    public int id;
    public string name;
    public int salary;

    public Employee(int id,string name,int salary)
    {
        this.id=id;
        this.name=name;
        this.salary=salary;
    }

    public void Display()
    {
        Console.WriteLine(id);
        Console.WriteLine(name);
        Console.WriteLine(salary);
    }
    public abstract void calculate();
}
public class Developer:Employee
{
    public Developer(int id, string name,int salary):base(id,name,salary)
    {}

    public override void calculate()
    {
        double bonus =salary*0.20;
        Console.WriteLine("Bonas"+bonus);
    }
}