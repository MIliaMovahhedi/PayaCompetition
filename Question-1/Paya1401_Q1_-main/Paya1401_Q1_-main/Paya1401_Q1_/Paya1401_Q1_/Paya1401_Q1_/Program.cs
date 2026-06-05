using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Paya1401_Q1_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Please Enter your number (Enter 0 if you wanna exit) : ");
            var numberCount = int.Parse(Console.ReadLine());

            var number = 1;
            var numberReverse = 1;
            var divisibilityCheck = 0;
            var primeNumbers = new bool[1001];
            var counter = 0;
            var radical = 0;


            for (int i = 2; i <= 1000; i++)
            {
                divisibilityCheck = 0;

                for (int j = 2; j <= Math.Sqrt(i); j++)
                {

                    if (i % j == 0)
                        divisibilityCheck++;
                }

                if (divisibilityCheck == 0)
                    primeNumbers[i] = true;
            }


            while (numberCount != 0)
            {
                divisibilityCheck = 0;
                while (counter < numberCount)
                {
                    number++;
                    numberReverse = int.Parse(new string(number.ToString().Reverse().ToArray()));
                    divisibilityCheck = 0;

                    if (number <= 1000 && numberReverse <= 1000)
                    {
                        if (primeNumbers[number] == true && primeNumbers[numberReverse] == true)
                            counter++;

                        continue;
                    }

                    if (number % 2 != 0 && numberReverse % 2 != 0)
                    {
                        radical = (int)Math.Sqrt(number);
                        for (int i = 3; i <= radical; i += 2)
                        {
                            if (number % i != 0)
                                continue;
                            else
                            {
                                divisibilityCheck++;
                                break;
                            }
                        }

                        radical = (int)Math.Sqrt(numberReverse);
                        for (int i = 3; i <= radical; i += 2)
                        {
                            if (numberReverse % i != 0)
                                continue;
                            else
                            {
                                divisibilityCheck++;
                                break;
                            }
                        }
                    }
                    else
                        continue;

                    if (divisibilityCheck == 0)
                        counter++;


                }
                Console.WriteLine("Output is : " + number);

                Console.Write("Please Enter your number (Enter 0 if you wanna exit) : ");
                numberCount = int.Parse(Console.ReadLine());

                number = 1;
                numberReverse = 1;
                divisibilityCheck = 0;
                counter = 0;
                radical = 0;
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Done ;)");
            Console.ReadKey();
        }
    }
}
