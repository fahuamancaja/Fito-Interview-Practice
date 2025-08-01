using System;
using CSharpInterviewExamples.Basic;
using CSharpInterviewExamples.DataStructures;
using CSharpInterviewExamples.Algorithms;
using CSharpInterviewExamples.OOP;
using CSharpInterviewExamples.LINQ;
using CSharpInterviewExamples.Async;
using CSharpInterviewExamples.DesignPatterns;

namespace CSharpInterviewExamples
{
    /// <summary>
    /// Main program class to demonstrate all C# interview examples
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== C# Interview Code Examples ===");
            Console.WriteLine("A comprehensive collection of C# programming examples for interviews");
            Console.WriteLine();
            
            while (true)
            {
                DisplayMenu();
                string choice = Console.ReadLine();
                
                switch (choice?.ToLower())
                {
                    case "1":
                        RunBasicExamples();
                        break;
                    case "2":
                        RunDataStructureExamples();
                        break;
                    case "3":
                        RunAlgorithmExamples();
                        break;
                    case "4":
                        RunOOPExamples();
                        break;
                    case "5":
                        RunLINQExamples();
                        break;
                    case "6":
                        RunAsyncExamples();
                        break;
                    case "7":
                        RunDesignPatternsExamples();
                        break;
                    case "8":
                        RunAllExamples();
                        break;
                    case "q":
                    case "quit":
                        Console.WriteLine("Goodbye! Good luck with your interviews!");
                        return;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
                
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
                Console.Clear();
            }
        }
        
        /// <summary>
        /// Displays the main menu
        /// </summary>
        static void DisplayMenu()
        {
            Console.WriteLine("Choose a category to explore:");
            Console.WriteLine("1. Basic Programming Examples");
            Console.WriteLine("2. Data Structures Examples");
            Console.WriteLine("3. Algorithms Examples");
            Console.WriteLine("4. Object-Oriented Programming Examples");
            Console.WriteLine("5. LINQ Examples");
            Console.WriteLine("6. Asynchronous Programming Examples");
            Console.WriteLine("7. Design Patterns Examples");
            Console.WriteLine("8. Run All Examples");
            Console.WriteLine("Q. Quit");
            Console.Write("\nEnter your choice: ");
        }
        
        /// <summary>
        /// Runs basic programming examples
        /// </summary>
        static void RunBasicExamples()
        {
            Console.WriteLine("\n=== Basic Programming Examples ===");
            
            Console.WriteLine("\n1. String Reverse Examples:");
            StringReverse.Demo();
            
            Console.WriteLine("\n2. Missing Number Examples:");
            MissingNumber.Demo();
            
            Console.WriteLine("\n3. Palindrome Examples:");
            Palindrome.Demo();
        }
        
        /// <summary>
        /// Runs data structure examples
        /// </summary>
        static void RunDataStructureExamples()
        {
            Console.WriteLine("\n=== Data Structures Examples ===");
            
            Console.WriteLine("\n1. Custom Stack Implementation:");
            StackDemo.Demo();
        }
        
        /// <summary>
        /// Runs algorithm examples
        /// </summary>
        static void RunAlgorithmExamples()
        {
            Console.WriteLine("\n=== Algorithms Examples ===");
            
            Console.WriteLine("\n1. Sorting Algorithms:");
            SortingAlgorithms.Demo();
        }
        
        /// <summary>
        /// Runs OOP examples
        /// </summary>
        static void RunOOPExamples()
        {
            Console.WriteLine("\n=== Object-Oriented Programming Examples ===");
            
            Console.WriteLine("\n1. Shape Hierarchy:");
            ShapeDemo.Demo();
        }
        
        /// <summary>
        /// Runs LINQ examples
        /// </summary>
        static void RunLINQExamples()
        {
            Console.WriteLine("\n=== LINQ Examples ===");
            
            Console.WriteLine("\n1. LINQ Operations:");
            LinqExamples.Demo();
        }
        
        /// <summary>
        /// Runs async examples
        /// </summary>
        static async void RunAsyncExamples()
        {
            Console.WriteLine("\n=== Asynchronous Programming Examples ===");
            
            Console.WriteLine("\n1. Async/Await Operations:");
            await AsyncExamples.Demo();
        }
        
        /// <summary>
        /// Runs design patterns examples
        /// </summary>
        static void RunDesignPatternsExamples()
        {
            Console.WriteLine("\n=== Design Patterns Examples ===");
            
            Console.WriteLine("\n1. Design Patterns:");
            DesignPatternsDemo.Demo();
        }
        
        /// <summary>
        /// Runs all examples
        /// </summary>
        static async void RunAllExamples()
        {
            Console.WriteLine("\n=== Running All Examples ===");
            
            RunBasicExamples();
            RunDataStructureExamples();
            RunAlgorithmExamples();
            RunOOPExamples();
            RunLINQExamples();
            RunAsyncExamples();
            RunDesignPatternsExamples();
            
            Console.WriteLine("\n=== All Examples Completed ===");
        }
    }
} 