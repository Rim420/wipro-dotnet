/* Create a console application that loads the movie mini project assembly and display the information of the following,
Assembly Information
Module Information
Classes Information
Constructors Information
Properties Information
Methods Information
Parameters Information.
Display the above information in the below format,
Assembly Name
Module Name
Class name
Constructor Names with Parameters
Method names with parameters
Repeat the the class name, constructor and method names hierarchy for each class available in the assembly


*/
using System;
using System.Reflection;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        // Path to the assembly. Change "MovieMiniProject.dll" to your actual assembly file name.
        string assemblyPath = "MovieMiniProject.dll";

        try
        {
            // Load the assembly
            Assembly movieAssembly = Assembly.LoadFrom(assemblyPath);

            // Display Assembly Information
            Console.WriteLine($"Assembly Name: {movieAssembly.FullName}");

            // Display Module Information
            Module[] modules = movieAssembly.GetModules();
            foreach (Module module in modules)
            {
                Console.WriteLine($".... Module Name: {module.Name}");
            }

            // Iterate through all types (classes) in the assembly
            Type[] types = movieAssembly.GetTypes();
            foreach (Type type in types)
            {
                Console.WriteLine($"........ Class name: {type.Name}");

                // Display Constructor Information
                Console.WriteLine("............ Constructor Names with Parameters:");
                ConstructorInfo[] constructors = type.GetConstructors();
                foreach (ConstructorInfo constructor in constructors)
                {
                    Console.WriteLine($"                - {constructor.Name} ({GetParameterInfo(constructor.GetParameters())})");
                }

                // Display Properties Information
                Console.WriteLine("............ Properties Information:");
                PropertyInfo[] properties = type.GetProperties();
                foreach (PropertyInfo property in properties)
                {
                    Console.WriteLine($"                - {property.PropertyType.Name} {property.Name}");
                }

                // Display Method Information
                Console.WriteLine("............ Method names with parameters:");
                MethodInfo[] methods = type.GetMethods();
                foreach (MethodInfo method in methods)
                {
                    Console.WriteLine($"                - {method.Name} ({GetParameterInfo(method.GetParameters())})");
                }
            }
        }
        catch (System.IO.FileNotFoundException)
        {
            Console.WriteLine($"Error: The assembly '{assemblyPath}' was not found.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred: {ex.Message}");
        }
    }

    /// <summary>
    /// Helper method to format and retrieve parameter names and types.
    /// </summary>
    /// <param name="parameters">Array of ParameterInfo objects.</param>
    /// <returns>A formatted string of parameter types and names.</returns>
    public static string GetParameterInfo(ParameterInfo[] parameters)
    {
        if (parameters.Length == 0)
        {
            return "No parameters";
        }

        string[] paramDetails = parameters.Select(p => $"{p.ParameterType.Name} {p.Name}").ToArray();
        return string.Join(", ", paramDetails);
    }
}
