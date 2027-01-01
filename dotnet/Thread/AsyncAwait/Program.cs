using System;
using System.Threading.Tasks;
/*public class Program
{
    static async Task Download()
    {
        Console.WriteLine("Download Started");
        
        await Task.Delay(3000);
        
        Console.WriteLine("Download Completed");
    }


    static async Task Main()
    {
     Console.WriteLine("Main Started");
     await Download();
     Console.WriteLine("Main Completed");
    }

}*/
public class Program
{
    static async Task Main()
    {
        Console.WriteLine("Student Result System");

        Console.Write("Enter Student Name: ");
        string name = Console.ReadLine();

        Console.Write("Enter Subject 1 Marks: ");
        int m1 = int.Parse(Console.ReadLine());

        Console.Write("Enter Subject 2 Marks: ");
        int m2 = int.Parse(Console.ReadLine());

        Console.Write("Enter Subject 3 Marks: ");
        int m3 = int.Parse(Console.ReadLine());

        Student s = new Student(name, m1, m2, m3);

        await ResultService.CalculateResult(s);

        Console.WriteLine("\nApplication Completed");
    }
}
