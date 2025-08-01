using System;
using System.Collections.Generic;

namespace CSharpInterviewExamples.DesignPatterns
{
    /// <summary>
    /// Singleton Pattern - Ensures a class has only one instance
    /// </summary>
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
    
    /// <summary>
    /// Factory Pattern - Creates objects without specifying their exact classes
    /// </summary>
    public interface IVehicle
    {
        void Drive();
        string GetVehicleType();
    }
    
    public class Car : IVehicle
    {
        public void Drive()
        {
            Console.WriteLine("Driving a car");
        }
        
        public string GetVehicleType()
        {
            return "Car";
        }
    }
    
    public class Motorcycle : IVehicle
    {
        public void Drive()
        {
            Console.WriteLine("Riding a motorcycle");
        }
        
        public string GetVehicleType()
        {
            return "Motorcycle";
        }
    }
    
    public class Truck : IVehicle
    {
        public void Drive()
        {
            Console.WriteLine("Driving a truck");
        }
        
        public string GetVehicleType()
        {
            return "Truck";
        }
    }
    
    public class VehicleFactory
    {
        public static IVehicle CreateVehicle(string vehicleType)
        {
            return vehicleType.ToLower() switch
            {
                "car" => new Car(),
                "motorcycle" => new Motorcycle(),
                "truck" => new Truck(),
                _ => throw new ArgumentException($"Unknown vehicle type: {vehicleType}")
            };
        }
    }
    
    /// <summary>
    /// Observer Pattern - Defines a one-to-many dependency between objects
    /// </summary>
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
    
    /// <summary>
    /// Strategy Pattern - Defines a family of algorithms and makes them interchangeable
    /// </summary>
    public interface IPaymentStrategy
    {
        void Pay(decimal amount);
    }
    
    public class CreditCardPayment : IPaymentStrategy
    {
        private string _cardNumber;
        
        public CreditCardPayment(string cardNumber)
        {
            _cardNumber = cardNumber;
        }
        
        public void Pay(decimal amount)
        {
            Console.WriteLine($"Paid ${amount} using Credit Card ending in {_cardNumber[^4..]}");
        }
    }
    
    public class PayPalPayment : IPaymentStrategy
    {
        private string _email;
        
        public PayPalPayment(string email)
        {
            _email = email;
        }
        
        public void Pay(decimal amount)
        {
            Console.WriteLine($"Paid ${amount} using PayPal account {_email}");
        }
    }
    
    public class CashPayment : IPaymentStrategy
    {
        public void Pay(decimal amount)
        {
            Console.WriteLine($"Paid ${amount} in cash");
        }
    }
    
    public class ShoppingCart
    {
        private IPaymentStrategy _paymentStrategy;
        private decimal _total = 0;
        
        public void AddItem(decimal price)
        {
            _total += price;
            Console.WriteLine($"Added item: ${price}, Total: ${_total}");
        }
        
        public void SetPaymentStrategy(IPaymentStrategy strategy)
        {
            _paymentStrategy = strategy;
        }
        
        public void Checkout()
        {
            if (_paymentStrategy == null)
            {
                Console.WriteLine("Please select a payment method");
                return;
            }
            
            _paymentStrategy.Pay(_total);
            _total = 0;
        }
    }
    
    /// <summary>
    /// Command Pattern - Encapsulates a request as an object
    /// </summary>
    public interface ICommand
    {
        void Execute();
        void Undo();
    }
    
    public class Light
    {
        public void TurnOn()
        {
            Console.WriteLine("Light is ON");
        }
        
        public void TurnOff()
        {
            Console.WriteLine("Light is OFF");
        }
    }
    
    public class LightOnCommand : ICommand
    {
        private Light _light;
        
        public LightOnCommand(Light light)
        {
            _light = light;
        }
        
        public void Execute()
        {
            _light.TurnOn();
        }
        
        public void Undo()
        {
            _light.TurnOff();
        }
    }
    
    public class LightOffCommand : ICommand
    {
        private Light _light;
        
        public LightOffCommand(Light light)
        {
            _light = light;
        }
        
        public void Execute()
        {
            _light.TurnOff();
        }
        
        public void Undo()
        {
            _light.TurnOn();
        }
    }
    
    public class RemoteControl
    {
        private ICommand _command;
        
        public void SetCommand(ICommand command)
        {
            _command = command;
        }
        
        public void PressButton()
        {
            _command?.Execute();
        }
        
        public void PressUndo()
        {
            _command?.Undo();
        }
    }
    
    /// <summary>
    /// Decorator Pattern - Attaches additional responsibilities to an object dynamically
    /// </summary>
    public interface ICoffee
    {
        string GetDescription();
        decimal GetCost();
    }
    
    public class SimpleCoffee : ICoffee
    {
        public string GetDescription()
        {
            return "Simple Coffee";
        }
        
        public decimal GetCost()
        {
            return 2.00m;
        }
    }
    
    public abstract class CoffeeDecorator : ICoffee
    {
        protected ICoffee _coffee;
        
        public CoffeeDecorator(ICoffee coffee)
        {
            _coffee = coffee;
        }
        
        public virtual string GetDescription()
        {
            return _coffee.GetDescription();
        }
        
        public virtual decimal GetCost()
        {
            return _coffee.GetCost();
        }
    }
    
    public class MilkDecorator : CoffeeDecorator
    {
        public MilkDecorator(ICoffee coffee) : base(coffee) { }
        
        public override string GetDescription()
        {
            return _coffee.GetDescription() + ", Milk";
        }
        
        public override decimal GetCost()
        {
            return _coffee.GetCost() + 0.50m;
        }
    }
    
    public class SugarDecorator : CoffeeDecorator
    {
        public SugarDecorator(ICoffee coffee) : base(coffee) { }
        
        public override string GetDescription()
        {
            return _coffee.GetDescription() + ", Sugar";
        }
        
        public override decimal GetCost()
        {
            return _coffee.GetCost() + 0.25m;
        }
    }
    
    /// <summary>
    /// Demo class to test all design patterns
    /// </summary>
    public static class DesignPatternsDemo
    {
        /// <summary>
        /// Demonstrates all design patterns
        /// </summary>
        public static void Demo()
        {
            Console.WriteLine("=== Design Patterns Demo ===");
            
            // Singleton Pattern
            Console.WriteLine("\n1. Singleton Pattern:");
            var singleton1 = Singleton.Instance;
            var singleton2 = Singleton.Instance;
            Console.WriteLine($"Are instances the same? {ReferenceEquals(singleton1, singleton2)}");
            singleton1.DoSomething();
            
            // Factory Pattern
            Console.WriteLine("\n2. Factory Pattern:");
            var car = VehicleFactory.CreateVehicle("car");
            var motorcycle = VehicleFactory.CreateVehicle("motorcycle");
            var truck = VehicleFactory.CreateVehicle("truck");
            
            car.Drive();
            motorcycle.Drive();
            truck.Drive();
            
            // Observer Pattern
            Console.WriteLine("\n3. Observer Pattern:");
            var subject = new Subject();
            var observer1 = new ConcreteObserver("Observer 1");
            var observer2 = new ConcreteObserver("Observer 2");
            
            subject.Attach(observer1);
            subject.Attach(observer2);
            subject.Notify("Hello Observers!");
            
            subject.Detach(observer1);
            subject.Notify("Observer 1 left");
            
            // Strategy Pattern
            Console.WriteLine("\n4. Strategy Pattern:");
            var cart = new ShoppingCart();
            cart.AddItem(50.00m);
            cart.AddItem(25.00m);
            
            cart.SetPaymentStrategy(new CreditCardPayment("1234567890123456"));
            cart.Checkout();
            
            cart.AddItem(30.00m);
            cart.SetPaymentStrategy(new PayPalPayment("user@example.com"));
            cart.Checkout();
            
            // Command Pattern
            Console.WriteLine("\n5. Command Pattern:");
            var light = new Light();
            var lightOn = new LightOnCommand(light);
            var lightOff = new LightOffCommand(light);
            
            var remote = new RemoteControl();
            remote.SetCommand(lightOn);
            remote.PressButton();
            remote.PressUndo();
            
            remote.SetCommand(lightOff);
            remote.PressButton();
            remote.PressUndo();
            
            // Decorator Pattern
            Console.WriteLine("\n6. Decorator Pattern:");
            ICoffee coffee = new SimpleCoffee();
            Console.WriteLine($"{coffee.GetDescription()}: ${coffee.GetCost()}");
            
            coffee = new MilkDecorator(coffee);
            Console.WriteLine($"{coffee.GetDescription()}: ${coffee.GetCost()}");
            
            coffee = new SugarDecorator(coffee);
            Console.WriteLine($"{coffee.GetDescription()}: ${coffee.GetCost()}");
        }
    }
} 