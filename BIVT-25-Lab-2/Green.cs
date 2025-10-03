using System;
using System.Collections.Generic;
using System.Text;

namespace BIVT_25_Lab_2
{
    public class Green
    {
        // Problem 1: Calculate S = 2/3 + 4/5 + 6/7 + ... + 2n/(2n+1)
        public double Problem1(int n)
        {
            double answer = 0;
            //code here
            for (int i = 1; i <= n; i++)
            {
                answer += (2.0 * i) / (2 * i + 1);
            }
            //end
            return answer;
        }

        // Problem 2: Calculate S = 1 + x^(-1) + x^(-2) + ... + x^(-n)
        public double Problem2(int n, double x)
        {
            double answer = 0;
            //code here
            double term = 1;
            for (int i = 0; i <= n; i++)
            {
                answer += term;
                if (i < n) term /= x;
            }
            //end
            return answer;
        }

        // Problem 3: Calculate sum of factorials: S = 0! + 1! + 2! + ... + n!
        public long Problem3(int n)
        {
            long answer = 0;
            //code here
            long factorial = 1;
            answer += factorial; // 0! = 1
            for (int i = 1; i <= n; i++)
            {
                factorial *= i;
                answer += factorial;
            }
            //end
            return answer;
        }

        // Problem 4: Calculate S = sin(x) + sin(x^2)/2 + sin(x^3)/3 + ... until term < 10^-4
        public double Problem4(double x)
        {
            double answer = 0;
            //code here
            double power = x;
            int i = 1;
            double term = Math.Sin(power) / i;

            while (Math.Abs(term) >= 1e-4)
            {
                answer += term;
                i++;
                power *= x;
                term = Math.Sin(power) / i;
            }
            //end
            return answer;
        }

        // Problem 5: Find n where |x^n/(x^n-1) - x/(x-1)| < 10^-4
        public int Problem5(double x)
        {
            int answer = 1;
            //code here
            double target = x / (x - 1);
            double power = x;

            while (true)
            {
                double fraction = power / (power - 1);
                if (Math.Abs(fraction - target) < 1e-4)
                    break;
                answer++;
                power *= x;
            }
            //end
            return answer;
        }

        // Problem 6: Pattern implementation
        public int Problem6(int limit)
        {
            int answer = 0;
            //code here
            // Implementation depends on the specific pattern
            for (int i = 1; i <= limit; i++)
            {
                answer += i * i;
            }
            //end
            return answer;
        }

        // Problem 7: Calculate cuts needed to reduce thread to atomic diameter
        public int Problem7(double L)
        {
            int answer = 0;
            //code here
            double Da = 1e-10; // Atomic diameter in meters (approximate)
            double length = L;

            while (length > Da)
            {
                length /= 2;
                answer++;
            }
            //end
            return answer;
        }

        // Problem 8: Series calculation over range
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
                    term = Math.Pow(-1, n) * Math.Pow(x, 2 * n + 1) / Factorial(2 * n + 1);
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
