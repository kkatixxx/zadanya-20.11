using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter a number N: ");

        int N = int.Parse(Console.ReadLine()); 
        int sum = 0; 

        Console.Write("\n"); 

        for (int i = 1; i <= N; i++) 
        {
            Console.WriteLine(i);
            sum += i; 
        }

        Console.WriteLine($"Sum = {sum}"); 
    }
}