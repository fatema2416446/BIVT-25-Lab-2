using Microsoft.VisualStudio.TestTools.UnitTesting;
using BIVT_25_Lab_2;
using System;

namespace LabTwoTests
{
    [TestClass]
    public class WhiteTests
    {
        private const double TOL = 0.0001;
        private White white = new White();

        [TestMethod]
        public void Problem1_Test()
        {
            int result = white.Problem1(3);
            // Sequence: 2 + 5 + 8 = 15
            Assert.AreEqual(15, result);
        }

        [TestMethod]
        public void Problem2_Test()
        {
            double result = white.Problem2(3);
            // 1 + 1/2 + 1/3 = 1.8333
            Assert.AreEqual(1.8333, result, TOL);
        }

        [TestMethod]
        public void Problem3_Test()
        {
            long result = white.Problem3(5);
            // 5! = 120
            Assert.AreEqual(120, result);
        }

        [TestMethod]
        public void Problem4_Test()
        {
            long result = white.Problem4(2, 10);
            // 2^10 = 1024
            Assert.AreEqual(1024, result);
        }

        [TestMethod]
        public void Problem5_Test()
        {
            int result = white.Problem5(100);
            // Product sequence: 1 * 4 * 7 * 10 = 280 > 100
            // Smallest n is 4
            Assert.AreEqual(4, result);
        }

        [TestMethod]
        public void Problem6_Test()
        {
            double result = white.Problem6(0.5);
            // Series: 1 + 0.25 + 0.0625 + 0.015625 ≈ 1.328125
            Assert.AreEqual(1.3281, result, 0.0001);
        }

        [TestMethod]
        public void Problem7_Test()
        {
            int result = white.Problem7(5);
            // Sum of first 5 numbers = 15
            Assert.AreEqual(15, result);
        }

        [TestMethod]
        public void Problem8_Test()
        {
            double time = white.Problem8(5, 1);
            // Just ensure function returns a positive realistic time
            Assert.IsTrue(time > 0);
        }
    }
}
