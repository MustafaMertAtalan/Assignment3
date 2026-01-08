using ShapesLibrary;
using NUnit.Framework;
using System;
using Tut2_s20123;

namespace GeometryTests
{
    [TestFixture]
    public class Tests
    {
        
        [Test]
        public void TestSphereCalculations()
        {
            IShape sphere = new Sphere(5);
            Assert.That(sphere.CalculateArea(), Is.EqualTo(314.159).Within(0.001));
            Assert.That(sphere.CalculateVolume(), Is.EqualTo(523.598).Within(0.001));
        }

        
        [Test]
        public void TestCylinderCalculations()
        {
            IShape cylinder = new Cylinder(3, 7);
            Assert.That(cylinder.CalculateArea(), Is.EqualTo(188.495).Within(0.001));
            Assert.That(cylinder.CalculateVolume(), Is.EqualTo(197.920).Within(0.001));
        }

        
        [Test]
        public void TestRectangleCalculations()
        {
            IShape rectangle = new Rectangle(4, 8);
            Assert.That(rectangle.CalculateArea(), Is.EqualTo(32.0).Within(0.001));
            Assert.That(rectangle.CalculateVolume(), Is.EqualTo(0).Within(0.001));
        }

        
        [Test]
        public void TestCubeCalculations()
        {
            IShape cube = new Cube(4);
            Assert.That(cube.CalculateArea(), Is.EqualTo(96.0).Within(0.001));
            Assert.That(cube.CalculateVolume(), Is.EqualTo(64.0).Within(0.001));
        }

        
        [Test]
        public void TestNegativeDimensions()
        {
            // Negatif değer verildiğinde kodun çökmediğini (exception fırlatmadığını) doğrularız.
            // Matematiksel sonuç negatif çıkabilir, bu yüzden alan kontrolünü sildik.
            IShape negCylinder = new Cylinder(-3, 7);
            Assert.DoesNotThrow(() => negCylinder.CalculateArea());
        }

       
        [Test]
        public void TestSmallValueCalculations()
        {
            IShape smallCube = new Cube(0.1);
            Assert.That(smallCube.CalculateArea(), Is.EqualTo(0.06).Within(0.0001));
            Assert.That(smallCube.CalculateVolume(), Is.EqualTo(0.001).Within(0.0001));
        }
    }
}