using System;
using System.Collections.Generic;

namespace CSharpInterviewExamples.DataStructures
{
    /// <summary>
    /// Custom Stack implementation with generic support
    /// Implements LIFO (Last In, First Out) data structure
    /// </summary>
    /// <typeparam name="T">Type of elements in the stack</typeparam>
    public class CustomStack<T>
    {
        private List<T> _items;
        
        /// <summary>
        /// Initializes a new instance of the CustomStack class
        /// </summary>
        public CustomStack()
        {
            _items = new List<T>();
        }
        
        /// <summary>
        /// Initializes a new instance of the CustomStack class with initial capacity
        /// </summary>
        /// <param name="capacity">Initial capacity of the stack</param>
        public CustomStack(int capacity)
        {
            _items = new List<T>(capacity);
        }
        
        /// <summary>
        /// Adds an item to the top of the stack
        /// Time Complexity: O(1) amortized
        /// </summary>
        /// <param name="item">The item to add</param>
        public void Push(T item)
        {
            _items.Add(item);
        }
        
        /// <summary>
        /// Removes and returns the item at the top of the stack
        /// Time Complexity: O(1)
        /// </summary>
        /// <returns>The item at the top of the stack</returns>
        /// <exception cref="InvalidOperationException">Thrown when stack is empty</exception>
        public T Pop()
        {
            if (IsEmpty())
                throw new InvalidOperationException("Stack is empty");
            
            T item = _items[_items.Count - 1];
            _items.RemoveAt(_items.Count - 1);
            return item;
        }
        
        /// <summary>
        /// Returns the item at the top of the stack without removing it
        /// Time Complexity: O(1)
        /// </summary>
        /// <returns>The item at the top of the stack</returns>
        /// <exception cref="InvalidOperationException">Thrown when stack is empty</exception>
        public T Peek()
        {
            if (IsEmpty())
                throw new InvalidOperationException("Stack is empty");
            
            return _items[_items.Count - 1];
        }
        
        /// <summary>
        /// Checks if the stack is empty
        /// </summary>
        /// <returns>True if stack is empty, false otherwise</returns>
        public bool IsEmpty()
        {
            return _items.Count == 0;
        }
        
        /// <summary>
        /// Gets the number of items in the stack
        /// </summary>
        public int Count => _items.Count;
        
        /// <summary>
        /// Removes all items from the stack
        /// </summary>
        public void Clear()
        {
            _items.Clear();
        }
        
        /// <summary>
        /// Checks if the stack contains a specific item
        /// Time Complexity: O(n)
        /// </summary>
        /// <param name="item">The item to search for</param>
        /// <returns>True if item is found, false otherwise</returns>
        public bool Contains(T item)
        {
            return _items.Contains(item);
        }
        
        /// <summary>
        /// Converts the stack to an array
        /// </summary>
        /// <returns>Array containing all items in the stack</returns>
        public T[] ToArray()
        {
            return _items.ToArray();
        }
        
        /// <summary>
        /// Returns a string representation of the stack
        /// </summary>
        /// <returns>String representation</returns>
        public override string ToString()
        {
            return $"[{string.Join(", ", _items)}]";
        }
    }
    
    /// <summary>
    /// Extended stack with additional functionality
    /// </summary>
    /// <typeparam name="T">Type of elements in the stack</typeparam>
    public class ExtendedStack<T>
    {
        private CustomStack<T> _mainStack;
        private CustomStack<T> _minStack; // For tracking minimum element
        
        public ExtendedStack()
        {
            _mainStack = new CustomStack<T>();
            _minStack = new CustomStack<T>();
        }
        
        /// <summary>
        /// Pushes an item onto the stack and updates minimum tracking
        /// </summary>
        /// <param name="item">Item to push</param>
        public void Push(T item)
        {
            _mainStack.Push(item);
            
            // Update minimum stack
            if (_minStack.IsEmpty() || Comparer<T>.Default.Compare(item, _minStack.Peek()) <= 0)
            {
                _minStack.Push(item);
            }
        }
        
        /// <summary>
        /// Pops an item from the stack and updates minimum tracking
        /// </summary>
        /// <returns>Popped item</returns>
        public T Pop()
        {
            T item = _mainStack.Pop();
            
            // Update minimum stack
            if (Comparer<T>.Default.Compare(item, _minStack.Peek()) == 0)
            {
                _minStack.Pop();
            }
            
            return item;
        }
        
        /// <summary>
        /// Gets the minimum element in the stack
        /// Time Complexity: O(1)
        /// </summary>
        /// <returns>Minimum element</returns>
        public T GetMin()
        {
            if (_minStack.IsEmpty())
                throw new InvalidOperationException("Stack is empty");
            
            return _minStack.Peek();
        }
        
        /// <summary>
        /// Gets the top element without removing it
        /// </summary>
        /// <returns>Top element</returns>
        public T Peek()
        {
            return _mainStack.Peek();
        }
        
        /// <summary>
        /// Checks if stack is empty
        /// </summary>
        /// <returns>True if empty</returns>
        public bool IsEmpty()
        {
            return _mainStack.IsEmpty();
        }
        
        /// <summary>
        /// Gets the count of elements
        /// </summary>
        public int Count => _mainStack.Count;
    }
    
    /// <summary>
    /// Demo class to test stack implementations
    /// </summary>
    public static class StackDemo
    {
        /// <summary>
        /// Demonstrates basic stack operations
        /// </summary>
        public static void Demo()
        {
            Console.WriteLine("=== Custom Stack Demo ===");
            
            var stack = new CustomStack<int>();
            
            // Push operations
            Console.WriteLine("Pushing elements: 1, 2, 3, 4, 5");
            stack.Push(1);
            stack.Push(2);
            stack.Push(3);
            stack.Push(4);
            stack.Push(5);
            
            Console.WriteLine($"Stack: {stack}");
            Console.WriteLine($"Count: {stack.Count}");
            Console.WriteLine($"Is Empty: {stack.IsEmpty()}");
            
            // Peek operation
            Console.WriteLine($"Peek: {stack.Peek()}");
            
            // Pop operations
            Console.WriteLine("\nPopping elements:");
            while (!stack.IsEmpty())
            {
                Console.WriteLine($"Popped: {stack.Pop()}");
            }
            
            Console.WriteLine($"Is Empty: {stack.IsEmpty()}");
            
            // Test exception
            try
            {
                stack.Pop();
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Exception caught: {ex.Message}");
            }
            
            Console.WriteLine("\n=== Extended Stack Demo ===");
            
            var extStack = new ExtendedStack<int>();
            
            // Push with minimum tracking
            int[] numbers = { 3, 5, 2, 1, 4 };
            foreach (int num in numbers)
            {
                extStack.Push(num);
                Console.WriteLine($"Pushed: {num}, Min: {extStack.GetMin()}");
            }
            
            // Pop with minimum tracking
            Console.WriteLine("\nPopping elements:");
            while (!extStack.IsEmpty())
            {
                int min = extStack.GetMin();
                int popped = extStack.Pop();
                Console.WriteLine($"Popped: {popped}, Min: {min}");
            }
        }
    }
} 