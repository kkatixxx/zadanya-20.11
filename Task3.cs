using System;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.WriteLine("1 - Add"); 
            Console.WriteLine("2 - Subtract");
            Console.WriteLine("3 - Exit"); 

            Console.Write("Enter operation number: "); 

            int choice = int.Parse(Console.ReadLine());
            if (choice == 3) break; 

            Console.Write("Enter first number: ");
            double a = double.Parse(Console.ReadLine()); 

            Console.Write("Enter second number: ");
            double b = double.Parse(Console.ReadLine()); 

        
            switch (choice)
            {
                case 1: 
                    Console.WriteLine($"Result: {a + b}");
                    break;
                case 2: 
                    Console.WriteLine($"Result: {a - b}");
                    break;
                default:
                    Console.WriteLine("Invalid choice");
                    break;
            }
        }
    }
}