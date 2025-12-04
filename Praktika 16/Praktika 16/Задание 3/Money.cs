using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Praktika_16
{
    class Money
    {
        public int Rubles { get; private set; }
        public int Kopeks { get; private set; }

        public Money(int rubles, int kopeks)
        {
            int totalKopeks = rubles * 100 + kopeks;
            Rubles = totalKopeks / 100;
            Kopeks = totalKopeks % 100;
        }
        public static Money operator +(Money m1, Money m2)
        {
            int totalKopeks = (m1.Rubles * 100 + m1.Kopeks) + (m2.Rubles * 100 + m2.Kopeks);
            return new Money(totalKopeks / 100, totalKopeks % 100);
        }
        public static bool operator ==(Money m1, Money m2)
        {
            if (ReferenceEquals(m1, m2)) return true;
            if (ReferenceEquals(m1, null) || ReferenceEquals(m2, null)) return false;

            return m1.Rubles == m2.Rubles && m1.Kopeks == m2.Kopeks;
        }
        public static bool operator !=(Money m1, Money m2)
        {
            return !(m1 == m2);
        }

        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType())
                return false;

            Money other = (Money)obj;
            return this == other;
        }

        public override int GetHashCode()
        {
            return (Rubles * 100 + Kopeks).GetHashCode();
        }

        public override string ToString()
        {
            return $"{Rubles} руб. {Kopeks:D2} коп";
        }
    }
}
