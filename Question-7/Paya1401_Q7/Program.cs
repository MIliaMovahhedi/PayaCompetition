using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Paya1401_Q7
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Please enter the count of your numbers : ");
            var numbersCount = int.Parse(Console.ReadLine());
            Console.Write("Please enter your numbers : ");
            var numbersString = Console.ReadLine().Split(' ');

            if(numbersString.Count() != numbersCount)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Your numbers count should be as the number you enterd");
                Console.ReadKey();
                return;
            }

            var numbers = new List<int>();
            foreach (var numSTR in numbersString)
            {
                numbers.Add(int.Parse(numSTR));
            }

            numbers.Sort();
            Console.Write("Sorted numbers : ");
            Console.WriteLine(String.Join(",", numbers));


            Console.ReadKey();
        }
    }
}
