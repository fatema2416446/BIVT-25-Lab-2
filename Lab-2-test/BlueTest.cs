using Microsoft.VisualStudio.TestTools.UnitTesting;
using BIVT_25_Lab_2;
using System;

namespace LabTwoTests
{
    [TestClass]
    public class BlueTests
    {
        private const double TOL = 0.0001;
        private Blue blue = new Blue();

        [TestMethod]
        public void Problem1_Test()
        {
            // S = sin(x) + sin(2x) + ... + sin(nx)
            double result = blue.Problem1(3, Math.PI / 2);
            // sin(π/2) + sin(π) + sin(3π/2) = 1 + 0 - 1 = 0
            Assert.AreEqual(0, result, TOL);
        }

        [TestMethod]
        public void Problem2_Test()
        {
            double result = blue.Problem2(3);
            // Series: -5/1! + 5^2/2! - 5^3/3!
            double expected = (-5.0 / 1) + (25.0 / 2) - (125.0 / 6);
            Assert.AreEqual(expected, result, TOL);
        }

        [TestMethod]
        public void Problem3_Test()
        {
            long result = blue.Problem3(7);
            // Fibonacci: 0,1,1,2,3,5,8 -> sum = 20
            Assert.AreEqual(20, result);
        }

        [TestMethod]
        public void Problem4_Test()
        {
            int result = blue.Problem4(3, 2, 30);
            // Terms: 3+5+7+9 = 24, next term 11 would exceed 30
            Assert.AreEqual(4, result);
        }

        [TestMethod]
        public void Problem5_Test()
        {
            double result = blue.Problem5(2);
            // Placeholder formula: x^2 + 2x + 1 = (2+1)^2 = 9
            Assert.AreEqual(9, result, TOL);
        }

        [TestMethod]
        public void Problem6_Test()
        {
            int result = blue.Problem6(2, 1, 10);
            // Amoeba doubles every 2 hours: 1,2,4,8,16 -> 8 < 10, 16 >= 10
            // Takes 8 hours
            Assert.AreEqual(8, result);
        }

        [TestMethod]
        public void Problem7a_Test()
        {
            double result = blue.Problem7a(10, 10);
            // Approx check: runner increases by 10% each day
            Assert.IsTrue(result > 70 && result < 200);
        }

        [TestMethod]
        public void Problem7b_Test()
        {
            int result = blue.Problem7b(10, 10);
            // Days to reach 100km total
            Assert.IsTrue(result > 7);
        }

        [TestMethod]
        public void Problem7c_Test()
        {
            int result = blue.Problem7c(10, 20);
            // Runner exceeds 42km in some days
            Assert.IsTrue(result > 0);
        }

        [TestMethod]
        public void Problem8_Test()
        {
            double result = blue.Problem8(0, 1, 0.5);
            // Just check it runs and gives a finite positive number
            Assert.IsTrue(!double.IsNaN(result));
            Assert.IsTrue(result > 0);
        }
    }
}
