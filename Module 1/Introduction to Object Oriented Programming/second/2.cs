/*2. Create a Stock Class
Question:
Create a new class called Stock which contains the following:
A String for the stock name.
A String for the stock symbol.
A double storing the previous closing price of the stock.
A double storing the current closing price of the stock.
A constructor that allows you to define a stock's name, symbol, previous closing price, and current closing price.
A method getChangePercentage() that returns the percentage change from the previous closing price to the current closing price.*/
using System;

public class Stock
{
    // Properties to store stock information.
    public string Name { get; }
    public string Symbol { get; }
    public double PreviousClosingPrice { get; }
    public double CurrentClosingPrice { get; }

    // Constructor to initialize the stock properties.
    public Stock(string name, string symbol, double previousClosingPrice, double currentClosingPrice)
    {
        Name = name;
        Symbol = symbol;
        PreviousClosingPrice = previousClosingPrice;
        CurrentClosingPrice = currentClosingPrice;
    }

    // Method to calculate and return the percentage change.
    public double GetChangePercentage()
    {
        // Avoid division by zero.
        if (PreviousClosingPrice == 0)
        {
            return 0;
        }
        return ((CurrentClosingPrice - PreviousClosingPrice) / PreviousClosingPrice) * 100;
    }
}
