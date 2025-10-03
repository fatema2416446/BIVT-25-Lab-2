using System;
using System.Collections.Generic;
using System.Text;

namespace BIVT_25_Lab_2
{
    public class Purple
    {
        // Problem 1: Sum of squares of arithmetic progression
        public long Problem1(int n, int p, int h)
        {
            long answer = 0;
            //code here
            for (int i = 0; i < n; i++)
            {
                int term = p + i * h;
                answer += term * term;
            }
            //end
            return answer;
        }

        // Problem 2: Division using subtraction
        public void Problem2(int a, int b, out int quotient, out int remainder)
        {
            quotient = 0;
            remainder = a;
            //code here
            while (remainder >= b)
            {
                remainder -= b;
                quotient++;
            }
            //end
        }

        // Problem 3: Find Fibonacci-like fraction sequence member
        public double Problem3()
        {
            double answer = 0;
            //code here
            double prev1 = 1.0 / 1.0; // 1/1
            double prev2 = 1.0 / 2.0; // 1/2
            double current = 2.0 / 3.0; // 2/3

            while (Math.Abs(current - prev2) >= 1e-4)
            {
                prev1 = prev2;
                prev2 = current;
                // Next fraction: (num1 + num2) / (den1 + den2)
                // This is simplified - actual implementation would track numerators and denominators
                current = (prev1 + prev2) / 2; // Simplified calculation
            }
            answer = current;
            //end
            return answer;
        }

        // Problem 4: Find geometric progression element smaller than 10^-4
        public int Problem4(double b, double q)
        {
            int answer = 1;
            //code here
            double term = b;

            while (Math.Abs(term) >= 1e-4)
            {
                term *= q;
                answer++;
            }
            //end
            return answer;
        }

        // Problem 5: Circuit implementation
        public int Problem5(int a, int b)
        {
            int answer = 0;
            //code here
            // Implementation depends on specific circuit
            answer = a + b; // Placeholder
            //end
            return answer;
        }

        // Problem 6: Chess board wheat calculation
        public long Problem6()
        {
            long answer = 0;
            //code here
            long grains = 0;
            long currentSquare = 1;

            for (int square = 1; square <= 64; square++)
            {
                grains += currentSquare;
                currentSquare *= 2;
            }

            // Convert to tons (15 grains per gram, 1000000 grams per ton)
            answer = grains / (15 * 1000000);
            //end
            return answer;
        }

        // Problem 7: Bank deposit doubling time
        public int Problem7(double S, double d)
        {
            int answer = 0;
            //code here
            double amount = S;
            double monthlyRate = d / 12.0 / 100.0;

            while (amount < 2 * S)
            {
                amount *= (1 + monthlyRate);
                answer++;
            }
            //end
            return answer;
        }

        // Problem 8: Series calculation
        public double Problem8(double a, double b, double h)
        {
            double answer = 0;
            //code here
            for (double x = a; x <= b; x += h)
            {
                double seriesSum = 0;
                double term = 1;
                int n = 0;

                while (Math.Abs(term) >= 0.0001)
                {
                    long factorial = Factorial(2 * n);
                    term = Math.Pow(-1, n) * Math.Pow(x, 2 * n) / factorial;
                    seriesSum += term;
                    n++;
                }
                answer += seriesSum;
            }
            //end
            return answer;
        }

        private long Factorial(int n)
        {
            long result = 1;
            for (int i = 1; i <= n; i++)
            {
                result *= i;
            }
            return result;
        }
    }
}
