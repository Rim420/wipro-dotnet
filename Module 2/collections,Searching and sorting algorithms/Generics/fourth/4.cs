/* Create a console application to manage a queue of customer service requests in banking domain. The application has to create a service token and manage it. The application must have a class, "ServiceToken" with the auto implemented properties TokenID as integer (auto generated), Position, TicketDateTime as DateTime, Status as string. This class must have an instance constructor to assign the values to these properties. The application should define another class, TicketManager, with Queue as an auto implemented property. In this class define the below methods with the mentioned behavior. 1. GenerateServiceToken() : This method should create an instance of ServiceToken class and add to the list. 2. GetNextToken() : This method should get the next available token from the queue. 3. UpdateToken(int TokenID) : This method should update the corresponding token's status to complete. 4. SkipToken() : This method should skip the immediate next token and return the subsequent token. Write a driver code to display the UI as below and call the respective operations when an option is selected.*/
using System;
using System.Collections.Generic;

class ServiceToken
{
    public int TokenID { get; set; }
    public int Position { get; set; }
    public DateTime TicketDateTime { get; set; }
    public string Status { get; set; }

    public ServiceToken(int position)
    {
        TokenID = GenerateTokenID();
        Position = position;
        TicketDateTime = DateTime.Now;
        Status = "Pending";
    }

    private int GenerateTokenID()
    {
        // Simple auto-increment logic for demonstration
        return new Random().Next(1000, 9999);
    }
}

class TicketManager
{
    public Queue<ServiceToken> Queue { get; set; }

    public TicketManager()
    {
        Queue = new Queue<ServiceToken>();
    }

    public void GenerateServiceToken()
    {
        ServiceToken token = new ServiceToken(Queue.Count + 1);
        Queue.Enqueue(token);
        Console.WriteLine($"Token {token.TokenID} generated at position {token.Position}");
    }

    public ServiceToken GetNextToken()
    {
        return Queue.Count > 0 ? Queue.Peek() : null;
    }

    public bool UpdateToken(int TokenID)
    {
        foreach (var token in Queue)
        {
            if (token.TokenID == TokenID)
            {
                token.Status = "Completed";
                return true;
            }
        }
        return false;
    }

    public ServiceToken SkipToken()
    {
        if (Queue.Count > 0)
        {
            Queue.Dequeue(); // Skip the next token
            return Queue.Count > 0 ? Queue.Peek() : null;
        }
        return null;
    }
}

class Program
{
    static void Main()
    {
        TicketManager manager = new TicketManager();
        while (true)
        {
            Console.WriteLine("\n************ TOKEN MANAGEMENT SYSTEM ************");
            Console.WriteLine("1. Create Token");
            Console.WriteLine("2. Get Next Token");
            Console.WriteLine("3. Update Token");
            Console.WriteLine("4. Skip Token");
            Console.WriteLine("5. List all tokens");
            Console.WriteLine("6. Exit");
            Console.Write("Enter your choice? ");

            int choice;
            if (int.TryParse(Console.ReadLine(), out choice))
            {
                switch (choice)
                {
                    case 1:
                        manager.GenerateServiceToken();
                        break;
                    case 2:
                        var nextToken = manager.GetNextToken();
                        Console.WriteLine(nextToken != null ? $"Next Token: {nextToken.TokenID}, Status: {nextToken.Status}" : "No tokens available");
                        break;
                    case 3:
                        Console.Write("Enter TokenID to update: ");
                        if (int.TryParse(Console.ReadLine(), out int tokenId) && manager.UpdateToken(tokenId))
                            Console.WriteLine("Token status updated to Completed");
                        else
                            Console.WriteLine("Token not found");
                        break;
                    case 4:
                        var skippedToken = manager.SkipToken();
                        Console.WriteLine(skippedToken != null ? $"Skipped to Token: {skippedToken.TokenID}" : "No tokens to skip");
                        break;
                    case 5:
                        foreach (var token in manager.Queue)
                        {
                            Console.WriteLine($"TokenID: {token.TokenID}, Position: {token.Position}, Status: {token.Status}, Time: {token.TicketDateTime}");
                        }
                        break;
                    case 6:
                        return;
                    default:
                        Console.WriteLine("Invalid choice");
                        break;
                }
            }
        }
    }
}