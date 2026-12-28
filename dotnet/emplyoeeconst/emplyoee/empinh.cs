using System;
namespace emp;
// inheritance
 class Emp
{
    public int id = 101;
    public string name = "Ayush";

    public void Display()
    {
        Console.WriteLine("Employee ID: " + id);
        Console.WriteLine("Employee Name: " + name);
    }
}

class Developer : Emp
{
    public string role = "Software Developer";

    public void ShowRole()
    {
        Console.WriteLine("Role: " + role);
    }
}

