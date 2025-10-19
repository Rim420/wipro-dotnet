/*Implement compile-time polymorphism using function overloading.
Calculate area of circle, triangle, and rectangle.*/
using System;

public class Shape
{
    public double Area(double radius)
    {
        return Math.PI * radius * radius;
    }

    public double Area(double baseLength, double height)
    {
        return 0.5 * baseLength * height;
    }

    public double Area(int length, int breadth)
    {
        return length * breadth;
    }
}

class Program
{
    static void Main()
    {
        Shape s = new Shape();
        Console.WriteLine($"Area of Circle: {s.Area(5)}");
        Console.WriteLine($"Area of Triangle: {s.Area(10, 6)}");
        Console.WriteLine($"Area of Rectangle: {s.Area(4, 8)}");
    }
}
