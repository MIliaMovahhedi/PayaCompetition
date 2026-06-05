using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Paya1401_Q5
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Please enter the number of your lines : ");
            var lineNum = int.Parse(Console.ReadLine());

            var intervals = new int[lineNum, 2];
            var interval = "";
            var maxIntervalLenght = 0;
            var minIntervalLenght = "";
            var primeNumbers = new List<int>();
            var divisibilityCheck = 0;
            var countOfPrimeNumbersInInterval = 0;

            for (int i = 0; i < lineNum; i++)
            {
                Console.Write($"Please enter the interval {i + 1} : ");
                interval = Console.ReadLine();

                intervals[i, 0] = int.Parse(interval.Split(' ')[0]);
                intervals[i, 1] = int.Parse(interval.Split(' ')[1]);

                if (minIntervalLenght == "")
                    minIntervalLenght = intervals[0, 0].ToString();

                if (intervals[i, 1] > maxIntervalLenght)
                    maxIntervalLenght = intervals[i, 1];
                if (intervals[i, 0] < int.Parse(minIntervalLenght))
                    minIntervalLenght = intervals[i, 0].ToString();
            }
            for (int i = int.Parse(minIntervalLenght) + 1; i < maxIntervalLenght; i++)
            {
                for (int j = 2; j <= Math.Sqrt(i); j++)
                {

                    if (i % j == 0)
                        divisibilityCheck++;
                }

                if (divisibilityCheck == 0)
                    primeNumbers.Add(i);


                divisibilityCheck = 0;
            }

            for (int i = 0; i < lineNum; i++)
            {
                foreach (var p in primeNumbers)
                {
                    if (p > intervals[i, 0] && p < intervals[i, 1])
                        countOfPrimeNumbersInInterval++;
                }

                Console.WriteLine($"Count of prime numbers in interval {i+1} is : " +
                    $"{countOfPrimeNumbersInInterval}");

                countOfPrimeNumbersInInterval = 0;
            }

            Console.ReadKey();
            Console.ReadKey();
            Console.ReadKey();
        }
    }
}
