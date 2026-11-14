using System;

namespace Practice9
{
    public class Program
    {
        public static Time FindMaximum(TimeArray times)
        {
            if (times == null || times.Length == 0)
                throw new ArgumentException("Массив пуст или не задан.");
            Time maximum = times[0];
            for (int index = 1; index < times.Length; index++)
            {
                if (times[index] > maximum)
                    maximum = times[index];
            }
            return maximum;
        }

        public static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            UserInterface.Run();
        }
    }
}
