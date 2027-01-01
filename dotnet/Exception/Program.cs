using System;
/*public class Program
{
    static void Main()
    {

        int a=10;
        int b=0;
        try
        {
            int result = a / b;
            Console.WriteLine("Result:" +result);
        }
        catch (Exception e)
        {
            Console.WriteLine("Error:" +e.Message);
        }
        Console.WriteLine("Program continues after exception handling.");
    }
}


By using thrown exception
using System;

class Program
{
    static void Main()
    {
        try
        {
            int age = 15;

            if (age < 18)
            {
                throw new Exception("Age must be 18 or above.");
            }

            Console.WriteLine("Eligible to vote.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}*/


class Program
{
    public static void Main()
    {
        try
        {
            Console.WriteLine("Enter first number:");
            int a=int.Parse(Console.ReadLine());

            Console.WriteLine("Enter the Second number:");
            int b=int.Parse(Console.ReadLine());

            Console.WriteLine("Enter operator(+,-,*,/)");
            char op =char.Parse(Console.ReadLine());

            int result=0;
             
             switch (op)
            {
                case '+': result = a + b; break;
                case '-': result = a - b; break;
                case '*': result = a * b; break;
                case '/':
                    if (b == 0)
                        throw new DivideByZeroException();
                    result = a / b;
                    break;
                default:
                    throw new FormatException("Invalid operator");
            }

            if (result > 1000)
                throw new Calculator("Result exceeds 1000");

            Console.WriteLine("Result = " + result);
        }
        catch (FormatException)
        {
            Console.WriteLine("Invalid input!");
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("Cannot divide by zero!");
        }
        catch (Calculator e)
        {
            Console.WriteLine(e.Message);
        }
    }
}