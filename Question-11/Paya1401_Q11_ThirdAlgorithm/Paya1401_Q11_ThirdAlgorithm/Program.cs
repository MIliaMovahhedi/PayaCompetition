    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    namespace Paya1401_Q11_ThirdAlgorithm
    {
        class Program
        {
            static void Main(string[] args)
            {
                //*************************************
                Stopwatch stopWatch = new Stopwatch();
                stopWatch.Start();
                //*************************************


                Console.Write("Please enter your number : ");
                var mainNumber = int.Parse(Console.ReadLine());

                var temprorNumber = mainNumber;
                var quotient = 0;
                var remainders = new List<int>();
                var result = 1;

                while (temprorNumber > 0)
                {
                    quotient += temprorNumber / 5;
                    remainders.Add(temprorNumber % 5);

                    temprorNumber /= 5;
                }

                if (quotient % 4 != 0)
                    result *= Business.U((int)Math.Pow(2, (quotient % 4)));
                else
                    result *= Business.U((int)Math.Pow(2, 4));

                foreach (var r in remainders)
                {
                    result *= Business.U(Business.factorial(r));
                }

                result %= 10;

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
        }

        class Business
        {
            public static int factorial(int number)
            {
                if (number == 0 || number == 1)
                    return 1;
                else
                    return number * factorial(number - 1);
            }

            public static int U(int number)
            {
                var characters = new List<char>();

                characters.AddRange(number.ToString().ToList());

                return int.Parse(characters[characters.Count - 1].ToString());
            }
        }
    }
