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
            var number = int.Parse(Console.ReadLine());

            var acceptableDigits = number.ToString().ToList();
            var neededDigits = new List<char>();
            var temprorString = "";
            ulong multiplication = 0;
            var maxFivePower = 0;
            var counter = 0;

            while (Math.Pow(5, counter) <= number)
            {
                maxFivePower++;
                counter++;
            }

            for (int i = acceptableDigits.Count - 1; i >= 0; i--)
            {
                if (acceptableDigits[i] == '0')
                    acceptableDigits[i] = ' ';
                else
                    break;
            }

            temprorString = new string(acceptableDigits.ToArray()).Trim();
            acceptableDigits = temprorString.ToList();

            for (int i = acceptableDigits.Count - 1; i > acceptableDigits.Count - (maxFivePower + 2); i--)
            {
                if (i < 0)
                    break;
                else
                    neededDigits.Add(acceptableDigits[i]);
            }

            neededDigits.Reverse();
            multiplication = ulong.Parse(new string(neededDigits.ToArray()));

            while (number > 1)
            {
                number--;
                neededDigits.Clear();

                multiplication *= (ulong)number;
                acceptableDigits = multiplication.ToString().ToList();

                for (int i = acceptableDigits.Count - 1; i >= 0; i--)
                {
                    if (acceptableDigits[i] == '0')
                        acceptableDigits[i] = ' ';
                    else
                        break;
                }

                temprorString = new string(acceptableDigits.ToArray()).Trim();
                acceptableDigits = temprorString.ToList();

                for (int i = acceptableDigits.Count - 1; i > acceptableDigits.Count - (maxFivePower + 2); i--)
                {
                    if (i < 0)
                        break;
                    else
                        neededDigits.Add(acceptableDigits[i]);
                }

                neededDigits.Reverse();
                multiplication = ulong.Parse(new string(neededDigits.ToArray()));
            };

            Console.Write("Result would be : " + neededDigits.Last());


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
    }
}
