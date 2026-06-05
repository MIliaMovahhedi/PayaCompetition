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

            var n = long.Parse(inputs[0]);
            var k = long.Parse(inputs[1]);
            var result = (long)0;
                

            for (long i = 0; i <= n; i++)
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
        }
        public static long C(long n, long k)
        {
            if (n == k)
                return 1;
            else if (k == 1)
                return n;

            else
                return C(n - 1, k) + C(n - 1, k - 1);
        }
    }
}
