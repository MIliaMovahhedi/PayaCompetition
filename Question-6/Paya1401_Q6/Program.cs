using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Paya1401_Q6
{
    public enum Week
    {
        saturday = 1,
        sunday = 2,
        monday = 3,
        tuesday = 4,
        wednesday = 5,
        thursday = 6,
        friday = 7,
    }
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Please Enter your date (day month day-name) : ");
            var firstDate = Console.ReadLine().Split(' ');
            Console.Write("Please Enter your new date (day month) : ");
            var seccondDate = Console.ReadLine().Split(' ');

            var firstDayNum = int.Parse(firstDate[0]);
            var firstMonth = int.Parse(firstDate[1]);
            var dayName = Enum.Parse(typeof(Week), firstDate[2].ToLower());
            var seccondDayNum = int.Parse(seccondDate[0]);
            var seccondMonth = int.Parse(seccondDate[1]);
            var months = new int[]
                {31,31,31,31,31,31,30,30,30,30,30,29};
            var daysDifference = 0;
            var deffInWeek = 0;

            while (true)
            {
                if (firstMonth == seccondMonth)
                {
                    daysDifference += seccondDayNum - firstDayNum;
                }
                else
                {
                    if (firstMonth <= seccondMonth)
                    {
                        daysDifference += months[firstMonth - 1] - firstDayNum;
                        daysDifference += seccondDayNum;
                        if (seccondMonth - firstMonth > 1)
                        {
                            for (int i = firstMonth + 1; i < seccondMonth; i++)
                            {
                                daysDifference += months[i - 1];
                            }
                        }
                    }
                    else
                    {
                        daysDifference -= firstDayNum;
                        daysDifference -= (months[seccondMonth - 1] - seccondDayNum);
                        if (seccondMonth - firstMonth < -1)
                        {
                            for (int i = firstMonth - 1; i > seccondMonth; i--)
                            {
                                daysDifference -= months[i - 1];
                            }
                        }
                    }
                }

                deffInWeek = daysDifference % 7;

                if ((int)dayName + deffInWeek > 7)
                    Console.WriteLine("Day name would be : " + (Week)((int)dayName + deffInWeek - 7) + "\n" +
                        "*********************************");
                else if ((int)dayName + deffInWeek <= 0)
                    Console.WriteLine("Day name would be : " + (Week)((int)dayName + deffInWeek + 7) + "\n" +
                        "*********************************");
                else
                    Console.WriteLine("Day name would be : " + (Week)((int)dayName + deffInWeek)+"\n"+
                        "*********************************");




                Console.Write("Please Enter your date (day month day-name) : ");
                firstDate = Console.ReadLine().Split(' ');
                Console.Write("Please Enter your new date (day month) : ");
                seccondDate = Console.ReadLine().Split(' ');

                firstDayNum = int.Parse(firstDate[0]);
                firstMonth = int.Parse(firstDate[1]);
                dayName = Enum.Parse(typeof(Week), firstDate[2].ToLower());
                seccondDayNum = int.Parse(seccondDate[0]);
                seccondMonth = int.Parse(seccondDate[1]);
                daysDifference = 0;
                deffInWeek = 0;
            }
            Console.ReadKey();
        }
    }
}
