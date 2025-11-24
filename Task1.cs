using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter a number: ");
        int number = int.Parse(Console.ReadLine()); 

        if (number % 2 == 0) 
        {
            Console.WriteLine($"{number} - четное");
        }
        else
        {
            Console.WriteLine($"{number} - нечетное");
        }
    }
}