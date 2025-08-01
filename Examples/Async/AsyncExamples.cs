using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Linq; // Added for .Select()

namespace CSharpInterviewExamples.Async
{
    /// <summary>
    /// Comprehensive async/await examples for interviews
    /// </summary>
    public static class AsyncExamples
    {
        /// <summary>
        /// Basic async/await example
        /// </summary>
        public static async Task BasicAsyncExample()
        {
            Console.WriteLine("=== Basic Async/Await Example ===");
            
            Console.WriteLine("Starting async operation...");
            await Task.Delay(1000); // Simulate work
            Console.WriteLine("Async operation completed!");
        }
        
        /// <summary>
        /// Async method that returns a value
        /// </summary>
        /// <param name="url">URL to fetch</param>
        /// <returns>Content length</returns>
        public static async Task<int> FetchDataAsync(string url)
        {
            using (var client = new HttpClient())
            {
                var content = await client.GetStringAsync(url);
                return content.Length;
            }
        }
        
        /// <summary>
        /// Demonstrates parallel execution with Task.WhenAll
        /// </summary>
        public static async Task ParallelExecutionExample()
        {
            Console.WriteLine("\n=== Parallel Execution Example ===");
            
            var tasks = new List<Task<int>>
            {
                SimulateWorkAsync(1, 2000),
                SimulateWorkAsync(2, 1500),
                SimulateWorkAsync(3, 3000)
            };
            
            Console.WriteLine("Starting parallel tasks...");
            var results = await Task.WhenAll(tasks);
            
            Console.WriteLine("All tasks completed!");
            for (int i = 0; i < results.Length; i++)
            {
                Console.WriteLine($"Task {i + 1} result: {results[i]}");
            }
        }
        
        /// <summary>
        /// Demonstrates Task.WhenAny - returns when first task completes
        /// </summary>
        public static async Task WhenAnyExample()
        {
            Console.WriteLine("\n=== Task.WhenAny Example ===");
            
            var tasks = new List<Task<int>>
            {
                SimulateWorkAsync(1, 3000),
                SimulateWorkAsync(2, 1000),
                SimulateWorkAsync(3, 2000)
            };
            
            Console.WriteLine("Starting tasks...");
            var firstCompleted = await Task.WhenAny(tasks);
            var result = await firstCompleted;
            
            Console.WriteLine($"First task completed with result: {result}");
        }
        
        /// <summary>
        /// Demonstrates cancellation token usage
        /// </summary>
        public static async Task CancellationExample()
        {
            Console.WriteLine("\n=== Cancellation Token Example ===");
            
            using var cts = new CancellationTokenSource();
            var token = cts.Token;
            
            // Start a task that can be cancelled
            var task = Task.Run(async () =>
            {
                try
                {
                    for (int i = 0; i < 10; i++)
                    {
                        token.ThrowIfCancellationRequested();
                        Console.WriteLine($"Working... {i + 1}/10");
                        await Task.Delay(500, token);
                    }
                    Console.WriteLine("Task completed successfully!");
                }
                catch (OperationCanceledException)
                {
                    Console.WriteLine("Task was cancelled!");
                }
            }, token);
            
            // Cancel after 2 seconds
            await Task.Delay(2000);
            cts.Cancel();
            
            try
            {
                await task;
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("Task cancellation confirmed.");
            }
        }
        
        /// <summary>
        /// Demonstrates async/await with exception handling
        /// </summary>
        public static async Task ExceptionHandlingExample()
        {
            Console.WriteLine("\n=== Exception Handling Example ===");
            
            try
            {
                await Task.Run(() =>
                {
                    throw new InvalidOperationException("Something went wrong!");
                });
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Caught exception: {ex.Message}");
            }
        }
        
        /// <summary>
        /// Demonstrates ConfigureAwait usage
        /// </summary>
        public static async Task ConfigureAwaitExample()
        {
            Console.WriteLine("\n=== ConfigureAwait Example ===");
            
            // Simulate UI thread context
            var syncContext = SynchronizationContext.Current;
            
            await Task.Delay(100).ConfigureAwait(false);
            Console.WriteLine("ConfigureAwait(false) - doesn't capture context");
            
            await Task.Delay(100).ConfigureAwait(true);
            Console.WriteLine("ConfigureAwait(true) - captures context");
        }
        
        /// <summary>
        /// Demonstrates async streams (C# 8.0+)
        /// </summary>
        public static async Task AsyncStreamsExample()
        {
            Console.WriteLine("\n=== Async Streams Example ===");
            
            await foreach (var number in GenerateNumbersAsync())
            {
                Console.WriteLine($"Received: {number}");
            }
        }
        
        /// <summary>
        /// Demonstrates value tasks for performance
        /// </summary>
        public static async ValueTask<int> ValueTaskExample()
        {
            Console.WriteLine("\n=== ValueTask Example ===");
            
            // For simple operations, ValueTask can be more efficient
            await Task.Delay(100);
            return 42;
        }
        
        /// <summary>
        /// Demonstrates async factory pattern
        /// </summary>
        public static async Task<DataProcessor> CreateDataProcessorAsync()
        {
            Console.WriteLine("Creating data processor...");
            await Task.Delay(1000); // Simulate initialization
            return new DataProcessor();
        }
        
        /// <summary>
        /// Simulates work with a delay
        /// </summary>
        /// <param name="taskId">Task identifier</param>
        /// <param name="delayMs">Delay in milliseconds</param>
        /// <returns>Task result</returns>
        private static async Task<int> SimulateWorkAsync(int taskId, int delayMs)
        {
            Console.WriteLine($"Task {taskId} starting...");
            await Task.Delay(delayMs);
            Console.WriteLine($"Task {taskId} completed!");
            return taskId * 10;
        }
        
        /// <summary>
        /// Async stream generator
        /// </summary>
        /// <returns>Async stream of numbers</returns>
        private static async IAsyncEnumerable<int> GenerateNumbersAsync()
        {
            for (int i = 1; i <= 5; i++)
            {
                await Task.Delay(200); // Simulate work
                yield return i;
            }
        }
        
        /// <summary>
        /// Runs all async examples
        /// </summary>
        public static async Task Demo()
        {
            await BasicAsyncExample();
            await ParallelExecutionExample();
            await WhenAnyExample();
            await CancellationExample();
            await ExceptionHandlingExample();
            await ConfigureAwaitExample();
            await AsyncStreamsExample();
            await ValueTaskExample();
            
            var processor = await CreateDataProcessorAsync();
            await processor.ProcessDataAsync("Sample data");
        }
    }
    
    /// <summary>
    /// Example class demonstrating async patterns
    /// </summary>
    public class DataProcessor
    {
        /// <summary>
        /// Processes data asynchronously
        /// </summary>
        /// <param name="data">Data to process</param>
        /// <returns>Processing result</returns>
        public async Task<string> ProcessDataAsync(string data)
        {
            Console.WriteLine($"Processing data: {data}");
            await Task.Delay(500); // Simulate processing
            return $"Processed: {data}";
        }
        
        /// <summary>
        /// Processes multiple items in parallel
        /// </summary>
        /// <param name="items">Items to process</param>
        /// <returns>Processing results</returns>
        public async Task<List<string>> ProcessItemsAsync(List<string> items)
        {
            var tasks = items.Select(async item =>
            {
                await Task.Delay(100); // Simulate work
                return $"Processed: {item}";
            });
            
            return (await Task.WhenAll(tasks)).ToList();
        }
    }
} 