using System;
using System.Collections.Generic;
using System.Linq;

namespace CSharpInterviewExamples.LINQ
{
    /// <summary>
    /// Person class for LINQ examples
    /// </summary>
    public class Person
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string City { get; set; }
        public decimal Salary { get; set; }
        public string Department { get; set; }
        
        public Person(int id, string name, int age, string city, decimal salary, string department)
        {
            Id = id;
            Name = name;
            Age = age;
            City = city;
            Salary = salary;
            Department = department;
        }
        
        public override string ToString()
        {
            return $"{Name} ({Age}) from {City} - {Department} - ${Salary:N0}";
        }
    }
    
    /// <summary>
    /// Product class for LINQ examples
    /// </summary>
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        
        public Product(int id, string name, string category, decimal price, int stock)
        {
            Id = id;
            Name = name;
            Category = category;
            Price = price;
            Stock = stock;
        }
    }
    
    /// <summary>
    /// Comprehensive LINQ examples for interviews
    /// </summary>
    public static class LinqExamples
    {
        /// <summary>
        /// Demonstrates basic LINQ operations
        /// </summary>
        public static void BasicOperations()
        {
            Console.WriteLine("=== Basic LINQ Operations ===");
            
            var people = GetSamplePeople();
            
            // Filtering
            var adults = people.Where(p => p.Age >= 18);
            Console.WriteLine($"Adults: {adults.Count()}");
            
            // Projection
            var names = people.Select(p => p.Name);
            Console.WriteLine($"Names: {string.Join(", ", names)}");
            
            // Ordering
            var orderedByAge = people.OrderBy(p => p.Age);
            Console.WriteLine("Ordered by age:");
            foreach (var person in orderedByAge)
            {
                Console.WriteLine($"  {person.Name} - {person.Age}");
            }
            
            // Complex filtering and projection
            var highEarners = people
                .Where(p => p.Salary > 50000)
                .OrderByDescending(p => p.Salary)
                .Select(p => new { p.Name, p.Salary });
            
            Console.WriteLine("\nHigh earners:");
            foreach (var earner in highEarners)
            {
                Console.WriteLine($"  {earner.Name} - ${earner.Salary:N0}");
            }
        }
        
        /// <summary>
        /// Demonstrates aggregation operations
        /// </summary>
        public static void AggregationOperations()
        {
            Console.WriteLine("\n=== Aggregation Operations ===");
            
            var people = GetSamplePeople();
            
            // Count
            var totalPeople = people.Count();
            var adultsCount = people.Count(p => p.Age >= 18);
            Console.WriteLine($"Total people: {totalPeople}, Adults: {adultsCount}");
            
            // Sum
            var totalSalary = people.Sum(p => p.Salary);
            Console.WriteLine($"Total salary: ${totalSalary:N0}");
            
            // Average
            var averageAge = people.Average(p => p.Age);
            var averageSalary = people.Average(p => p.Salary);
            Console.WriteLine($"Average age: {averageAge:F1}, Average salary: ${averageSalary:N0}");
            
            // Min/Max
            var youngest = people.Min(p => p.Age);
            var oldest = people.Max(p => p.Age);
            var lowestSalary = people.Min(p => p.Salary);
            var highestSalary = people.Max(p => p.Salary);
            
            Console.WriteLine($"Age range: {youngest} - {oldest}");
            Console.WriteLine($"Salary range: ${lowestSalary:N0} - ${highestSalary:N0}");
            
            // First/Last
            var firstPerson = people.First();
            var lastPerson = people.Last();
            var firstAdult = people.FirstOrDefault(p => p.Age >= 18);
            
            Console.WriteLine($"First: {firstPerson.Name}, Last: {lastPerson.Name}");
            Console.WriteLine($"First adult: {firstAdult?.Name}");
        }
        
        /// <summary>
        /// Demonstrates grouping operations
        /// </summary>
        public static void GroupingOperations()
        {
            Console.WriteLine("\n=== Grouping Operations ===");
            
            var people = GetSamplePeople();
            
            // Group by city
            var groupedByCity = people.GroupBy(p => p.City);
            Console.WriteLine("People grouped by city:");
            foreach (var group in groupedByCity)
            {
                Console.WriteLine($"  {group.Key}: {group.Count()} people");
                foreach (var person in group)
                {
                    Console.WriteLine($"    - {person.Name}");
                }
            }
            
            // Group by department with aggregation
            var deptStats = people.GroupBy(p => p.Department)
                .Select(g => new
                {
                    Department = g.Key,
                    Count = g.Count(),
                    AvgSalary = g.Average(p => p.Salary),
                    AvgAge = g.Average(p => p.Age)
                });
            
            Console.WriteLine("\nDepartment statistics:");
            foreach (var dept in deptStats)
            {
                Console.WriteLine($"  {dept.Department}: {dept.Count} people, " +
                                $"Avg salary: ${dept.AvgSalary:N0}, Avg age: {dept.AvgAge:F1}");
            }
            
            // Group by age range
            var ageGroups = people.GroupBy(p => p.Age / 10 * 10)
                .OrderBy(g => g.Key)
                .Select(g => new
                {
                    AgeRange = $"{g.Key}-{g.Key + 9}",
                    Count = g.Count(),
                    People = g.Select(p => p.Name).ToList()
                });
            
            Console.WriteLine("\nAge groups:");
            foreach (var group in ageGroups)
            {
                Console.WriteLine($"  {group.AgeRange}: {group.Count} people - {string.Join(", ", group.People)}");
            }
        }
        
        /// <summary>
        /// Demonstrates joining operations
        /// </summary>
        public static void JoiningOperations()
        {
            Console.WriteLine("\n=== Joining Operations ===");
            
            var people = GetSamplePeople();
            var products = GetSampleProducts();
            
            // Inner join (using join keyword)
            var personProducts = from p in people
                                join prod in products on p.Department equals prod.Category
                                select new { p.Name, p.Department, prod.Name, prod.Price };
            
            Console.WriteLine("People and their department products:");
            foreach (var item in personProducts)
            {
                Console.WriteLine($"  {item.Name} ({item.Department}) - {item.Name} (${item.Price})");
            }
            
            // Group join
            var deptProducts = from p in people
                              join prod in products on p.Department equals prod.Category into productGroup
                              select new { p.Department, Products = productGroup };
            
            Console.WriteLine("\nDepartments with their products:");
            foreach (var dept in deptProducts)
            {
                Console.WriteLine($"  {dept.Department}:");
                foreach (var product in dept.Products)
                {
                    Console.WriteLine($"    - {product.Name} (${product.Price})");
                }
            }
            
            // Left join using DefaultIfEmpty
            var leftJoin = from p in people
                          join prod in products on p.Department equals prod.Category into productGroup
                          from prod in productGroup.DefaultIfEmpty()
                          select new { p.Name, p.Department, ProductName = prod?.Name ?? "No products" };
            
            Console.WriteLine("\nLeft join (all people with their products):");
            foreach (var item in leftJoin)
            {
                Console.WriteLine($"  {item.Name} ({item.Department}) - {item.ProductName}");
            }
        }
        
        /// <summary>
        /// Demonstrates set operations
        /// </summary>
        public static void SetOperations()
        {
            Console.WriteLine("\n=== Set Operations ===");
            
            var numbers1 = new[] { 1, 2, 3, 4, 5 };
            var numbers2 = new[] { 4, 5, 6, 7, 8 };
            
            // Union
            var union = numbers1.Union(numbers2);
            Console.WriteLine($"Union: [{string.Join(", ", union)}]");
            
            // Intersection
            var intersection = numbers1.Intersect(numbers2);
            Console.WriteLine($"Intersection: [{string.Join(", ", intersection)}]");
            
            // Difference
            var except = numbers1.Except(numbers2);
            Console.WriteLine($"Difference (1 - 2): [{string.Join(", ", except)}]");
            
            // Distinct
            var duplicates = new[] { 1, 2, 2, 3, 3, 3, 4, 4, 4, 4 };
            var distinct = duplicates.Distinct();
            Console.WriteLine($"Distinct: [{string.Join(", ", distinct)}]");
        }
        
        /// <summary>
        /// Demonstrates partitioning and pagination
        /// </summary>
        public static void PartitioningOperations()
        {
            Console.WriteLine("\n=== Partitioning Operations ===");
            
            var people = GetSamplePeople();
            
            // Take
            var first3 = people.Take(3);
            Console.WriteLine("First 3 people:");
            foreach (var person in first3)
            {
                Console.WriteLine($"  {person.Name}");
            }
            
            // Skip
            var skip2 = people.Skip(2);
            Console.WriteLine("\nSkip first 2 people:");
            foreach (var person in skip2)
            {
                Console.WriteLine($"  {person.Name}");
            }
            
            // TakeWhile
            var takeWhileYoung = people.TakeWhile(p => p.Age < 30);
            Console.WriteLine("\nTake while age < 30:");
            foreach (var person in takeWhileYoung)
            {
                Console.WriteLine($"  {person.Name} ({person.Age})");
            }
            
            // SkipWhile
            var skipWhileYoung = people.SkipWhile(p => p.Age < 30);
            Console.WriteLine("\nSkip while age < 30:");
            foreach (var person in skipWhileYoung)
            {
                Console.WriteLine($"  {person.Name} ({person.Age})");
            }
            
            // Pagination example
            int pageSize = 2;
            int pageNumber = 1;
            var page = people.Skip((pageNumber - 1) * pageSize).Take(pageSize);
            
            Console.WriteLine($"\nPage {pageNumber} (size {pageSize}):");
            foreach (var person in page)
            {
                Console.WriteLine($"  {person.Name}");
            }
        }
        
        /// <summary>
        /// Demonstrates query syntax vs method syntax
        /// </summary>
        public static void QueryVsMethodSyntax()
        {
            Console.WriteLine("\n=== Query vs Method Syntax ===");
            
            var people = GetSamplePeople();
            
            // Method syntax
            var methodResult = people
                .Where(p => p.Age > 25)
                .OrderBy(p => p.Name)
                .Select(p => new { p.Name, p.Age, p.Salary });
            
            // Query syntax
            var queryResult = from p in people
                             where p.Age > 25
                             orderby p.Name
                             select new { p.Name, p.Age, p.Salary };
            
            Console.WriteLine("Method syntax result:");
            foreach (var person in methodResult)
            {
                Console.WriteLine($"  {person.Name} ({person.Age}) - ${person.Salary:N0}");
            }
            
            Console.WriteLine("\nQuery syntax result:");
            foreach (var person in queryResult)
            {
                Console.WriteLine($"  {person.Name} ({person.Age}) - ${person.Salary:N0}");
            }
        }
        
        /// <summary>
        /// Demonstrates advanced LINQ operations
        /// </summary>
        public static void AdvancedOperations()
        {
            Console.WriteLine("\n=== Advanced LINQ Operations ===");
            
            var people = GetSamplePeople();
            
            // Any/All
            var hasHighEarner = people.Any(p => p.Salary > 100000);
            var allAdults = people.All(p => p.Age >= 18);
            Console.WriteLine($"Has high earner: {hasHighEarner}");
            Console.WriteLine($"All adults: {allAdults}");
            
            // Contains
            var containsJohn = people.Any(p => p.Name.Contains("John"));
            Console.WriteLine($"Contains John: {containsJohn}");
            
            // ElementAt
            var thirdPerson = people.ElementAtOrDefault(2);
            Console.WriteLine($"Third person: {thirdPerson?.Name ?? "Not found"}");
            
            // Single/SingleOrDefault
            var singleJohn = people.SingleOrDefault(p => p.Name == "John");
            Console.WriteLine($"Single John: {singleJohn?.Name ?? "Not found"}");
            
            // Concat
            var morePeople = new[] { new Person(6, "Frank", 45, "Chicago", 75000, "Sales") };
            var allPeople = people.Concat(morePeople);
            Console.WriteLine($"Total people after concat: {allPeople.Count()}");
            
            // Zip
            var names = people.Select(p => p.Name);
            var ages = people.Select(p => p.Age);
            var nameAgePairs = names.Zip(ages, (name, age) => $"{name} ({age})");
            Console.WriteLine($"Name-age pairs: {string.Join(", ", nameAgePairs)}");
        }
        
        /// <summary>
        /// Gets sample people data
        /// </summary>
        private static List<Person> GetSamplePeople()
        {
            return new List<Person>
            {
                new Person(1, "John", 25, "New York", 60000, "Engineering"),
                new Person(2, "Jane", 30, "Los Angeles", 75000, "Marketing"),
                new Person(3, "Bob", 35, "Chicago", 80000, "Engineering"),
                new Person(4, "Alice", 28, "New York", 65000, "Sales"),
                new Person(5, "Charlie", 22, "Boston", 55000, "Engineering")
            };
        }
        
        /// <summary>
        /// Gets sample products data
        /// </summary>
        private static List<Product> GetSampleProducts()
        {
            return new List<Product>
            {
                new Product(1, "Laptop", "Engineering", 1200, 10),
                new Product(2, "Software License", "Engineering", 500, 50),
                new Product(3, "Marketing Campaign", "Marketing", 5000, 5),
                new Product(4, "Sales Training", "Sales", 2000, 20),
                new Product(5, "Office Supplies", "Sales", 100, 100)
            };
        }
        
        /// <summary>
        /// Runs all LINQ examples
        /// </summary>
        public static void Demo()
        {
            BasicOperations();
            AggregationOperations();
            GroupingOperations();
            JoiningOperations();
            SetOperations();
            PartitioningOperations();
            QueryVsMethodSyntax();
            AdvancedOperations();
        }
    }
} 