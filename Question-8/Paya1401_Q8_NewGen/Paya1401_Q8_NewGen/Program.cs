using System;
using System.Collections.Generic;
using System.Diagnostics;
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

            var numberIntervals = new int[1, 5];
            var numberPlaceInInterval = 0;
            var digitPlaceInNumber = 0;
            var digitCount = 0;
            var lastIntervalsDigits = 0;
            var number = 0;
            var numberDigits = new List<char>();
            var digit = ' ';
            var i = 0;

            // تعداد ارقام هر عدد
            numberIntervals[0, 0] = 1;
            // تعداد اعداد بازه
            numberIntervals[0, 1] = 9;
            // تعداد ارقام نهایی تا انتهای مجموعه
            numberIntervals[0, 2] = 9;
            // اولین عدد مجموعه
            numberIntervals[0, 3] = 1;
            // اولین رقم بازه

            while (true)
            {
                if (numberIntervals[0, 2] >= digitPlace)
                {
                    digitPlace -= (lastIntervalsDigits + 1);
                    numberPlaceInInterval = digitPlace / numberIntervals[0, 0];
                    digitPlaceInNumber = digitPlace % numberIntervals[0, 0];

                    number = numberIntervals[0, 3] + numberPlaceInInterval;
                    numberDigits = number.ToString().ToList();
                    digit = numberDigits[digitPlaceInNumber];

                    Console.Write("Result would be : " + digit);
                    break;
                }

                else
                {
                    i++;
                    lastIntervalsDigits = numberIntervals[0, 2];
                    numberIntervals[0, 0]++;
                    numberIntervals[0, 1] = 9 * (int)Math.Pow(10, i);
                    numberIntervals[0, 3] = (int)Math.Pow(10, i);
                    numberIntervals[0, 4] = 1;
                    numberIntervals[0, 2] = numberIntervals[0, 1] * numberIntervals[0, 0] + numberIntervals[0, 2];
                    digitCount += numberIntervals[0, 3] - 1;
                }
            }

            Console.ReadKey();
            Console.ReadKey();
        }
    }
}
