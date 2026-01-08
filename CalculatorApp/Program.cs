using System;

namespace CalculatorApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Calculator calc = new Calculator(10, 5, '+');
            Console.WriteLine($"Result: {calc.Calculate()}");
        }
    }
}