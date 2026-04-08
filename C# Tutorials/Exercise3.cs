using System;

namespace Tax
{
    public class Program
    {
        static void Main(string[] args)
        {
            TaxCalculator tc = new TaxCalculator();

            double total = tc.CalculateTotal(15, 2.5);


            Console.WriteLine("Total is: " + total);
        }
    }

    public class TaxCalculator
    {
        public double CalculateTotal(double price, double tax)
        {
            
            double sum = price + tax;
            
            return sum;
            
        }
    }
}

