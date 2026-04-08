using System;
using System.Runtime.ConstrainedExecution;

namespace Arithmetic
{
    class Program
    {
        static void Main(string[] args)
        {
            // Arithmetic Operators 

            int friends = 5;    

            // + operator
            // friends = friends + 1;
            // friends += 1;
            // friends ++; // increment friends initial value in 1.

            // - operator
            // friends = friends - 1;
            // friends -= 1;
            // friends--;

            // * operator
            // friends = friends * 2;
            // friends *= 2;

            // / operator
            // friends = friends / 2; // lookout for the data type in using / operator as integer data types only store whole numbers
            // friends /= 2;

            // % operator // modulus // remainder
            int remainder = friends % 3;

            Console.WriteLine(friends);
            Console.WriteLine(remainder);

            Console.ReadKey();
        }
        

    }
}
