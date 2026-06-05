using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Numerics;
using System.Diagnostics;

namespace Paya1401_Q11
{
    class Program
    {
        static void Main(string[] args)
        {
            //*************************************
            Stopwatch stopWatch = new Stopwatch();
            stopWatch.Start();
            //*************************************


            Console.Write("Please enter the number : ");
            var factorial = int.Parse(Console.ReadLine());

            BigInteger factorialResult = 1;

            for (int i = factorial; i > 0; i--)
            {
                factorialResult = factorialResult * i;
            }

            var resultChrecters = factorialResult.ToString().ToArray();
            var exaptebleChars = new List<int>();

            foreach (var c in resultChrecters)
            {
                if (c != '0')
                    exaptebleChars.Add((int)c);
            }

            Console.WriteLine((char)exaptebleChars.Last());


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

        public static BigInteger Factorial(BigInteger number)
        {
            if (number == 1 || number == 0)
                return 1;
            else
            {
                return number * Factorial(number - 1);
            }
        }
    }
}