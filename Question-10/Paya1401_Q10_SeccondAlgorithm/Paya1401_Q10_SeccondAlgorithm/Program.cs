using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Paya1401_Q10
{
    class Program
    {
        static void Main(string[] args)
        {
            //*************************************
            Stopwatch stopWatch = new Stopwatch();
            stopWatch.Start();
            //*************************************


            Console.Write("Please enter n and k : ");
            var inputs = Console.ReadLine().Split(' ');

            var n = ulong.Parse(inputs[0]);
            var k = ulong.Parse(inputs[1]);
            var result = (ulong)0;


            for (ulong i = 0; i <= n; i++)
            {
                result += C(i + k - 1, k - 1);
            }

            Console.Write("Result would be : " + result);




            //*****************************************************
            TimeSpan ts = stopWatch.Elapsed;
            string elapsedTime = String.Format("{0:00}:{1:00}:{2:00}.{3:00}",
                ts.Hours, ts.Minutes, ts.Seconds,
                ts.Milliseconds / 10);
            Console.WriteLine();
            Console.WriteLine("RunTime " + elapsedTime);
            //*****************************************************


            Console.ReadKey();
            Console.ReadKey();
        }
        public static ulong C(ulong n, ulong k)
        {
            var numerator = (ulong)1;

            if (n - k >= k)
            {
                for (ulong i = n; i > n - k; i--)
                {
                    numerator *= i;
                }
            }
            else
            {
                for (ulong i = n; i > k; i--)
                {
                    numerator *= i;
                }

                return numerator / factorial(n - k);
            }

            return numerator / factorial(k);
        }
        public static ulong factorial(ulong number)
        {
            if (number == 0 || number == 1)
                return 1;
            return number * factorial(number - 1);
        }
    }
}