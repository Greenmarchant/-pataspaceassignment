using System;

class Program
{
    static void Main(String [] args)
    {
        string? name;
        
        do
        {
            Console.WriteLine("Welcome,Please enter your name:");
            
            name = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Name cannot be empty. Please try again.");
            }
        }while (string.IsNullOrWhiteSpace(name));

        Console.WriteLine("Hello, "+ name );

        Console.WriteLine("Now enter your age:");
        string? ageInput = Console.ReadLine();

        int age;

        while (!int.TryParse(ageInput, out age))
        {
            Console.WriteLine("Invalid input. Please enter a valid age:");
            ageInput = Console.ReadLine();
        }

        Console.WriteLine("Welcome, " + name + "!You are " + age + " years old.");
    
    }
}
     
        
    

