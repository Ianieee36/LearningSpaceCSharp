using System;

namespace Variables
{
    class Program
    {
        static void Main(string[] args)
        {
            // Data Types

            int num; // Declaration of an integer variable
            num = 10; // Initialization of the variable

            double myHeight = 173.2; // It stores decimal values
            bool isAlive = false; // It stores a value of True/False it is good for two options like a light switch
            char firstLetter = 'C'; // It stores a single character.
            String firstName = "Christian"; // It stores a series of character.
            
            
            Console.WriteLine("My name is: " + firstName);
            Console.WriteLine("The initialize number is: " + num);
            Console.WriteLine("My height is " + myHeight + "cm");
            Console.WriteLine("Am I Alive? " + isAlive);
            Console.WriteLine("The first letter in my name is: " + firstLetter);

            Console.ReadKey();
        }
    }
}