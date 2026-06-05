using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Paya1401_Q8
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Please enter the place of the digit you want to get : ");
            var digitPlace = int.Parse(Console.ReadLine());
            var number = 1;
            var numberDigits = new List<char>();
            var countOfNumberDigits = number.ToString().Count();
            var digitCount = 0;
            var digit = ' ';

            while(true)
            {
                if(countOfNumberDigits + digitCount >= digitPlace)
                {
                    foreach (var d in number.ToString().ToArray()) 
                    { 
                        numberDigits.Add(d);
                    };

                    for (int i = 0; digitCount + (i+1) <= digitPlace; i++)
                    {
                        digit = numberDigits[i];
                    }
                    Console.WriteLine("Digit would be : " + digit);
                    break;
                }

                else
                {
                    number++;
                    digitCount += countOfNumberDigits;
                    countOfNumberDigits = number.ToString().Count();
                }
            }

            Console.ReadKey();
        }
    }
}
