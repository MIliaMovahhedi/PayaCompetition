using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Paya1401_Q2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Please enter your number : ");
            var inputNumberSTR = Console.ReadLine();

            var charArray = inputNumberSTR.ToArray();
            var mainNumberArray = new List<int>();
            char[] temperorCharArray;
            var temperorList = new List<int>();
            var higherNumbers = new List<string>();
            var lowerNumbers = new List<string>();

            foreach (var c in charArray)
            {
                mainNumberArray.Add(c);
            }
            for (int i = int.Parse(inputNumberSTR) + 1;
                i < Math.Pow(10, mainNumberArray.Count);
                i++)
            {
                higherNumbers.Add(i.ToString());
            }
            for (int i = (int)Math.Pow(10, mainNumberArray.Count - 1);
                i < int.Parse(inputNumberSTR);
                i++)
            {
                lowerNumbers.Add(i.ToString());
            }

            for (int i = 0; i < charArray.Length; i++)
            {
                higherNumbers = higherNumbers.Where(c => c.Contains(charArray[i].ToString())).ToList();
            }
            for (int i = 0; i < charArray.Length; i++)
            {
                lowerNumbers = lowerNumbers.Where(c => c.Contains(charArray[i].ToString())).ToList();
            }


            foreach (var h in new List<string>(higherNumbers))
            {
                temperorList.Clear();


                temperorCharArray = h.ToArray();
                foreach (var c in temperorCharArray)
                {
                    temperorList.Add(c);
                }

                for (int i = 0; i < mainNumberArray.Count; i++)
                {
                    temperorList.Remove(mainNumberArray[i]);
                }

                if (temperorList.Count != 0)
                    higherNumbers.Remove(h);
            }

            foreach (var l in new List<string>(lowerNumbers))
            {
                temperorList.Clear();


                temperorCharArray = l.ToArray();
                foreach (var c in temperorCharArray)
                {
                    temperorList.Add(c);
                }

                for (int i = 0; i < mainNumberArray.Count; i++)
                {
                    temperorList.Remove(mainNumberArray[i]);
                }

                if (temperorList.Count != 0)
                    lowerNumbers.Remove(l);
            }

            if (higherNumbers.Count != 0)
                Console.WriteLine(higherNumbers[0]);
            else
                Console.WriteLine("impossible");

            if (lowerNumbers.Count != 0)
                Console.WriteLine(lowerNumbers[lowerNumbers.Count - 1]);
            else
                Console.WriteLine("impossible");

            Console.ReadKey(); Console.ReadKey();
        }
    }
}
