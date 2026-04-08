using System;

namespace TypeCasting
{
    class Program
    {
        static void Main(String[] args)
        {
            //type casting = Converting a value to a different data type 
            //               useful when we accept user input (string)
            //               different data types can do different things

            double a = 3.14;
            int b = Convert.ToInt32(a);

            int c = 1234;
            double d = Convert.ToDouble(c);

            int e = 523;
            String f = Convert.ToString(e);

            String g = "$";
            Char h = Convert.ToChar(g);

            String i = "true";
            bool j = Convert.ToBoolean(i);
            Console.WriteLine(b.GetType());
            Console.WriteLine(d.GetType());
            Console.WriteLine(f.GetType());
            Console.WriteLine(h);
            Console.WriteLine(j.GetType());
            
            
        }
    }
}