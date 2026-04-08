using System;

namespace StringMethod
{
    class Program
    {
        static void Main(string[] args)
        {
            String fName = "Christian Cantos";
            // String phoneNumber = "123-22-455-242";

            // fName = fName.ToUpper(); - makes your string UpperCase
            // fName = fName.ToLower(); - makes your string LowerCase
            // Console.WriteLine(fName);


            // phoneNumber = phoneNumber.Replace("-","/"); - makes you replace part of your string within the set parameters 
            // Console.WriteLine(phoneNumber);

            // String userName = fName.Insert(0,"@");
            // Console.WriteLine(userName);

            // Console.WriteLine(fName.Length);

            String firstName = fName.Substring(0, 9);
            String lastName  = fName.Substring(10, 6);
            Console.WriteLine(firstName);  
            Console.WriteLine(lastName);

            Console.ReadKey();
        }
    }
}