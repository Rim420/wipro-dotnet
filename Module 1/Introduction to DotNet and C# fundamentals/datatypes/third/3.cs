//3. Create a console application that accepts a string and increments each character in the string by 1 and toggles all characters in the new string to UPPER CASE or LOWER CASE.using System;
using System.Text;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter a string:");
        string input = Console.ReadLine();
        StringBuilder result = new StringBuilder();

        foreach (char c in input)
        {
            char incrementedChar = (char)(c + 1);

            if (char.IsUpper(incrementedChar))
            {
                result.Append(char.ToLower(incrementedChar));
            }
            else
            {
                result.Append(char.ToUpper(incrementedChar));
            }
        }

        Console.WriteLine("Result:");
        Console.WriteLine(result.ToString());
    }
}