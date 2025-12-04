using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Praktika_16
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Задание 1");
            var p1 = new Point(1, 2);
            var p2 = new Point(3, 4);
            Console.WriteLine(p1 + p2);
            Console.WriteLine(p2 - p1);

            Console.WriteLine("Задание 2");
            var s = new Score();
            s["Математика"] = 5;
            s["Русский"] = 4;
            Console.WriteLine(s["Математика"]);
            Console.WriteLine(s);

            Console.WriteLine("Задание 3");
            var m1 = new Money(10, 50);
            var m2 = new Money(5, 75);
            Console.WriteLine(m1 + m2);
            Console.WriteLine(m1 == new Money(10, 50));

            Console.WriteLine("Задание 4");
            var v1 = new Vector(1, 2, 3);
            var v2 = new Vector(4, 5, 6);
            Console.WriteLine(v1 * v2);
            v1[1] = 10;
            Console.WriteLine(v1);

            Console.WriteLine("Задание 5");
            var t1 = new Time(14, 35, 9);
            var t2 = new Time(9, 10, 5);
            Console.WriteLine(t1 > t2);
            Console.WriteLine(t1[1]);
            t1[2] = 59;
            Console.WriteLine(t1);
        }
    }
}
