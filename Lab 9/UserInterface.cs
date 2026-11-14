using System;
using System.IO;

namespace Practice9
{
    public class UserInterface
    {
        public static void Run()
        {
            try
            {
                while (true)
                {
                    Console.WriteLine("\nПрактическая работа №9, вариант 7");
                    Console.WriteLine("1. Вычитание времени и операции");
                    Console.WriteLine("2. Массив времени и максимум");
                    Console.WriteLine("0. Выход");
                    int choice = ReadInt("Выберите действие: ", 0, 2);
                    if (choice == 0)
                        return;
                    if (choice == 1)
                        ShowOperations();
                    else
                        ShowArray();
                }
            }
            catch (EndOfStreamException)
            {
                Console.WriteLine("Ввод завершён.");
            }
        }

        private static void ShowOperations()
        {
            Console.WriteLine("Первое время:");
            Time first = ReadTime();
            Console.WriteLine("Второе время:");
            Time second = ReadTime();
            Console.WriteLine("Первое: {0}; второе: {1}", first, second);
            try
            {
                Console.WriteLine("Вычитание статическим методом: {0}", Time.Subtract(first, second));
                Console.WriteLine("Вычитание методом объекта: {0}", first.Subtract(second));
            }
            catch (ArgumentException exception)
            {
                Console.WriteLine(exception.Message);
            }
            try
            {
                Time increased = first;
                increased++;
                Console.WriteLine("Первое время + 1 минута: {0}", increased);
            }
            catch (ArgumentException exception) { Console.WriteLine(exception.Message); }
            try
            {
                Time decreased = first;
                decreased--;
                Console.WriteLine("Первое время - 1 минута: {0}", decreased);
            }
            catch (ArgumentException exception) { Console.WriteLine(exception.Message); }
            int totalMinutes = first;
            Console.WriteLine("Первое время в минутах: {0}", totalMinutes);
            Console.WriteLine("Часы и минуты первого времени не равны нулю: {0}", (bool)first);
            Console.WriteLine("Первое меньше второго: {0}", first < second);
            Console.WriteLine("Первое больше второго: {0}", first > second);
            ShowCounts();
        }

        private static void ShowArray()
        {
            Console.WriteLine("1. Пустой массив; 2. Случайный; 3. Ввод с клавиатуры");
            int choice = ReadInt("Способ создания: ", 1, 3);
            TimeArray times;
            if (choice == 1)
                times = new TimeArray();
            else
            {
                int length = ReadInt("Количество элементов (0–100): ", 0, 100);
                if (choice == 2)
                    times = new TimeArray(length, new Random());
                else
                {
                    Time[] values = new Time[length];
                    for (int index = 0; index < length; index++)
                    {
                        Console.WriteLine("Элемент {0}:", index + 1);
                        values[index] = ReadTime();
                    }
                    times = new TimeArray(values);
                }
            }
            Console.WriteLine(times.GetElements());
            if (times.Length > 0)
                Console.WriteLine("Максимальное время: {0}", Program.FindMaximum(times));
            ShowCounts();
        }

        private static Time ReadTime()
        {
            int hours = ReadInt("Часы: ", 0, (int.MaxValue - 59) / 60);
            int minutes = ReadInt("Минуты (0–59): ", 0, 59);
            return new Time(hours, minutes);
        }

        private static int ReadInt(string prompt, int minimum, int maximum)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (input == null)
                    throw new EndOfStreamException();
                int value;
                if (int.TryParse(input, out value) && value >= minimum && value <= maximum)
                    return value;
                Console.WriteLine("Ошибка: введите целое число от {0} до {1}.", minimum, maximum);
            }
        }

        private static void ShowCounts()
        {
            Console.WriteLine("Создано объектов Time: {0}; TimeArray: {1}", Time.ObjectCount, TimeArray.ObjectCount);
        }
    }
}
