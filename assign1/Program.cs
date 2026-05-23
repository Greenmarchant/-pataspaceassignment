using System;

class Program
{
    static void Main(String[] args)
    {
        Console.WriteLine("Welcome, please input your name");

        String name= Console.ReadLine()??""; //allows to handle empty user names 

         Console.WriteLine("Hello " + name );

         Console.Write("Welcome ,How old are you?");

         string? ageInput = Console.ReadLine(); //allows age to come in as a string 

         Console.WriteLine("Wonderful" + name + ", You are " + ageInput + " years old");
         
    }

   
}


