/* 3. Create a RandomHelper Class
Question:
Create a new class called RandomHelper which contains the following:
A static method called randint that accepts two integers and returns a random integer between them. Make sure that the numbers are inclusive (i.e., if you call randint(1, 10), you should be able to generate both 1 and 10).
A static method called randdouble that accepts two integers and returns a random double between them. For this method, you should be able to generate numbers such that 1 <= number <= 10 for the method call randdouble(1, 10).
Call your methods from another class without instantiating the class (i.e., call it just like you would call Math.random() since your methods are defined to be static). */
using System;

// A static class to hold static methods without the need for instantiation.
public static class RandomHelper
{
    private static readonly Random random = new Random();

    // A static method to get a random integer within an inclusive range.
    public static int Randint(int min, int max)
    {
        // Random.Next(min, max) returns a number up to, but not including, max.
        // We add 1 to max to make the upper bound inclusive.
        return random.Next(min, max + 1);
    }

    // A static method to get a random double within a range.
    public static double Randdouble(int min, int max)
    {
        // Random.NextDouble() returns a value between 0.0 and 1.0.
        // The formula scales this value to the desired range.
        return random.NextDouble() * (max - min) + min;
    }
}

// Example of how to use the static methods from another class.
public class Program
{
    public static void Main(string[] args)
    {
        int randomNumber = RandomHelper.Randint(1, 10);
        double randomDouble = RandomHelper.Randdouble(1, 10);

        Console.WriteLine($"Random integer between 1 and 10 (inclusive): {randomNumber}");
        Console.WriteLine($"Random double between 1 and 10: {randomDouble}");
    }
}
