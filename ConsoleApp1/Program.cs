using System;
using System.Linq;
namespace MyApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(BoyukTap(5,3));

            //2 Task
            //int number = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine(QaliqsizBolme(number));

            ////3 Task
            //int number = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine(YuzdenBoyuk(number));

            ////4 Task
            //int number = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine(AdultChild(number));

            ////5 Task
            //int number = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine(MusbetMenfi(number));

            ////6 Task
            //Console.WriteLine("Gun daxil edin");
            //int day = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine(HefteninGunleri(day));

            ////7 Task
            //double number = Convert.ToDouble(Console.ReadLine());
            //Console.WriteLine(EdedinKubu(number));

            ////8 Task
            //Console.WriteLine("Ay daxil edin");
            //int month = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine(AylarinGunleri(month));

            ////9 Task
            Bolunenler(20, 34, 21, 98, 45, 12, 34, 65, 11, 34, 54, 30);


            ////10 Task
            //string[] fruits = { "Banana", "Apple", "Orange", "Water Melon", "Mango", "Avacado", "Peach" };

            ////11 Task
            //string[] students = { "Jack", "John", "Mike", "Antony", "Tom", "Tim", "George", "Jimmy", "Eden", "Silva", "Alexander" };
            ////12 Task
            //for (int i = 0; i < students.Length; i++)
            //{
            //    Console.WriteLine(students[i]);
            //}
            ////13 Task
            //Console.WriteLine(students[5]);
            ////14 Task
            //string[] city = { "Paris", "London", "Madrid", "New-York", "Warsaw", "Moscow", "Roma" };
            ////15 Task
            //int[] numbers = { 20, 34, 21, 98, 45, 12, 34, 65, 11, 34, 54, 30 };
            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    if (numbers[i] % 3 == 0)
            //    {
            //        Console.WriteLine(numbers[i]);
            //    }
            //}
            ////16 Task

            //Console.WriteLine(numbers.Min());
            //Console.WriteLine(numbers.Max());
            //Console.WriteLine(numbers.Sum() / numbers.Length);

        }

        public static int BoyukTap(int num1, int num2)
        {
           
            Console.ForegroundColor = ConsoleColor.Cyan;
            if (num1 > num2)
            {
                return num1;
            }
            else
            {
                return num2;
            }
        }
        public static string QaliqsizBolme(int num)
        {
            if (num % 2 == 0)
            {
                return "Bolunur";
            }
            else
            {
                return "Bolunmur";
            }
        }
        public static string YuzdenBoyuk(int num)
        {
            if (num >= 100)
            {
                return "100den boyuk";
            }
            else
            {
                return "100den kicik";
            }
        }
        public static string AdultChild(int num)
        {
            if (num >= 18)
            {
                return "Adult";
            }
            else
            {
                return "Child";
            }
        }
        public static string MusbetMenfi(int num)
        {
            if (num / 2 > 0)
            {
                return "Cut";
            }
            else
            {
                return "Tek";
            }
        }
        public static string HefteninGunleri(int day)
        {
            switch (day)
            {
                case 1: return "Monday";
                case 2: return "Tuesday";
                case 3: return "Wednesday";
                case 4: return "Thursday";
                case 5: return "Friday";
                case 6: return "Saturday";
                case 7: return "Sunday";
                default: return "Error";
            }

        }
        public static double EdedinKubu(double num)
        {
            return Math.Pow(num, 3);
        }
        public static string AylarinGunleri(int day)
        {
            switch (day)
            {
                case 1: return "January 31";
                case 2: return "February 28";
                case 3: return "March 31";
                case 4: return "April 30";
                case 5: return "May 31";
                case 6: return "June 30";
                case 7: return "July 31";
                case 8: return "August 31";
                case 9: return "September 30";
                case 10: return "October 31";
                case 11: return "November 30";
                case 12: return "December 31";
                default: return "Error";
            }

        }
        public static void Bolunenler(params int[] numbers)
        {
            Console.WriteLine("3-ə bolunen ededler:");

            foreach (int num in numbers)
            {
                if (num % 3 == 0)
                {
                    Console.Write(num + " ");
                }
            }
        }


    }
}