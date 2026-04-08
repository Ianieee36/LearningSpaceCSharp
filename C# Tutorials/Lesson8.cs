using System;

namespace RandomClass
{
    class Program
    {
        static void Main(string[] args)
        {
            Random rNumber = new Random();

            // int num = rNumber.Next(1, 7);
            double num = rNumber.NextDouble();

            Console.WriteLine(num);

            Console.ReadKey();
        }
    }
}