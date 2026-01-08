using NUnit.Framework;
using CalculatorApp;
using System;

namespace CalculatorTests
{
    [TestFixture]
    public class Tests
    {
       
        [TestCase(5, 3, '+', 8)]
        [TestCase(-5, -3, '+', -8)]
        [TestCase(10, 4, '-', 6)]
        [TestCase(4, 3, '*', 12)]
        [TestCase(7, 2, '/', 3.5)]
        [TestCase(0, 10, '*', 0)]
        public void TestCalculatorOperations(double a, double b, char op, double expected)
        {
            var calc = new Calculator(a, b, op);
            Assert.That(calc.Calculate(), Is.EqualTo(expected).Within(0.001));
        }

        [Test]
        public void TestDivisionByZero()
        {
            
            var calc = new Calculator(10, 0, '/');
            Assert.Throws<DivideByZeroException>(() => calc.Calculate());
        }

        [Test]
        public void TestInvalidOperation()
        {
            
            var calc = new Calculator(10, 5, '?');
            Assert.Throws<InvalidOperationException>(() => calc.Calculate());
        }
        
        [Test]
        public void TestFloatingPointPrecision()
        {
            
            var calc = new Calculator(0.0001, 0.0001, '*');
            Assert.That(calc.Calculate(), Is.EqualTo(0.00000001).Within(0.000000001));
        }


        [Test]
        public void TestLargeAddition()
        {
            var calc = new Calculator(1000000000, 2000000000, '+');
            Assert.That(calc.Calculate(), Is.EqualTo(3000000000));
        }


        [Test]
        public void TestDivisionByZeroMessage()
        {
            var calc = new Calculator(5, 0, '/');
            var ex = Assert.Throws<DivideByZeroException>(() => calc.Calculate());
            
            Assert.That(ex.Message, Is.EqualTo("Cannot divide by zero."));
        }
    }
}