using System;

class Program
{
   
    static void Main()
    {
        Console.Write("Enter a number: ");
        string input = Console.ReadLine(); 

        try
        {
            int number = int.Parse(input); 
            Console.WriteLine($"Parsed number: {number}");
        }
        catch (FormatException) 
        {
            Console.WriteLine("Invalid input, not a number.");
        }

        Console.Write("Enter another number: ");
        input = Console.ReadLine(); 

        if (int.TryParse(input, out int safeNumber)) 
        {
            Console.WriteLine($"Parsed number: {safeNumber}");
        }
        else 
        {
            Console.WriteLine("Invalid input, not a number.");
        }
    }
}