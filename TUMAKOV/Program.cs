using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace TUMAKOV
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Упр 4.1");

            Console.Write("Введите номер дня в году(1-365): ");
            int dayNum = int.Parse(Console.ReadLine());

            int[] daysMonth = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
            string[] nameMonth = { "января", "февраля", "марта", "апреля", "мая", "июня", "июля", "августа", "сентября", "октября", "ноября", "декабря" };

            int day = dayNum;
            int month = 0;

            for (int i = 0; i < daysMonth.Length; i++)
            {
                if (day <= daysMonth[i])
                {
                    month = i;
                    break;
                }
                day -= daysMonth[i];
            }
            Console.WriteLine($"Номер дня = {dayNum} соответствует {day} {nameMonth[month]}");


            Console.WriteLine("Упр 4.2");

            try
            {
                Console.Write("Введите номер дня в году(1-365): ");
                int dayNum2 = int.Parse(Console.ReadLine());
                if (dayNum2 < 1 || dayNum2 > 365)
                {
                    throw new ArgumentOutOfRangeException();
                }

                int[] daysMonth2 = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
                string[] nameMonth2 = { "января", "февраля", "марта", "апреля", "мая", "июня", "июля", "августа", "сентября", "октября", "ноября", "декабря" };

                int day2 = dayNum2;
                int month2 = 0;

                for (int i = 0; i < daysMonth2.Length; i++)
                {
                    if (day2 <= daysMonth2[i])
                    {
                        month2 = i;
                        break;
                    }
                    day2 -= daysMonth2[i];
                }
                Console.WriteLine($"Номер дня = {dayNum2} соответствует {day2} {nameMonth2[month2]}");
            }
            catch (ArgumentOutOfRangeException)
            {
                Console.WriteLine("Введено число, не входящее в диапазон");
            }


            Console.WriteLine("Упр 4.1.1");
            try
            {
                string[] nameMonth2 = { "января", "февраля", "марта", "апреля", "мая", "июня", "июля", "августа", "сентября", "октября", "ноября", "декабря" };

                Console.Write("Введите год: ");
                int year = int.Parse(Console.ReadLine());

                int month2 = 0;

                if ((year % 4 == 0 && year % 100 != 0) || year % 400 == 0)
                {
                    int[] daysMonth2 = { 31, 29, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };

                    Console.Write("Введите номер дня в году(1-366): ");
                    int dayNum2 = int.Parse(Console.ReadLine());

                    if (dayNum2 < 1 || dayNum2 > 366)
                    {
                        throw new ArgumentOutOfRangeException();
                    }
                    int day2 = dayNum2;

                    for (int i = 0; i < daysMonth2.Length; i++)
                    {
                        if (day2 <= daysMonth2[i])
                        {
                            month2 = i;
                            break;
                        }
                        day2 -= daysMonth2[i];
                    }
                    Console.WriteLine($"Номер дня = {dayNum2} соответствует {day2} {nameMonth2[month2]}");

                }
                else
                {
                    int[] daysMonth2 = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };

                    Console.Write("Введите номер дня в году(1-365): ");
                    int dayNum2 = int.Parse(Console.ReadLine());

                    if (dayNum2 < 1 || dayNum2 > 365)
                    {
                        throw new ArgumentOutOfRangeException();
                    }
                    int day2 = dayNum2;

                    for (int i = 0; i < daysMonth2.Length; i++)
                    {
                        if (day2 <= daysMonth2[i])
                        {
                            month2 = i;
                            break;
                        }
                        day2 -= daysMonth2[i];
                    }
                    Console.WriteLine($"Номер дня = {dayNum2} соответствует {day2} {nameMonth2[month2]}");
                }

            }

            catch (ArgumentOutOfRangeException)
            {
                Console.WriteLine("Введено число, не входящее в диапазон");
            }


        }
    }
}
