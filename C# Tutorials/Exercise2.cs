using System;
using System.Security.Cryptography;

namespace GuessingGame
{
    class Program
    {
        static void Main(string[] args)
        {
            // Guessing Game

            Random rNumber = new Random();
            bool playAgain = true;
            int min = 1;
            int max = 100;
            int guess;
            int number;
            int guesses;
            String response;


            while(playAgain)
            {
                guess = 0;
                guesses = 0;
                number = rNumber.Next(min, max + 1);

                while(guess != number)
                {
                    Console.Write("Guess a number between " + min + " - " + max + " : ");
                    guess = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Guess: " + guess);

                    if(guess > number)
                    {
                        Console.WriteLine("Too High");
                        
                    } else if(guess < number)
                    {
                        Console.WriteLine("Too Low!");
                    } 
                    guesses++; 
                }
                Console.WriteLine("Number: " + number);
                Console.WriteLine("YOU GUESSED IT!");
                Console.WriteLine("Guesses: " + guesses);
            }

        Console.ReadKey();
            
        }
    }
}