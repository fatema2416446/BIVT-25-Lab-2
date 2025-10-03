using System;
using System.Collections.Generic;
using System.Text;

namespace BIVT_25_Lab_2
{
    public class White
    {
        // Problem 1: Calculate S = 2 + 5 + 8 + ... + (3n - 1)
        public int Problem1(int n)
        {
            int answer = 0;
            //code here
            for (int i = 1; i <= n; i++)
            {
                answer += 3 * i - 1;
            }
            //end
            return answer;
        }

        // Problem 2: Calculate S = 1 + 1/2 + 1/3 + ... + 1/n
        public double Problem2(int n)
        {
            double answer = 0;
            //code here
            for (int i = 1; i <= n; i++)
            {
                answer += 1.0 / i;
            }
            //end
            return answer;
        }

        // Problem 3: Calculate factorial of n
        public long Problem3(int n)
        {
            long answer = 1;
            //code here
            for (int i = 1; i <= n; i++)
            {
                answer *= i;
            }
            //end
            return answer;
        }

        // Problem 4: Raise a to power b without exponentiation
        public long Problem4(int a, int b)
        {
            long answer = 1;
            //code here
            for (int i = 0; i < b; i++)
            {
                answer *= a;
            }
            //end
            return answer;
        }

        // Problem 5: Find smallest n where product 1*4*7*...*(3n-2) exceeds L
        public int Problem5(int L)
        {
            int answer = 1;
            //code here
            long product = 1;
            int term = 1;
            while (product <= L)
            {
                product *= term;
                term += 3;
                answer++;
            }
            answer--; // Adjust because we incremented after finding the answer
            //end
            return answer;
        }

        // Problem 6: Calculate S = 1 + x^2 + x^4 + ... until term < 10^-4
        public double Problem6(double x)
        {
            double answer = 0;
            //code here
            double term = 1;
            double power = 1;
            while (Math.Abs(term) >= 1e-4)
            {
                answer += term;
                power *= x * x;
                term = power;
            }
            //end
            return answer;
        }

        // Problem 7: Pattern implementation (specific pattern not clear from document)
        public int Problem7(int n)
        {
            int answer = 0;
            //code here
            // Implementation depends on the specific pattern shown in the document
            // Placeholder implementation
            for (int i = 1; i <= n; i++)
            {
                answer += i;
            }
            //end
            return answer;
        }

        // Problem 8: Calculate time to reach horizon distance L
        public double Problem8(double L, double V)
        {
            double answer = 0;
            //code here
            double R = 6371; // Earth radius in km
            double h = 0;
            double currentL = 0;

            while (currentL <= L)
            {
                h += V / 3600; // Convert speed to km per second, then to hours
                currentL = Math.Sqrt((R + h) * (R + h) - R * R);
                answer += 1.0 / 3600; // Add one second converted to hours
            }
            answer *= 3600; // Convert back to hours
            //end
            return answer;
        }
    }
}
