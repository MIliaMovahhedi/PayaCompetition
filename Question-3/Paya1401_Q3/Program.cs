using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Paya1401_Q3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Please enter the year(s) and total salary increase : ");
            var salaryIncriseAndYears = Console.ReadLine().Split(' ');
            var salaryIncrisYears = int.Parse(salaryIncriseAndYears[0]);
            var totalSalaryIncrease = int.Parse(salaryIncriseAndYears[1]);
            var salary = 100;
            int i = 0;

            while (salary < 100 + totalSalaryIncrease && i <= 30)
            {
                salary = 100;
                i++;

                for (int j = 0; j < salaryIncrisYears; j++)
                {
                    salary += salary * i / 100;
                }
            }

            if (i == 31)
                Console.WriteLine("impossible");
            else
            {
                Console.Write("Average yearly increase would be : ");
                Console.WriteLine(i);
            }
                
            Console.ReadKey(); Console.ReadKey();
        }
    }
}
