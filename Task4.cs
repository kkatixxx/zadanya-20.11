using System;

class Program
{
    static void Main()
    {
        int fizzCount = 0, buzzCount = 0, fizzBuzzCount = 0;

        for (int i = 1; i <= 100; i++) 
        {
            if (i % 3 == 0 && i % 5 == 0) 
            {
                Console.WriteLine("FizzBuzz");
                fizzBuzzCount++;
            }
            else if (i % 3 == 0)
            {
                Console.WriteLine("Fizz");
                fizzCount++;
            }
            else if (i % 5 == 0) 
            {
                Console.WriteLine("Buzz");
                buzzCount++;
            }
            else
            {
                Console.WriteLine(i); 
            }
        }
        
        Console.WriteLine($"Fizz: {fizzCount}, Buzz: {buzzCount}, FizzBuzz: {fizzBuzzCount}"); 
    }
}