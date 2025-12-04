using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Praktika_16
{
    class Time
    {
        public int Hours { get; private set; }
        public int Minutes { get; private set; }
        public int Seconds { get; private set; }

        public Time(int hours, int minutes, int seconds)
        {
            Hours = hours % 24;
            Minutes = minutes % 60;
            Seconds = seconds % 60;
        }
        private int TotalSeconds => Hours * 3600 + Minutes * 60 + Seconds;
        public static bool operator >(Time t1, Time t2) =>
            t1.TotalSeconds > t2.TotalSeconds;
        public static bool operator <(Time t1, Time t2) =>
            t1.TotalSeconds < t2.TotalSeconds;
        public int this[int index]
        {
            get
            {
                switch (index)
                {
                    case 0: return Hours;
                    case 1: return Minutes;
                    case 2: return Seconds;
                    default: return -1;
                }
            }
            set
            {
                switch (index)
                {
                    case 0:
                        Hours = value % 24;
                        break;
                    case 1:
                        Minutes = value % 60;
                        break;
                    case 2:
                        Seconds = value % 60;
                        break;
                }
            }
        }
        public override string ToString() =>
            $"{Hours:D2}:{Minutes:D2}:{Seconds:D2}";
    }
}
