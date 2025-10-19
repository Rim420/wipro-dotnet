/*Create a MathClass with overloaded methods for Add, Subtract, Multiply, Divide.*/
using System;

public class MathClass
{
    public int Add(int a, int b) => a + b;
    public int Add(int a, int b, int c) => a + b + c;

    public int Multiply(int a, int b) => a * b;
    public double Divide(double a, double b) => a / b;
    public int Subtract(int a, int b) => a - b;
}

class Program
{
    static void Main()
    {
        MathClass math = new MathClass();

        Console.WriteLine($"Add(5, 3): {math.Add(5, 3)}");
        Console.WriteLine($"Add(2, 4, 6): {math.Add(2, 4, 6)}");
        Console.WriteLine($"Multiply(4, 5): {math.Multiply(4, 5)}");
        Console.WriteLine($"Divide(10, 2): {math.Divide(10, 2)}");
        Console.WriteLine($"Subtract(9, 3): {math.Subtract(9, 3)}");
    }
}
