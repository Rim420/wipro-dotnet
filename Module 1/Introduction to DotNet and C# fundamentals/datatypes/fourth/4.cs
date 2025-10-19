/*4. Create a console application to accept a string and perform below string manipulation on the same:
1) Print the string in reverse order
2) Extract part of the string from 2nd position till the end of the string
3) Replace any given character by '3' and print the new string
4) Copy the string to another string variable, Modify the data in 2nd string variable and print both the strings*/
using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter a string:");
        string input = Console.ReadLine();

        
        char[] charArray = input.ToCharArray();
        Array.Reverse(charArray);
        string reversed = new string(charArray);
        Console.WriteLine($"1) Reversed: {reversed}");

        
        if (input.Length > 1)
        {
            string substring = input.Substring(1);
            Console.WriteLine($"2) Substring from 2nd position: {substring}");
        }
        else
        {
            Console.WriteLine("2) String too short for substring from 2nd position.");
        }

        
        Console.WriteLine("Enter a character to replace with '3':");
        char charToReplace = Console.ReadLine()[0];
        string replaced = input.Replace(charToReplace, '3');
        Console.WriteLine($"3) Replaced: {replaced}");

        
        string copy = input;
        copy = copy.ToUpper(); 
        Console.WriteLine($"4) Original: {input}");
        Console.WriteLine($"4) Modified copy: {copy}");
    }
}