using System;

namespace Practice9
{
    public class TimeArray
    {
        private Time[] times;
        private static int objectCount;
        public int Length { get { return times.Length; } }
        public static int ObjectCount { get { return objectCount; } }

        public TimeArray() : this(new Time[0]) { }

        public TimeArray(int length, Random random)
        {
            if (length < 0 || random == null)
                throw new ArgumentException("Некорректные параметры массива.");
            times = new Time[length];
            for (int index = 0; index < length; index++)
                times[index] = new Time(random.Next(24), random.Next(60));
            objectCount++;
        }

        public TimeArray(Time[] values)
        {
            if (values == null)
                throw new ArgumentException("Массив не задан.");
            times = new Time[values.Length];
            for (int index = 0; index < values.Length; index++)
            {
                if (values[index] == null)
                    throw new ArgumentException("Элемент времени не задан.");
                times[index] = values[index];
            }
            objectCount++;
        }

        public Time this[int index]
        {
            get
            {
                CheckIndex(index);
                return times[index];
            }
            set
            {
                CheckIndex(index);
                if (value == null)
                    throw new ArgumentException("Элемент времени не задан.");
                times[index] = value;
            }
        }

        private void CheckIndex(int index)
        {
            if (index < 0 || index >= times.Length)
                throw new ArgumentException("Индекс за пределами массива.");
        }

        public string GetElements()
        {
            if (Length == 0)
                return "Массив пуст.";
            string result = "";
            for (int index = 0; index < Length; index++)
                result += string.Format("{0}: {1}\n", index + 1, this[index]);
            return result;
        }
    }
}
