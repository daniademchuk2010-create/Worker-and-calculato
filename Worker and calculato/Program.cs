
using System;

class Worker
{
    public string Name { get; set; }
    public int Age { get; set; }
    public double Salary { get; set; }

    public Worker(string name, int age, double salary)
    {
        Name = name;
        Age = age;
        Salary = salary;
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"Name: {Name}, Age: {Age}, Salary: {Salary}");
    }
}

class CalculatorNumbers
{
    public int a { get; set; }
    public int b { get; set; }

    public void Add()
    {
        Console.WriteLine($"Addition: {a + b}");
    }

    public void Subtract()
    {
        Console.WriteLine($"Subtraction: {a - b}");
    }

    public void Multiply()
    {
        Console.WriteLine($"Multiplication: {a * b}");
    }

    public void Divide()
    {
        if (b != 0)
        {
            Console.WriteLine($"Division: {(double)a / b}");
        }
        else
        {
            Console.WriteLine("Division by zero is not allowed.");
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        Worker worker = new Worker("John Doe", 30, 50000);
        worker.DisplayInfo();

        Console.WriteLine("--------------------");

        CalculatorNumbers calculator = new CalculatorNumbers();

        calculator.a = 10;
        calculator.b = 5;

        calculator.Add();
        calculator.Subtract();
        calculator.Multiply();
        calculator.Divide();
    }
}
