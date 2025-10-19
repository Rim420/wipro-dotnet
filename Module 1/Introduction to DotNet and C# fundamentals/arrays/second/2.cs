/*the second assignment requires writing a program to accept 10 integers into an array and perform the following actions: 
Print the elements in descending order.
Find the minimum and maximum values entered.
Print the sum of all the numbers in the array.*/
using System;

class ArrayActions
{
    static void Main(string[] args)
    {
        int[] numbers = new int[10];
        long sum = 0;
        int min;
        int max;

        // Accept 10 integers from the user
        Console.WriteLine("Enter 10 integers:");
        for (int i = 0; i < 10; i++)
        {
            Console.Write($"Enter number {i + 1}: ");
            numbers[i] = Convert.ToInt32(Console.ReadLine());
        }

        // Initialize min and max with the first element
        min = numbers[0];
        max = numbers[0];
        sum = numbers[0];

        // Find min, max, and sum
        for (int i = 1; i < 10; i++)
        {
            if (numbers[i] < min)
            {
                min = numbers[i];
            }
            if (numbers[i] > max)
            {
                max = numbers[i];
            }
            sum += numbers[i];
        }

        // Sort the array in descending order using a simple selection sort algorithm
        for (int i = 0; i < 9; i++)
        {
            for (int j = i + 1; j < 10; j++)
            {
                if (numbers[j] > numbers[i])
                {
                    int temp = numbers[i];
                    numbers[i] = numbers[j];
                    numbers[j] = temp;
                }
            }
        }

        Console.WriteLine("\nActions on the array:");

        // Print elements in descending order
        Console.WriteLine("Elements in descending order:");
        for (int i = 0; i < 10; i++)
        {
            Console.Write(numbers[i] + " ");
        }
        Console.WriteLine();

        // Print min, max, and sum
        Console.WriteLine("Minimum value: " + min);
        Console.WriteLine("Maximum value: " + max);
        Console.WriteLine("Sum of all numbers: " + sum);
    }
}
