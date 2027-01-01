using System;
using System.Threading;

public class Program
{

     static void PrintNumbers()
    {
        for(int i=1;i<=5;i++)
        {
        Console.WriteLine($"Numbers:{i}");
        Thread.Sleep(500);
        }
    }
    static void PrintLetters()
    {
        for (char c='A';c<='E';c++)
        {
            Console.WriteLine($"Letters:{c}");
            Thread.Sleep(500);
        }
    }

    static void Main()
    {
       Thread t1=new Thread(PrintNumbers);
       Thread t2=new Thread(PrintLetters);

       t1.Start();
       t2.Start(); 
    }
}
