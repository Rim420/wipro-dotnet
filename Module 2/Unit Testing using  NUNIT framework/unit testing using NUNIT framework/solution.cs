/*write a console based calculator application along with the proper test cases to test the application*/
using System;
using NUnit.Framework;
using NUnit.Common;
using NUnit.ConsoleRunner;
using System.Reflection;

public class Calculator
{
    public double Calculate(double num1, string @operator, double num2)
    {
        switch (@operator)
        {
            case "+":
                return num1 + num2;
            case "-":
                return num1 - num2;
            case "*":
                return num1 * num2;
            case "/":
                if (num2 == 0)
                {
                    throw new DivideByZeroException("Error: Cannot divide by zero.");
                }
                return num1 / num2;
            default:
                throw new ArgumentException($"Error: Invalid operator '{@operator}'.");
        }
    }
}

[TestFixture]
public class CalculatorTests
{
    private Calculator _calculator;

    [SetUp]
    public void Setup()
    {
        _calculator = new Calculator();
    }

    [Test]
    public void Add_WithPositiveIntegers_ReturnsCorrectSum()
    {
        Assert.That(_calculator.Calculate(5, "+", 3), Is.EqualTo(8));
    }

    [Test]
    public void Subtract_WithPositiveIntegers_ReturnsCorrectDifference()
    {
        Assert.That(_calculator.Calculate(10, "-", 4), Is.EqualTo(6));
    }

    [Test]
    public void Multiply_WithPositiveIntegers_ReturnsCorrectProduct()
    {
        Assert.That(_calculator.Calculate(7, "*", 2), Is.EqualTo(14));
    }

    [Test]
    public void Divide_WithPositiveIntegers_ReturnsCorrectQuotient()
    {
        Assert.That(_calculator.Calculate(8, "/", 2), Is.EqualTo(4));
    }
    
    [Test]
    public void Calculate_WithFloatingPointNumbers_ReturnsCorrectResult()
    {
        Assert.That(_calculator.Calculate(9.5, "+", 4.5), Is.EqualTo(14.0));
    }
    
    [Test]
    public void Calculate_WithNegativeNumbers_ReturnsCorrectResult()
    {
        Assert.That(_calculator.Calculate(-5, "+", -3), Is.EqualTo(-8));
    }
    
    [Test]
    public void Calculate_WithMixedNumbers_ReturnsCorrectResult()
    {
        Assert.That(_calculator.Calculate(10, "*", -3), Is.EqualTo(-30));
    }

    [Test]
    public void Divide_ByZero_ThrowsDivideByZeroException()
    {
        Assert.That(() => _calculator.Calculate(5, "/", 0), Throws.TypeOf<DivideByZeroException>());
    }

    [Test]
    public void Calculate_WithInvalidOperator_ThrowsArgumentException()
    {
        Assert.That(() => _calculator.Calculate(5, "x", 3), Throws.TypeOf<ArgumentException>());
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        if (args.Length > 0 && args[0].ToLower() == "test")
        {
            Console.WriteLine("Running tests...");
            int result = new NUnit.ConsoleRunner.Program().Main(new string[] { Assembly.GetExecutingAssembly().Location });
            Console.WriteLine($"Test run finished with exit code {result}.");
        }
        else
        {
            StartCalculator();
        }
    }
    
    public static void StartCalculator()
    {
        Console.WriteLine("Welcome to the Console Calculator!");
        Console.WriteLine("Enter 'exit' at any time to quit.");

        var calculator = new Calculator();

        while (true)
        {
            try
            {
                Console.Write("Enter expression (e.g., 5 + 3): ");
                string? input = Console.ReadLine();

                if (input?.ToLower() == "exit")
                {
                    Console.WriteLine("Exiting calculator. Goodbye!");
                    break;
                }

                if (string.IsNullOrWhiteSpace(input))
                {
                    continue;
                }

                string[] parts = input.Split(' ');
                if (parts.Length != 3)
                {
                    throw new ArgumentException("Invalid input format. Please use 'number operator number'.");
                }

                if (!double.TryParse(parts[0], out double num1) || !double.TryParse(parts[2], out double num2))
                {
                    throw new FormatException("Invalid number format. Please enter numeric values.");
                }
                
                string @operator = parts[1];
                double result = calculator.Calculate(num1, @operator, num2);
                Console.WriteLine($"Result: {result}");
            }
            catch (ArgumentException e)
            {
                Console.WriteLine($"Error: {e.Message}");
            }
            catch (DivideByZeroException e)
            {
                Console.WriteLine(e.Message);
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: Invalid number format. Please enter valid numeric values.");
            }
            catch (Exception)
            {
                Console.WriteLine("An unexpected error occurred. Please try again.");
            }
        }
    }
}
