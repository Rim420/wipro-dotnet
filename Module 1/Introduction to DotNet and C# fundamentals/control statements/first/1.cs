//Write a program which asks the user for his login and password. Both must be strange. After 3 wrong attempts, the will be rejected
using System;
public class LoginAttempt
{
    public static void Main(string[] args)
    {
        string correctUsername = "user";
        string correctPassword = "password";
        bool isAuthenticated = false;

        Console.WriteLine("You have 3 attempts to log in.");

        for (int i = 1; i <= 3; i++)
        {
            Console.Write("Enter username: ");
            string username = Console.ReadLine();

            Console.Write("Enter password: ");
            string password = Console.ReadLine();

            if (username == correctUsername && password == correctPassword)
            {
                isAuthenticated = true;
                break; // Exit the loop on successful login
            }
            else
            {
                int remainingAttempts = 3 - i;
                Console.WriteLine($"Invalid credentials. {remainingAttempts} attempts remaining.");
            }
        }

        if (isAuthenticated)
        {
            Console.WriteLine("Login successful!");
        }
        else
        {
            Console.WriteLine("Login failed. You have exceeded the maximum number of attempts.");
        }
    }
}
