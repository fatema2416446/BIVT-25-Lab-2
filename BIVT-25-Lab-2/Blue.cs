using System;
using System.Collections.Generic;
using System.Text;

namespace BIVT_25_Lab_2
{
    public class Blue
    {
        // Problem 1: Calculate S = sin(x) + sin(2x) + sin(3x) + ... + sin(nx)
        public double Problem1(int n, double x)
        {
            double answer = 0;
            //code here
            for (int i = 1; i <= n; i++)
            {
                answer += Math.Sin(i * x);
            }
            //end
            return answer;
        }

        // Problem 2: Calculate S = -5 + 5^2/2! - 5^3/3! + ... + (-1)^n * 5^n/n!
        public double Problem2(int n)
        {
            double answer = 0;
            //code here
            double power = -5;
            long factorial = 1;

            for (int i = 1; i <= n; i++)
            {
                factorial *= i;
                answer += power / factorial;
                power *= -5;
            }
            //end
            return answer;
        }

        // Problem 3: Sum of first n Fibonacci numbers
        public long Problem3(int n)
        {
            long answer = 0;
            //code here
            if (n <= 0) return answer;

            long fib1 = 0, fib2 = 1;
            answer += fib1;
            if (n > 1) answer += fib2;

            for (int i = 2; i < n; i++)
            {
                long nextFib = fib1 + fib2;
                answer += nextFib;
                fib1 = fib2;
                fib2 = nextFib;
            }
            //end
            return answer;
        }

        // Problem 4: Maximum terms of arithmetic progression not exceeding L
        public int Problem4(int a, int h, int L)
        {
            int answer = 0;
            //code here
            int sum = 0;
            int currentTerm = a;

            while (sum + currentTerm <= L)
            {
                sum += currentTerm;
                currentTerm += h;
                answer++;
            }
            //end
            return answer;
        }

        // Problem 5: Pattern implementation
        public double Problem5(double x)
        {
            double answer = 0;
            //code here
            // Implementation depends on the specific circuit pattern
            answer = x * x + 2 * x + 1; // Placeholder
            //end
            return answer;
        }

        // Problem 6: Amoeba division time calculation
        public int Problem6(int h, int S, int L)
        {
            int answer = 0;
            //code here
            int cells = S;

            while (cells < L)
            {
                cells *= 2;
                answer += h;
            }
            //end
            return answer;
        }

        // Problem 7a: Total distance in 7 days
        public double Problem7a(double S, double I)
        {
            double answer = 0;
            //code here
            double dailyDistance = S;
            for (int day = 1; day <= 7; day++)
            {
                answer += dailyDistance;
                dailyDistance *= (1 + I / 100.0);
            }
            //end
            return answer;
        }

        // Problem 7b: Days to reach 100km total
        public int Problem7b(double S, double I)
        {
            int answer = 0;
            //code here
            double totalDistance = 0;
            double dailyDistance = S;

            while (totalDistance < 100)
            {
                totalDistance += dailyDistance;
                dailyDistance *= (1 + I / 100.0);
                answer++;
            }
            //end
            return answer;
        }

        // Problem 7c: Days to run more than 42km per day
        public int Problem7c(double S, double I)
        {
            int answer = 0;
            //code here
            double dailyDistance = S;

            while (dailyDistance <= 42)
            {
                dailyDistance *= (1 + I / 100.0);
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
                    long factorial = Factorial(2 * n + 1);
                    term = Math.Pow(x, n) / factorial;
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
