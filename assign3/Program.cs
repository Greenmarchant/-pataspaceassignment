using System;

class Program
{
    static void Main(String[] args)
    {
        Console.WriteLine("welcome to my simple calculator"); 

        Console.WriteLine("Please choose your preferred operation:");
        Console.WriteLine("1. Addition");
        Console.WriteLine("2. Subtraction");
        Console.WriteLine("3. Multiplication");
        Console.WriteLine("4. Division");

        string Operation = Console.ReadLine()??"";

        Console.WriteLine("Input your first number");

        double num1 = Convert .ToDouble(Console.ReadLine());

        Console.WriteLine("Input your second number");

        double num2 = Convert.ToDouble(Console.ReadLine());

        double result= 0 ;

        if (Operation == "1")
        {
            result= num1 + num2;
        }
        else if (Operation == "2")
        {
            result = num1 - num2;
        }
        else if (Operation == "3")
        {
            result = num1 * num2;
        }
        else if (Operation == "4")
        {
            if (num2 != 0)
            {
             result = num1 / num2;
            }
            else
            {
                Console.WriteLine("Error: Division by zero is not allowed.");
            }
        }
        else
        {
            Console.WriteLine("Invalid operation selected. Please choose a valid operation.");
        }
        Console.WriteLine($"Result of the operation is { result}");

    }

}
