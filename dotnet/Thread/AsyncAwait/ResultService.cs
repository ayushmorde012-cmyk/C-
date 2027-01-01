using System;

public class ResultService
{
    public static async Task CalculateResult(Student s)
    {
        await Task.Delay(3000);

        int total = s.Marks1 + s.Marks2 + s.Marks3;
        double  percentage = total / 3.0;

        Console.WriteLine("\n----Student Result----");
        Console.WriteLine("Name  :" + s.Name);
        Console.WriteLine("Total Marks:" + total +"/300");
        Console.WriteLine("Percentage:"+ percentage +"%");

        if(s.Marks1>= 35 && s.Marks2>= 35 && s.Marks3 >= 35)
        Console.WriteLine("Result  :PASS");
        else
        Console.WriteLine("Result  :FAIL");

        Console.WriteLine("-------------");
    }
}