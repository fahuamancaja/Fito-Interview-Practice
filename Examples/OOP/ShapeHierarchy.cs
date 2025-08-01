using System;

namespace CSharpInterviewExamples.OOP
{
    /// <summary>
    /// Abstract base class for all shapes
    /// Demonstrates abstract classes and polymorphism
    /// </summary>
    public abstract class Shape
    {
        /// <summary>
        /// Gets or sets the name of the shape
        /// </summary>
        public string Name { get; set; }
        
        /// <summary>
        /// Gets or sets the color of the shape
        /// </summary>
        public string Color { get; set; }
        
        /// <summary>
        /// Initializes a new instance of the Shape class
        /// </summary>
        /// <param name="name">Name of the shape</param>
        /// <param name="color">Color of the shape</param>
        protected Shape(string name, string color)
        {
            Name = name;
            Color = color;
        }
        
        /// <summary>
        /// Abstract method to calculate area
        /// Must be implemented by derived classes
        /// </summary>
        /// <returns>Area of the shape</returns>
        public abstract double CalculateArea();
        
        /// <summary>
        /// Abstract method to calculate perimeter
        /// Must be implemented by derived classes
        /// </summary>
        /// <returns>Perimeter of the shape</returns>
        public abstract double CalculatePerimeter();
        
        /// <summary>
        /// Virtual method that can be overridden by derived classes
        /// </summary>
        /// <returns>String representation of the shape</returns>
        public virtual string GetDescription()
        {
            return $"A {Color} {Name}";
        }
        
        /// <summary>
        /// Override of ToString method
        /// </summary>
        /// <returns>String representation</returns>
        public override string ToString()
        {
            return $"{GetDescription()} - Area: {CalculateArea():F2}, Perimeter: {CalculatePerimeter():F2}";
        }
    }
    
    /// <summary>
    /// Circle class inheriting from Shape
    /// </summary>
    public class Circle : Shape
    {
        /// <summary>
        /// Gets or sets the radius of the circle
        /// </summary>
        public double Radius { get; set; }
        
        /// <summary>
        /// Initializes a new instance of the Circle class
        /// </summary>
        /// <param name="radius">Radius of the circle</param>
        /// <param name="color">Color of the circle</param>
        public Circle(double radius, string color = "Red") : base("Circle", color)
        {
            Radius = radius;
        }
        
        /// <summary>
        /// Calculates the area of the circle
        /// </summary>
        /// <returns>Area of the circle</returns>
        public override double CalculateArea()
        {
            return Math.PI * Radius * Radius;
        }
        
        /// <summary>
        /// Calculates the perimeter (circumference) of the circle
        /// </summary>
        /// <returns>Perimeter of the circle</returns>
        public override double CalculatePerimeter()
        {
            return 2 * Math.PI * Radius;
        }
        
        /// <summary>
        /// Override of GetDescription method
        /// </summary>
        /// <returns>String description of the circle</returns>
        public override string GetDescription()
        {
            return $"A {Color} circle with radius {Radius}";
        }
    }
    
    /// <summary>
    /// Rectangle class inheriting from Shape
    /// </summary>
    public class Rectangle : Shape
    {
        /// <summary>
        /// Gets or sets the width of the rectangle
        /// </summary>
        public double Width { get; set; }
        
        /// <summary>
        /// Gets or sets the height of the rectangle
        /// </summary>
        public double Height { get; set; }
        
        /// <summary>
        /// Initializes a new instance of the Rectangle class
        /// </summary>
        /// <param name="width">Width of the rectangle</param>
        /// <param name="height">Height of the rectangle</param>
        /// <param name="color">Color of the rectangle</param>
        public Rectangle(double width, double height, string color = "Blue") : base("Rectangle", color)
        {
            Width = width;
            Height = height;
        }
        
        /// <summary>
        /// Calculates the area of the rectangle
        /// </summary>
        /// <returns>Area of the rectangle</returns>
        public override double CalculateArea()
        {
            return Width * Height;
        }
        
        /// <summary>
        /// Calculates the perimeter of the rectangle
        /// </summary>
        /// <returns>Perimeter of the rectangle</returns>
        public override double CalculatePerimeter()
        {
            return 2 * (Width + Height);
        }
        
        /// <summary>
        /// Checks if the rectangle is a square
        /// </summary>
        /// <returns>True if width equals height</returns>
        public bool IsSquare()
        {
            return Width == Height;
        }
        
        /// <summary>
        /// Override of GetDescription method
        /// </summary>
        /// <returns>String description of the rectangle</returns>
        public override string GetDescription()
        {
            string type = IsSquare() ? "square" : "rectangle";
            return $"A {Color} {type} with width {Width} and height {Height}";
        }
    }
    
    /// <summary>
    /// Triangle class inheriting from Shape
    /// </summary>
    public class Triangle : Shape
    {
        /// <summary>
        /// Gets or sets the first side of the triangle
        /// </summary>
        public double SideA { get; set; }
        
        /// <summary>
        /// Gets or sets the second side of the triangle
        /// </summary>
        public double SideB { get; set; }
        
        /// <summary>
        /// Gets or sets the third side of the triangle
        /// </summary>
        public double SideC { get; set; }
        
        /// <summary>
        /// Initializes a new instance of the Triangle class
        /// </summary>
        /// <param name="sideA">First side</param>
        /// <param name="sideB">Second side</param>
        /// <param name="sideC">Third side</param>
        /// <param name="color">Color of the triangle</param>
        public Triangle(double sideA, double sideB, double sideC, string color = "Green") : base("Triangle", color)
        {
            SideA = sideA;
            SideB = sideB;
            SideC = sideC;
        }
        
        /// <summary>
        /// Calculates the area of the triangle using Heron's formula
        /// </summary>
        /// <returns>Area of the triangle</returns>
        public override double CalculateArea()
        {
            double s = (SideA + SideB + SideC) / 2; // Semi-perimeter
            return Math.Sqrt(s * (s - SideA) * (s - SideB) * (s - SideC));
        }
        
        /// <summary>
        /// Calculates the perimeter of the triangle
        /// </summary>
        /// <returns>Perimeter of the triangle</returns>
        public override double CalculatePerimeter()
        {
            return SideA + SideB + SideC;
        }
        
        /// <summary>
        /// Checks if the triangle is equilateral
        /// </summary>
        /// <returns>True if all sides are equal</returns>
        public bool IsEquilateral()
        {
            return SideA == SideB && SideB == SideC;
        }
        
        /// <summary>
        /// Checks if the triangle is isosceles
        /// </summary>
        /// <returns>True if two sides are equal</returns>
        public bool IsIsosceles()
        {
            return SideA == SideB || SideB == SideC || SideA == SideC;
        }
        
        /// <summary>
        /// Override of GetDescription method
        /// </summary>
        /// <returns>String description of the triangle</returns>
        public override string GetDescription()
        {
            string type = IsEquilateral() ? "equilateral triangle" : 
                         IsIsosceles() ? "isosceles triangle" : "scalene triangle";
            return $"A {Color} {type} with sides {SideA}, {SideB}, {SideC}";
        }
    }
    
    /// <summary>
    /// Interface for shapes that can be drawn
    /// </summary>
    public interface IDrawable
    {
        void Draw();
        void Erase();
    }
    
    /// <summary>
    /// Interface for shapes that can be resized
    /// </summary>
    public interface IResizable
    {
        void Resize(double factor);
    }
    
    /// <summary>
    /// Square class implementing multiple interfaces
    /// </summary>
    public class Square : Rectangle, IDrawable, IResizable
    {
        /// <summary>
        /// Initializes a new instance of the Square class
        /// </summary>
        /// <param name="side">Side length of the square</param>
        /// <param name="color">Color of the square</param>
        public Square(double side, string color = "Purple") : base(side, side, color)
        {
            Name = "Square";
        }
        
        /// <summary>
        /// Gets or sets the side length of the square
        /// </summary>
        public double Side
        {
            get { return Width; }
            set { Width = Height = value; }
        }
        
        /// <summary>
        /// Implementation of IDrawable interface
        /// </summary>
        public void Draw()
        {
            Console.WriteLine($"Drawing a {Color} square with side length {Side}");
        }
        
        /// <summary>
        /// Implementation of IDrawable interface
        /// </summary>
        public void Erase()
        {
            Console.WriteLine($"Erasing the {Color} square");
        }
        
        /// <summary>
        /// Implementation of IResizable interface
        /// </summary>
        /// <param name="factor">Resize factor</param>
        public void Resize(double factor)
        {
            Side *= factor;
            Console.WriteLine($"Square resized by factor {factor}. New side length: {Side}");
        }
    }
    
    /// <summary>
    /// Demo class to test the shape hierarchy
    /// </summary>
    public static class ShapeDemo
    {
        /// <summary>
        /// Demonstrates the shape hierarchy and polymorphism
        /// </summary>
        public static void Demo()
        {
            Console.WriteLine("=== Shape Hierarchy Demo ===");
            
            // Create different shapes
            Shape[] shapes = {
                new Circle(5, "Red"),
                new Rectangle(4, 6, "Blue"),
                new Triangle(3, 4, 5, "Green"),
                new Square(4, "Purple")
            };
            
            // Demonstrate polymorphism
            Console.WriteLine("Polymorphic behavior:");
            foreach (Shape shape in shapes)
            {
                Console.WriteLine(shape);
            }
            
            Console.WriteLine("\n=== Interface Demo ===");
            
            // Test interfaces
            var square = new Square(3, "Orange");
            square.Draw();
            square.Resize(2.0);
            square.Erase();
            
            Console.WriteLine("\n=== Type Checking Demo ===");
            
            // Demonstrate type checking and casting
            foreach (Shape shape in shapes)
            {
                Console.WriteLine($"Shape: {shape.Name}");
                
                if (shape is Circle circle)
                {
                    Console.WriteLine($"  Radius: {circle.Radius}");
                }
                else if (shape is Rectangle rect)
                {
                    Console.WriteLine($"  Width: {rect.Width}, Height: {rect.Height}");
                    if (rect.IsSquare())
                        Console.WriteLine("  This is a square!");
                }
                else if (shape is Triangle triangle)
                {
                    Console.WriteLine($"  Sides: {triangle.SideA}, {triangle.SideB}, {triangle.SideC}");
                    if (triangle.IsEquilateral())
                        Console.WriteLine("  This is an equilateral triangle!");
                    else if (triangle.IsIsosceles())
                        Console.WriteLine("  This is an isosceles triangle!");
                }
                
                Console.WriteLine();
            }
        }
    }
} 