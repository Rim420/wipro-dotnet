/* create a class to perform the mathematical operations such as add ,multiply ,subtract and divide. create a delegate to call these methods from the main() */

using System;

// Define a delegate that can point to methods that take two doubles and return a double.
public delegate double OperationDelegate(double num1, double num2);

public class ArithmeticOperations
{
    public static double Add(double num1, double num2)
    {
        return num1 + num2;
    }

    public static double Subtract(double num1, double num2)
    {
        return num1 - num2;
    }

    public static double Multiply(double num1, double num2)
    {
        return num1 * num2;
    }

    public static double Divide(double num1, double num2)
    {
        if (num2 == 0)
        {
            throw new DivideByZeroException("Error: Cannot divide by zero.");
        }
        return num1 / num2;
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Define two numbers for our calculations
        double number1 = 10;
        double number2 = 5;

        // Declare a delegate variable
        OperationDelegate operation;

        // Assign the Add method to the delegate and call it
        operation = ArithmeticOperations.Add;
        double resultAdd = operation(number1, number2);
        Console.WriteLine($"Addition: {number1} + {number2} = {resultAdd}");

        // Assign the Subtract method to the delegate and call it
        operation = ArithmeticOperations.Subtract;
        double resultSubtract = operation(number1, number2);
        Console.WriteLine($"Subtraction: {number1} - {number2} = {resultSubtract}");

        // Assign the Multiply method to the delegate and call it
        operation = ArithmeticOperations.Multiply;
        double resultMultiply = operation(number1, number2);
        Console.WriteLine($"Multiplication: {number1} * {number2} = {resultMultiply}");

        // Assign the Divide method to the delegate and call it
        try
        {
            operation = ArithmeticOperations.Divide;
            double resultDivide = operation(number1, number2);
            Console.WriteLine($"Division: {number1} / {number2} = {resultDivide}");

            // Demonstrate division by zero error handling
            Console.WriteLine("\nTrying to divide by zero...");
            operation(number1, 0); 
        }
        catch (DivideByZeroException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}
