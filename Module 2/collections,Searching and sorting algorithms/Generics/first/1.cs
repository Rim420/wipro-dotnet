/* Create a Program class to accept a string, containing multiple words with alphabets and digits. Each alphabet should be added to the Alphalist and each digit should be added to the Digitlist. And sort both the lists.*/
using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        List<char> Alphalist = new List<char>();
        List<char> Digitlist = new List<char>();

        Console.Write("Enter a string: ");
        string input = Console.ReadLine();

        foreach (char c in input)
        {
            if (char.IsLetter(c))
                Alphalist.Add(c);
            else if (char.IsDigit(c))
                Digitlist.Add(c);
        }

        Alphalist.Sort();
        Digitlist.Sort();

        Console.WriteLine("Alphalist: " + string.Join(", ", Alphalist));
        Console.WriteLine("Digitlist: " + string.Join(", ", Digitlist));
    }
}