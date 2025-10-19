//2) Create a console application that finds the number of digits and alphabets in a given string.
using System;

namespace CountDigitsAndAlphabets
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a string: ");
            string input = Console.ReadLine();

            int alphaCount = 0;
            int digitCount = 0;

            if (input != null)
            {
                foreach (char c in input)
                {
                    if (char.IsLetter(c))
                    {
                        alphaCount++;
                    }
                    else if (char.IsDigit(c))
                    {
                        digitCount++;
                    }
                }
            }

            Console.WriteLine($"\nOriginal string: '{input}'");
            Console.WriteLine($"Number of alphabets: {alphaCount}");
            Console.WriteLine($"Number of digits: {digitCount}");
        }
    }
}