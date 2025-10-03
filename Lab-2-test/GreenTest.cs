using Microsoft.VisualStudio.TestTools.UnitTesting;
using BIVT_25_Lab_2;
using System;

namespace LabTwoTests
{
    [TestClass]
    public class GreenTests
    {
        private const double TOL = 0.0001;
        private Green green = new Green();

        [TestMethod]
        public void Problem1_Test()
        {
            double result = green.Problem1(2);
            // 2/3 + 4/5 = 0.666... + 0.8 = 1.4666...
            Assert.AreEqual(1.4666, result, TOL);
        }

        [TestMethod]
        public void Problem2_Test()
        {
            double result = green.Problem2(2, 2);
            // 1 + 1/2 + 1/4 = 1.75
            Assert.AreEqual(1.75, result, TOL);
        }

        [TestMethod]
        public void Problem3_Test()
        {
            long result = green.Problem3(4);
            // 0! + 1! + 2! + 3! + 4! = 1 + 1 + 2 + 6 + 24 = 34
            Assert.AreEqual(34, result);
        }

        [TestMethod]
        public void Problem4_Test()
        {
            double result = green.Problem4(0.5);
            // Just check convergence works and returns finite
            Assert.IsTrue(!double.IsNaN(result));
            Assert.IsTrue(Math.Abs(result) < 2); // bounded by sine terms
        }

        [TestMethod]
        public void Problem5_Test()
        {
            int result = green.Problem5(2);
            // Should converge in finite n
            Assert.IsTrue(result > 0 && result < 20);
        }

        [TestMethod]
        public void Problem6_Test()
        {
            int result = green.Problem6(3);
            // 1^2 + 2^2 + 3^2 = 1 + 4 + 9 = 14
            Assert.AreEqual(14, result);
        }

        [TestMethod]
        public void Problem7_Test()
        {
            int result = green.Problem7(1);
            // halving 1m until ~1e-10m
            // log2(1 / 1e-10) ≈ 33.2 → needs 34 cuts
            Assert.AreEqual(34, result);
        }

        [TestMethod]
        public void Problem8_Test()
        {
            double result = green.Problem8(0, 1, 0.5);
            // Series is Taylor expansion of sin(x), sum approximates sin(x)
            // Approx: sin(0)+sin(0.5)+sin(1.0) ≈ 0 + 0.4794 + 0.8415 = 1.3209
            Assert.AreEqual(1.3209, result, 0.01);
        }
    }
}
