using System;

namespace MathClass
{
    class Program
    {
        static void Main(string[] args)
        {
            double x = 1.345;
            double y = 5;


            double a = Math.Pow(x, 4); // - Power Method
            double b = Math.Sqrt(x); // - Square Root Method
            double c = Math.Abs(x); // - Absolute Value Method
            double d = Math.Round(x); // - Round off Method
            double e = Math.Ceiling(x); // Ceiling Method - Highest Value
            double f = Math.Floor(x); //  Floor Method - Lowest Value
            double g = Math.Max(x, y); // Max Method - gets the maximum value between two numbers.
            double h = Math.Min(x, y); // Min Method - gets the minimum value between two numbers.

            Console.WriteLine(a);
            Console.WriteLine(b);
            Console.WriteLine(c);
            Console.WriteLine(d);
            Console.WriteLine(e);
            Console.WriteLine(f);
            Console.WriteLine(g);
            Console.WriteLine(h);



            Console.ReadKey();
        }
    }
}