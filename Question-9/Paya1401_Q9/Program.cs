using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Paya1401_Q9
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Please enter the polynomial's max power : ");
            var polynomialDegree = int.Parse(Console.ReadLine());
            Console.Write("please enter the coefficient(s) of polynomial : ");
            var coefficientStr = Console.ReadLine().Split(' ');

            var coefficient = new List<int>();
            var variableRoots = new List<int>();
            var finalPhrase = new List<string>();
            var phraseResult = 0;
            var counter = 0;
            var number = 0;
            var j = 0;

            foreach (var c in coefficientStr)
            {
                coefficient.Add(int.Parse(c));
            }

            if (polynomialDegree != coefficient.Count-1)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Insuffcient coefficient !");
                Console.ReadKey();
                return;
            }

            while (counter < polynomialDegree && number < 11)
            {
                for (int i = polynomialDegree; i >= 0; i--, j++)
                {
                    phraseResult += (int)Math.Pow(number, i) * coefficient[j];
                }

                if (phraseResult == 0)
                {
                    variableRoots.Add(number);
                    counter++;
                }

                j = 0;
                number++;
                phraseResult = 0;
            }

            if(counter< polynomialDegree)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("All the roots of this polynomial are not simple or integers in the range of [0,10]");
                Console.ReadKey();
                return;
            }

            if (coefficient[0] != 1)
            {
                finalPhrase.Add($"{coefficient[0]}");
            }
            foreach (var r in variableRoots)
            {
                if (r == 0)
                    finalPhrase.Add("x");
                else
                    finalPhrase.Add($"(x - {r})");
            }

            Console.WriteLine("*******************");
            Console.WriteLine(string.Join("*", finalPhrase));
            Console.ReadKey();
            Console.ReadKey();
            Console.ReadKey();
            Console.ReadKey();
            Console.ReadKey();
        }
    }
}
