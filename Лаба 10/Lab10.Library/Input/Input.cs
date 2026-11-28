using System;
using System.IO;
namespace Lab10.Library;

public static class Input
{
    public static string ReadText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? text = Console.ReadLine();
            if (text == null)
                throw new EndOfStreamException();
            if (!string.IsNullOrWhiteSpace(text))
                return text.Trim();
            Console.WriteLine("Значение не должно быть пустым.");
        }
    }

    public static int ReadInt(string prompt, int minimum, int maximum)
    {
        while (true)
        {
            string text = ReadText(prompt);
            if (int.TryParse(text, out int value) && value >= minimum && value <= maximum)
                return value;
            Console.WriteLine($"Введите целое число от {minimum} до {maximum}.");
        }
    }

    public static decimal ReadDecimal(string prompt, decimal minimum, decimal maximum)
    {
        while (true)
        {
            string text = ReadText(prompt);
            if (decimal.TryParse(text, out decimal value) && value >= minimum && value <= maximum)
                return value;
            Console.WriteLine($"Введите число от {minimum} до {maximum}.");
        }
    }
}
