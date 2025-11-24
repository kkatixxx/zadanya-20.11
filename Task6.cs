using System;

class Program
{
   
    static void Main()
    {
        Console.Write("Enter a character: ");
        char c = Console.ReadKey().KeyChar; 

        Console.WriteLine(); 

        switch (c) 
        {
            case char ch when char.IsLetter(ch): 
                Console.WriteLine("It's a letter");
                break;
            case char ch when char.IsDigit(ch): 
                Console.WriteLine("It's a digit");
                break;
            default: 
                Console.WriteLine("It's another symbol");
                break;
        }
    }
}