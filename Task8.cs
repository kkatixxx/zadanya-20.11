using System;

class Program
{
    static void Main()
    {
        int sum = 0; 

        while (true) 
        {
            Console.Write("Enter a number (0 to stop): ");
            string input = Console.ReadLine(); 

            if (int.TryParse(input, out int number)) 
            {
                if (number == 0) break; 
                sum += number; 
            }
            else
            {
                Console.WriteLine("Invalid input, please enter a number."); 
            }
        }

        Console.WriteLine($"Total sum: {sum}"); 
    }
}