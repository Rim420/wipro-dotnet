//1. Create a console application to accept the side of a square and print the area of the square.
using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter the side of the square:");
        double side = double.Parse(Console.ReadLine());
        double area = side * side;
        Console.WriteLine($"The area of the square is: {area}");
    }
}