using NUnit.Framework;
using CalculatorApp;

namespace CalculatorTests
{
    public class Tests
    {
        [Test]
        public void TestAddition()
        {
            Calculator calc = new Calculator(5, 3, '+');
            Assert.That(calc.Calculate(), Is.EqualTo(8));
        }

        [Test]
        public void TestSubtraction()
        {
            Calculator calc = new Calculator(10, 4, '-');
            Assert.That(calc.Calculate(), Is.EqualTo(6));
        }

        [Test]
        public void TestDivisionByZero()
        {
            Calculator calc = new Calculator(10, 0, '/');
            Assert.Throws<DivideByZeroException>(() => calc.Calculate());
        }

        [Test]
        public void TestInvalidOperation()
        {
            Calculator calc = new Calculator(10, 5, '%');
            Assert.Throws<InvalidOperationException>(() => calc.Calculate());
        }
    }
}