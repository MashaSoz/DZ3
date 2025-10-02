using System;
using Week;

namespace FILE3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("№1");
            Console.WriteLine("Определить, является ли данная последовательность упорядоченной по возрастанию и порядковый номер первого числа, которое нарушает данную последовательность.");

            int[] pos = new int[10];
            bool f = true;
            for (int i = 0; i < 10; i++)
            {
                Console.Write($"Введите {i + 1} элемент последовательности: ");
                string readPos = Console.ReadLine();
                int.TryParse(readPos, out pos[i]);
            }
            for (int i = 0; i < pos.Length - 1; i++)
            {
                if (pos[i] > pos[i + 1])
                {
                    Console.WriteLine($"Эта последовательность не упорядочена по возрастанию. Номер числа, которое нарушает последовательность: {pos[i + 1]}.");
                    f = false;
                    break;
                }
            }
            if (f) { Console.WriteLine("Эта последовательность упорядочена по возрастанию"); }



            Console.WriteLine("№2");
            Console.WriteLine("По заданному номеру карты определить достоинство соответствующей карты.");

            try
            {
                Console.Write("Введите номер карты (6-14): ");
                int k = int.Parse(Console.ReadLine());

                if (k < 6 || k > 14)
                {
                    throw new ArgumentOutOfRangeException();
                }

                string[] cards = { "шестерка", "семерка", "восьмерка", "девятка", "десятка", "валет", "дама", "король", "туз" };
                Console.WriteLine($"Номер карты = {k} - это {cards[k - 6]}");
            }
            catch (ArgumentOutOfRangeException)
            {
                Console.WriteLine("Введено число, не входящее в диапазон");
            }


            Console.WriteLine("№3");
            Console.WriteLine("Напишите программу, которая принимает на входе строку и производит выходные данные в соответствии\n");

            Console.WriteLine("Список: Jabroni, School Counselor, Programmer, Bike Gang Member, Politician, Rapper");

            Console.Write("Введите слово из представленного выше списка: ");
            string input = Console.ReadLine();
            string inputLower = input.ToLower();
            switch (inputLower)
            {
                case "jabroni":
                    Console.WriteLine("Patron Tequila");
                    break;
                case "school counselor":
                    Console.WriteLine("Anything with Alcohol");
                    break;
                case "programmer":
                    Console.WriteLine("Hipster Craft Beer");
                    break;
                case "bike gang member":
                    Console.WriteLine("Moonshine");
                    break;
                case "politician":
                    Console.WriteLine("Your tax dollars");
                    break;
                case "rapper":
                    Console.WriteLine("Cristal");
                    break;
                default:
                    Console.WriteLine("Beer");
                    break;
            }

            Console.WriteLine("№4");
            Console.WriteLine("Составить программу, которая в зависимости от порядкового номера дня недели, выводит его название");


            Console.WriteLine("Введите число: ");
            string numDay = Console.ReadLine();

            if (int.TryParse(numDay, out int dayNum))
            {
                if (dayNum > 0 && dayNum < 8)
                {
                    DayWeek day = (DayWeek)dayNum;
                    Console.WriteLine($"День недели под номером {numDay} - это {day}");
                }
                else
                {
                    Console.WriteLine("Введено число, не входящее в диапазон");
                }
            }
            else
            {
                Console.WriteLine("Введено некорректное значение");
            }

            Console.WriteLine("№5");
            Console.WriteLine("Создать массив строк. При встрече элемента Hello Kitty или Barbie doll необходимо положить их в сумку. Вывести на экран сколько кукол в сумке.");

            string[] dolls = {"Barbie doll", "MonsterHigh", "Barbie doll", "Labubu", "Hello Kitty", "Labubu"};
            int sDolls = 0;
            foreach (string toy in dolls)
            {
                if (toy == "Hello Kitty" || toy == "Barbie doll")
                {
                    sDolls++;
                }
            }
            Console.WriteLine($"Количество кукол в сумке: {sDolls}");












        }





    }
    }

