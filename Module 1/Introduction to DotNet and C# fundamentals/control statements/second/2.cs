//Write a program that accepts 2 numbers and prints whether the 2nd number is in unit's,ten's, hundreds or thousands place in ist number
using System;

public class PlaceValueChecker
{
    public static void Main(string[] args)
    {
        Console.Write("Enter the first number: ");
        int number1 = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter the second number (a digit): ");
        int number2 = Convert.ToInt32(Console.ReadLine());

        if (number2 < 0 || number2 > 9)
        {
            Console.WriteLine("Please enter a single digit for the second number.");
            return;
        }

        string result = $"The number {number2} is not in the unit's, ten's, hundred's, or thousand's place of {number1}.";

        if (number1 % 10 == number2)
        {
            result = $"The number {number2} is in the unit's place of {number1}.";
        }
        if ((number1 / 10) % 10 == number2)
        {
            result = $"The number {number2} is in the ten's place of {number1}.";
        }
        if ((number1 / 100) % 10 == number2)
        {
            result = $"The number {number2} is in the hundred's place of {number1}.";
        }
        if ((number1 / 1000) % 10 == number2)
        {
            result = $"The number {number2} is in the thousand's place of {number1}.";
        }

        Console.WriteLine(result);
    }
}
