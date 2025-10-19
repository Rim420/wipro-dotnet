/*write a console application to create a file and write the contents,save and close the application  */
using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        // Define the file path and name
        string filePath = "MyNewFile.txt";
        string contentToWrite = "This is the content to be written into the file.\n";
        contentToWrite += "This is another line of text.";

        try
        {
            // Create the file and write content to it
            // Using 'using' statement ensures the StreamWriter is properly disposed and closed
            using (StreamWriter writer = new StreamWriter(filePath))
            {
                writer.Write(contentToWrite);
                Console.WriteLine($"Successfully wrote content to '{filePath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred: {ex.Message}");
        }

        Console.WriteLine("Press any key to exit the application.");
        Console.ReadKey(); // Keeps the console window open until a key is pressed
    }
}