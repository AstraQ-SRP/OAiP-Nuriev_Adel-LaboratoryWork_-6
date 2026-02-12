using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NurievAdel_Lab6
{
    internal class ArithmeticProgression
    {
        private double first;
        private double second;
        public ArithmeticProgression(double first, double second)
        {
            this.first = first;
            this.second = second;
        }
        public double First
        {
            get { return first; }
            set { first = value; }
        }
        public double Second
        {
            get { return second; }
            set { second = value; }
        }
        public double Element_i(int i)
        {
            return First + (i - 1) * Second;
        }
        public double CalculateSum(int n)
        {
            if (n <= 0)
            {
                return 0;
            }
            double sum = (n / 2.0) * (2 * First + (n - 1) * Second);
            return sum;
        }
    }
}
