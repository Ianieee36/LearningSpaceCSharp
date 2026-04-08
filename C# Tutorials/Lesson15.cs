using System;

namespace NestedLoops
{
    class Program
    {
        static void Main(string[] args)
        {
            // Nested Loops

            Console.Write("Enter # of Rows: ");
            int rows = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter # of Columns: ");
            int columns = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter a symbol: ");
            String symbol = Console.ReadLine();

            for(int i = 0; i < rows; i++)
            {
                for(int j = 0; j < columns; j++)
                {
                    Console.Write(symbol);
                }
                Console.WriteLine();
            }


            Console.ReadKey();    


        }
    }
}
