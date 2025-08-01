# C# Interview Code Examples & Solutions

## Table of Contents

1. [Basic Programming](#basic-programming)
2. [Data Structures](#data-structures)
3. [Algorithms](#algorithms)
4. [Object-Oriented Programming](#object-oriented-programming)
5. [LINQ](#linq)
6. [Asynchronous Programming](#asynchronous-programming)
7. [Design Patterns](#design-patterns)
8. [Advanced C# Features](#advanced-c-features)

---

## Basic Programming

### 1. Reverse a String

**Problem**: Write a method to reverse a string without using built-in reverse methods.

**Solution**:
```csharp
public static string ReverseString(string input)
{
    if (string.IsNullOrEmpty(input))
        return input;
    
    char[] chars = input.ToCharArray();
    int left = 0;
    int right = chars.Length - 1;
    
    while (left < right)
    {
        char temp = chars[left];
        chars[left] = chars[right];
        chars[right] = temp;
        left++;
        right--;
    }
    
    return new string(chars);
}

// Alternative using LINQ
public static string ReverseStringLinq(string input)
{
    return new string(input.Reverse().ToArray());
}
```

**Time Complexity**: O(n)
**Space Complexity**: O(n)

### 2. Find Missing Number

**Problem**: Given an array containing n distinct numbers taken from 0 to n, find the missing number.

**Solution**:
```csharp
public static int FindMissingNumber(int[] nums)
{
    int n = nums.Length;
    int expectedSum = n * (n + 1) / 2;
    int actualSum = nums.Sum();
    return expectedSum - actualSum;
}

// Alternative using XOR
public static int FindMissingNumberXOR(int[] nums)
{
    int result = nums.Length;
    for (int i = 0; i < nums.Length; i++)
    {
        result ^= i ^ nums[i];
    }
    return result;
}
```

**Time Complexity**: O(n)
**Space Complexity**: O(1)

### 3. Check if String is Palindrome

**Problem**: Determine if a string is a palindrome (reads the same forwards and backwards).

**Solution**:
```csharp
public static bool IsPalindrome(string input)
{
    if (string.IsNullOrEmpty(input))
        return true;
    
    string cleaned = new string(input.Where(char.IsLetterOrDigit).ToArray()).ToLower();
    int left = 0;
    int right = cleaned.Length - 1;
    
    while (left < right)
    {
        if (cleaned[left] != cleaned[right])
            return false;
        left++;
        right--;
    }
    
    return true;
}
```

**Time Complexity**: O(n)
**Space Complexity**: O(n)

---

## Data Structures

### 4. Implement Stack

**Problem**: Implement a stack data structure with push, pop, and peek operations.

**Solution**:
```csharp
public class Stack<T>
{
    private List<T> _items;
    
    public Stack()
    {
        _items = new List<T>();
    }
    
    public void Push(T item)
    {
        _items.Add(item);
    }
    
    public T Pop()
    {
        if (IsEmpty())
            throw new InvalidOperationException("Stack is empty");
        
        T item = _items[_items.Count - 1];
        _items.RemoveAt(_items.Count - 1);
        return item;
    }
    
    public T Peek()
    {
        if (IsEmpty())
            throw new InvalidOperationException("Stack is empty");
        
        return _items[_items.Count - 1];
    }
    
    public bool IsEmpty()
    {
        return _items.Count == 0;
    }
    
    public int Count => _items.Count;
}
```

### 5. Implement Queue

**Problem**: Implement a queue data structure with enqueue, dequeue, and peek operations.

**Solution**:
```csharp
public class Queue<T>
{
    private List<T> _items;
    
    public Queue()
    {
        _items = new List<T>();
    }
    
    public void Enqueue(T item)
    {
        _items.Add(item);
    }
    
    public T Dequeue()
    {
        if (IsEmpty())
            throw new InvalidOperationException("Queue is empty");
        
        T item = _items[0];
        _items.RemoveAt(0);
        return item;
    }
    
    public T Peek()
    {
        if (IsEmpty())
            throw new InvalidOperationException("Queue is empty");
        
        return _items[0];
    }
    
    public bool IsEmpty()
    {
        return _items.Count == 0;
    }
    
    public int Count => _items.Count;
}
```

### 6. Binary Tree Implementation

**Problem**: Implement a binary tree with basic traversal methods.

**Solution**:
```csharp
public class TreeNode<T>
{
    public T Value { get; set; }
    public TreeNode<T> Left { get; set; }
    public TreeNode<T> Right { get; set; }
    
    public TreeNode(T value)
    {
        Value = value;
        Left = null;
        Right = null;
    }
}

public class BinaryTree<T>
{
    public TreeNode<T> Root { get; set; }
    
    public void InorderTraversal(TreeNode<T> node, Action<T> action)
    {
        if (node != null)
        {
            InorderTraversal(node.Left, action);
            action(node.Value);
            InorderTraversal(node.Right, action);
        }
    }
    
    public void PreorderTraversal(TreeNode<T> node, Action<T> action)
    {
        if (node != null)
        {
            action(node.Value);
            PreorderTraversal(node.Left, action);
            PreorderTraversal(node.Right, action);
        }
    }
    
    public void PostorderTraversal(TreeNode<T> node, Action<T> action)
    {
        if (node != null)
        {
            PostorderTraversal(node.Left, action);
            PostorderTraversal(node.Right, action);
            action(node.Value);
        }
    }
}
```

---

## Algorithms

### 7. Bubble Sort

**Problem**: Implement bubble sort algorithm.

**Solution**:
```csharp
public static void BubbleSort(int[] arr)
{
    int n = arr.Length;
    for (int i = 0; i < n - 1; i++)
    {
        for (int j = 0; j < n - i - 1; j++)
        {
            if (arr[j] > arr[j + 1])
            {
                int temp = arr[j];
                arr[j] = arr[j + 1];
                arr[j + 1] = temp;
            }
        }
    }
}
```

**Time Complexity**: O(n²)
**Space Complexity**: O(1)

### 8. Binary Search

**Problem**: Implement binary search algorithm.

**Solution**:
```csharp
public static int BinarySearch(int[] arr, int target)
{
    int left = 0;
    int right = arr.Length - 1;
    
    while (left <= right)
    {
        int mid = left + (right - left) / 2;
        
        if (arr[mid] == target)
            return mid;
        
        if (arr[mid] < target)
            left = mid + 1;
        else
            right = mid - 1;
    }
    
    return -1; // Not found
}
```

**Time Complexity**: O(log n)
**Space Complexity**: O(1)

### 9. Fibonacci Sequence

**Problem**: Calculate the nth Fibonacci number using recursion and iteration.

**Solution**:
```csharp
// Recursive approach
public static int FibonacciRecursive(int n)
{
    if (n <= 1)
        return n;
    
    return FibonacciRecursive(n - 1) + FibonacciRecursive(n - 2);
}

// Iterative approach (more efficient)
public static int FibonacciIterative(int n)
{
    if (n <= 1)
        return n;
    
    int prev = 0;
    int current = 1;
    
    for (int i = 2; i <= n; i++)
    {
        int temp = current;
        current = prev + current;
        prev = temp;
    }
    
    return current;
}
```

**Time Complexity**: 
- Recursive: O(2^n)
- Iterative: O(n)
**Space Complexity**: 
- Recursive: O(n)
- Iterative: O(1)

---

## Object-Oriented Programming

### 10. Shape Hierarchy

**Problem**: Create a hierarchy of shapes with area calculation.

**Solution**:
```csharp
public abstract class Shape
{
    public abstract double CalculateArea();
    public abstract double CalculatePerimeter();
}

public class Circle : Shape
{
    public double Radius { get; set; }
    
    public Circle(double radius)
    {
        Radius = radius;
    }
    
    public override double CalculateArea()
    {
        return Math.PI * Radius * Radius;
    }
    
    public override double CalculatePerimeter()
    {
        return 2 * Math.PI * Radius;
    }
}

public class Rectangle : Shape
{
    public double Width { get; set; }
    public double Height { get; set; }
    
    public Rectangle(double width, double height)
    {
        Width = width;
        Height = height;
    }
    
    public override double CalculateArea()
    {
        return Width * Height;
    }
    
    public override double CalculatePerimeter()
    {
        return 2 * (Width + Height);
    }
}
```

### 11. Interface Implementation

**Problem**: Create interfaces for different types of vehicles.

**Solution**:
```csharp
public interface IVehicle
{
    void Start();
    void Stop();
    void Accelerate();
    void Brake();
}

public interface IFlyable
{
    void TakeOff();
    void Land();
}

public class Car : IVehicle
{
    public void Start() => Console.WriteLine("Car started");
    public void Stop() => Console.WriteLine("Car stopped");
    public void Accelerate() => Console.WriteLine("Car accelerating");
    public void Brake() => Console.WriteLine("Car braking");
}

public class Airplane : IVehicle, IFlyable
{
    public void Start() => Console.WriteLine("Airplane started");
    public void Stop() => Console.WriteLine("Airplane stopped");
    public void Accelerate() => Console.WriteLine("Airplane accelerating");
    public void Brake() => Console.WriteLine("Airplane braking");
    public void TakeOff() => Console.WriteLine("Airplane taking off");
    public void Land() => Console.WriteLine("Airplane landing");
}
```

---

## LINQ

### 12. LINQ Queries

**Problem**: Demonstrate various LINQ operations on a collection.

**Solution**:
```csharp
public class Person
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
    public string City { get; set; }
}

public static class LinqExamples
{
    public static void DemonstrateLinq()
    {
        var people = new List<Person>
        {
            new Person { Id = 1, Name = "John", Age = 25, City = "New York" },
            new Person { Id = 2, Name = "Jane", Age = 30, City = "Los Angeles" },
            new Person { Id = 3, Name = "Bob", Age = 35, City = "Chicago" },
            new Person { Id = 4, Name = "Alice", Age = 28, City = "New York" }
        };
        
        // Filtering
        var adults = people.Where(p => p.Age >= 18);
        
        // Projection
        var names = people.Select(p => p.Name);
        
        // Ordering
        var orderedByAge = people.OrderBy(p => p.Age);
        
        // Grouping
        var groupedByCity = people.GroupBy(p => p.City);
        
        // Aggregation
        var averageAge = people.Average(p => p.Age);
        var maxAge = people.Max(p => p.Age);
        var minAge = people.Min(p => p.Age);
        
        // Complex query
        var result = people
            .Where(p => p.Age > 25)
            .OrderBy(p => p.Name)
            .Select(p => new { p.Name, p.City });
    }
}
```

---

## Asynchronous Programming

### 13. Async/Await Examples

**Problem**: Demonstrate async/await patterns.

**Solution**:
```csharp
public class AsyncExamples
{
    public static async Task<string> FetchDataAsync(string url)
    {
        using (var client = new HttpClient())
        {
            return await client.GetStringAsync(url);
        }
    }
    
    public static async Task ProcessItemsAsync(List<string> items)
    {
        var tasks = items.Select(async item =>
        {
            await Task.Delay(100); // Simulate work
            Console.WriteLine($"Processed: {item}");
        });
        
        await Task.WhenAll(tasks);
    }
    
    public static async Task<int> CalculateSumAsync(int[] numbers)
    {
        return await Task.Run(() =>
        {
            return numbers.Sum();
        });
    }
}
```

### 14. Cancellation Token

**Problem**: Implement cancellation token usage.

**Solution**:
```csharp
public class CancellationExample
{
    public static async Task ProcessWithCancellationAsync(CancellationToken cancellationToken)
    {
        try
        {
            for (int i = 0; i < 100; i++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                await Task.Delay(100, cancellationToken);
                Console.WriteLine($"Processing item {i}");
            }
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Operation was cancelled");
        }
    }
}
```

---

## Design Patterns

### 15. Singleton Pattern

**Problem**: Implement singleton pattern.

**Solution**:
```csharp
public sealed class Singleton
{
    private static readonly Lazy<Singleton> _instance = 
        new Lazy<Singleton>(() => new Singleton());
    
    public static Singleton Instance => _instance.Value;
    
    private Singleton() { }
    
    public void DoSomething()
    {
        Console.WriteLine("Singleton method called");
    }
}
```

### 16. Factory Pattern

**Problem**: Implement factory pattern for creating different types of vehicles.

**Solution**:
```csharp
public interface IVehicle
{
    void Drive();
}

public class Car : IVehicle
{
    public void Drive() => Console.WriteLine("Driving a car");
}

public class Motorcycle : IVehicle
{
    public void Drive() => Console.WriteLine("Riding a motorcycle");
}

public class VehicleFactory
{
    public static IVehicle CreateVehicle(string vehicleType)
    {
        return vehicleType.ToLower() switch
        {
            "car" => new Car(),
            "motorcycle" => new Motorcycle(),
            _ => throw new ArgumentException("Unknown vehicle type")
        };
    }
}
```

### 17. Observer Pattern

**Problem**: Implement observer pattern for a subject-observer relationship.

**Solution**:
```csharp
public interface IObserver
{
    void Update(string message);
}

public class Subject
{
    private List<IObserver> _observers = new List<IObserver>();
    
    public void Attach(IObserver observer)
    {
        _observers.Add(observer);
    }
    
    public void Detach(IObserver observer)
    {
        _observers.Remove(observer);
    }
    
    public void Notify(string message)
    {
        foreach (var observer in _observers)
        {
            observer.Update(message);
        }
    }
}

public class ConcreteObserver : IObserver
{
    private string _name;
    
    public ConcreteObserver(string name)
    {
        _name = name;
    }
    
    public void Update(string message)
    {
        Console.WriteLine($"{_name} received: {message}");
    }
}
```

---

## Advanced C# Features

### 18. Generics

**Problem**: Implement generic data structures and methods.

**Solution**:
```csharp
public class GenericStack<T>
{
    private List<T> _items = new List<T>();
    
    public void Push(T item)
    {
        _items.Add(item);
    }
    
    public T Pop()
    {
        if (_items.Count == 0)
            throw new InvalidOperationException("Stack is empty");
        
        T item = _items[_items.Count - 1];
        _items.RemoveAt(_items.Count - 1);
        return item;
    }
}

public static class GenericUtils
{
    public static void Swap<T>(ref T a, ref T b)
    {
        T temp = a;
        a = b;
        b = temp;
    }
    
    public static T Max<T>(T a, T b) where T : IComparable<T>
    {
        return a.CompareTo(b) > 0 ? a : b;
    }
}
```

### 19. Delegates and Events

**Problem**: Demonstrate delegates and events.

**Solution**:
```csharp
public delegate void ProcessCompletedEventHandler(object sender, ProcessCompletedEventArgs e);

public class ProcessCompletedEventArgs : EventArgs
{
    public string Result { get; set; }
    public DateTime CompletionTime { get; set; }
}

public class DataProcessor
{
    public event ProcessCompletedEventHandler ProcessCompleted;
    
    public void ProcessData(string data)
    {
        // Simulate processing
        Thread.Sleep(1000);
        
        var result = $"Processed: {data}";
        OnProcessCompleted(result);
    }
    
    protected virtual void OnProcessCompleted(string result)
    {
        ProcessCompleted?.Invoke(this, new ProcessCompletedEventArgs
        {
            Result = result,
            CompletionTime = DateTime.Now
        });
    }
}
```

### 20. Reflection

**Problem**: Use reflection to inspect and manipulate types at runtime.

**Solution**:
```csharp
public class ReflectionExample
{
    public static void InspectType(Type type)
    {
        Console.WriteLine($"Type: {type.Name}");
        Console.WriteLine($"Full Name: {type.FullName}");
        Console.WriteLine($"Is Class: {type.IsClass}");
        Console.WriteLine($"Is Interface: {type.IsInterface}");
        
        Console.WriteLine("\nProperties:");
        foreach (var prop in type.GetProperties())
        {
            Console.WriteLine($"  {prop.PropertyType.Name} {prop.Name}");
        }
        
        Console.WriteLine("\nMethods:");
        foreach (var method in type.GetMethods())
        {
            Console.WriteLine($"  {method.ReturnType.Name} {method.Name}");
        }
    }
    
    public static T CreateInstance<T>() where T : class
    {
        return Activator.CreateInstance<T>();
    }
}
```

---

## Summary

This collection covers essential C# concepts commonly tested in interviews:

1. **Basic Programming**: String manipulation, array operations, mathematical problems
2. **Data Structures**: Custom implementations of common data structures
3. **Algorithms**: Sorting, searching, and recursive algorithms
4. **OOP**: Inheritance, interfaces, and polymorphism
5. **LINQ**: Query operations and data manipulation
6. **Async Programming**: Modern asynchronous patterns
7. **Design Patterns**: Common software design patterns
8. **Advanced Features**: Generics, delegates, events, and reflection

Each example includes:
- Clear problem statement
- Complete solution with comments
- Time and space complexity analysis
- Alternative approaches where applicable

Practice these examples to build confidence for C# programming interviews! 