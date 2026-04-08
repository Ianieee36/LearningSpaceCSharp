using System;

namespace IfStatement
{
    class Program
    {
        static void Main(string[] args)
        {
            // If Statement

            Console.WriteLine("What's your age: ");
            int age = Convert.ToInt32(Console.ReadLine());

            if(age >= 18)
            {
                Console.WriteLine("You're an adult!");
                    
            } else if(age <= 18)
            {
                Console.WriteLine("You're a minor");
                
            } else
            {
                Console.WriteLine("Put a valid number");
            }
            
            

            Console.ReadKey();
        }
    }
}