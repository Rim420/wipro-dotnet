//The first assignment requires writing a program to find the number of elements in an array without using built-in features.
using System;

class FindArrayCount
{
    static void Main(string[] args)
    {
        int[] numbers = { 10, 20, 30, 40, 50, 60 };
        int count = 0;

        foreach (int number in numbers)
        {
            count++;
        }

        Console.WriteLine("The number of elements in the array is: " + count);
    }
}
