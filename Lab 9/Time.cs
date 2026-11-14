using System;

namespace Practice9
{
    public class Time
    {
        private int hours;
        private int minutes;
        private static int objectCount;

        public int Hours
        {
            get { return hours; }
            set
            {
                if (value < 0 || value > (int.MaxValue - minutes) / 60)
                    throw new ArgumentException("Некорректное количество часов.");
                hours = value;
            }
        }

        public int Minutes
        {
            get { return minutes; }
            set
            {
                if (value < 0 || value > 59 || hours > (int.MaxValue - value) / 60)
                    throw new ArgumentException("Минуты должны быть от 0 до 59.");
                minutes = value;
            }
        }

        public static int ObjectCount { get { return objectCount; } }

        public Time() : this(0, 0) { }

        public Time(int hours, int minutes)
        {
            Hours = hours;
            Minutes = minutes;
            objectCount++;
        }

        public static Time Subtract(Time first, Time second)
        {
            if (first == null || second == null)
                throw new ArgumentException("Время не задано.");
            int difference = (int)first - (int)second;
            if (difference < 0)
                throw new ArgumentException("Результат не может быть отрицательным.");
            return new Time(difference / 60, difference % 60);
        }

        public Time Subtract(Time other)
        {
            return Subtract(this, other);
        }

        public static Time operator ++(Time time)
        {
            if (time == null || (int)time == int.MaxValue)
                throw new ArgumentException("Нельзя увеличить время.");
            int total = (int)time + 1;
            return new Time(total / 60, total % 60);
        }

        public static Time operator --(Time time)
        {
            if (time == null || (int)time == 0)
                throw new ArgumentException("Нельзя уменьшить нулевое время.");
            int total = (int)time - 1;
            return new Time(total / 60, total % 60);
        }

        public static implicit operator int(Time time)
        {
            if (time == null)
                throw new ArgumentException("Время не задано.");
            return time.Hours * 60 + time.Minutes;
        }

        public static explicit operator bool(Time time)
        {
            if (time == null)
                throw new ArgumentException("Время не задано.");
            return time.Hours != 0 && time.Minutes != 0;
        }

        public static bool operator <(Time first, Time second)
        {
            return (int)first < (int)second;
        }

        public static bool operator >(Time first, Time second)
        {
            return (int)first > (int)second;
        }

        public override string ToString()
        {
            return string.Format("{0} ч {1:D2} мин", Hours, Minutes);
        }
    }
}
