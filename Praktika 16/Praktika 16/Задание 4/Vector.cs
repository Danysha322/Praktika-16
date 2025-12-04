using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Praktika_16
{
    class Vector
    {
        private double[] components;

        public Vector(params double[] components)
        {
            this.components = components;
        }
        public double this[int index]
        {
            get => components[index];
            set => components[index] = value;
        }
        public static double operator *(Vector v1, Vector v2)
        {
            if (v1.components.Length != v2.components.Length)
                throw new ArgumentException("Векторы должны иметь одинаковую размерность");

            double result = 0;
            for (int i = 0; i < v1.components.Length; i++)
            {
                result += v1.components[i] * v2.components[i];
            }
            return result;
        }
        public override string ToString()
        {
            return $"[{string.Join(", ", components)}]";
        }
    }
}
