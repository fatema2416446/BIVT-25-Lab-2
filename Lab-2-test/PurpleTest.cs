using Microsoft.VisualStudio.TestTools.UnitTesting;
using BIVT_25_Lab_2;
using System;

namespace LabTwoTests
{
    [TestClass]
    public class PurpleTests
    {
        private const double TOL = 0.0001;
        private Purple purple = new Purple();

        [TestMethod]
        public void Problem1_Test()
        {
            long result = purple.Problem1(3, 1, 1);
            // Terms: (1)^2 + (2)^2 + (3)^2 = 1 + 4 + 9 = 14
            Assert.AreEqual(14, result);
        }

        [TestMethod]
        public void Problem2_Test()
        {
            purple.Problem2(17, 5, out int q, out int r);
            // 17 / 5 = 3 remainder 2
            Assert.AreEqual(3, q);
            Assert.AreEqual(2, r);
        }

        [TestMethod]
        public void Problem3_Test()
        {
            double result = purple.Problem3();
            // Just check it converges near some finite value
            Assert.IsTrue(!double.IsNaN(result));
            Assert.IsTrue(result > 0 && result < 1);
        }

        [TestMethod]
        public void Problem4_Test()
        {
            int result = purple.Problem4(1, 0.5);
            // Terms: 1, 0.5, 0.25, 0.125, 0.0625 ...
            // < 1e-4 after about 14 terms
            Assert.AreEqual(15, result);
        }

        [TestMethod]
        public void Problem5_Test()
        {
            int result = purple.Problem5(3, 4);
            // Placeholder: a + b
            Assert.AreEqual(7, result);
        }

        [TestMethod]
        public void Problem6_Test()
        {
            long result = purple.Problem6();
            // Known wheat-and-chessboard problem result in tons
            Assert.AreEqual(122070, result); // 2^64-1 grains ≈ 122070 tons
        }

        [TestMethod]
        public void Problem7_Test()
        {
            int months = purple.Problem7(1000, 12); // 12% per year = 1% per month
            // Doubling takes ~ 70 months (rule of 72 approximation)
            Assert.IsTrue(months >= 65 && months <= 75);
        }

        [TestMethod]
        public void Problem8_Test()
        {
            double result = purple.Problem8(0, 1, 0.5);
            // Series is expansion of cos(x), so sum ~ cos(x)
            // cos(0) + cos(0.5) + cos(1.0) = 1 + 0.8776 + 0.5403 ≈ 2.4179
            Assert.AreEqual(2.4179, result, 0.01);
        }
    }
}
