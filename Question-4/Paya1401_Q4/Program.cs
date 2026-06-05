using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Paya1401_Q4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Please enter your number for part A : ");
            var lowPowNumberCount = int.Parse(Console.ReadLine());
            Console.Write("Please enter your number for part B : ");
            var highPowNumberCount = int.Parse(Console.ReadLine());

            var number = 5;
            var lowPowNum = 0;
            var highPowNum = 0;
            var isHighPowNum = true;
            var counter = 0;
            var primeNumbers = new List<int>() { 2,3};
            var temprorNumber = 0;
            int[] powerOfPrimeDivisor;
            var divisibilityCheck = 0;

            switch (lowPowNumberCount)
            {
                case 1:
                    lowPowNum = 2;
                    break;
                case 2:
                    lowPowNum = 3;
                    break;
                default:
                    counter += 2;
                    while (counter < lowPowNumberCount)
                    {
                        for (int i = number; i <= number; i++)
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

                        powerOfPrimeDivisor = new int[primeNumbers.Count];

                        temprorNumber = number;
                        for (int i = 0; i < primeNumbers.Count; i++)
                        {
                            if (temprorNumber % primeNumbers[i] == 0)
                            {
                                powerOfPrimeDivisor[i]++;
                                temprorNumber = temprorNumber / primeNumbers[i];
                                i--;

                                continue;
                            }

                            temprorNumber = number;
                        }

                        if (powerOfPrimeDivisor.Max() <= 1)
                        {
                            lowPowNum = number;
                            counter++;
                        }

                        powerOfPrimeDivisor = new int[primeNumbers.Count];
                        number++;
                    };
                    break;
            }

            number = 5;
            highPowNum = 0;
            counter = 0;
            temprorNumber = 0;
            primeNumbers = new List<int>() { 2, 3 };

            switch (highPowNumberCount)
            {
                case 1:
                    highPowNum = 4;
                    break;
                default:
                    counter++;
                    while (counter < highPowNumberCount)
                    {
                        for (int i = number; i <= number; i++)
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

                        powerOfPrimeDivisor = new int[primeNumbers.Count];

                        temprorNumber = number;
                        for (int i = 0; i < primeNumbers.Count; i++)
                        {
                            if (temprorNumber % primeNumbers[i] == 0)
                            {
                                powerOfPrimeDivisor[i]++;
                                temprorNumber = temprorNumber / primeNumbers[i];
                                i--;

                                continue;
                            }

                            temprorNumber = number;
                        }

                        foreach (var p in powerOfPrimeDivisor)
                        {
                            if (p == 1)
                            {
                                isHighPowNum = false;
                                break;
                            }
                        }

                        if (isHighPowNum && powerOfPrimeDivisor.Max() > 1)
                        {
                            highPowNum = number;
                            counter++;
                        }

                        powerOfPrimeDivisor = new int[primeNumbers.Count];
                        isHighPowNum = true;
                        number++;
                    };
                    break;
            }

            Console.WriteLine("**************");
            Console.WriteLine("Answer of part A is : " + lowPowNum);
            Console.WriteLine("**************");
            Console.WriteLine("Answer of part B is : " + highPowNum);
            Console.ReadKey();
            Console.ReadKey();
        }
    }
}
