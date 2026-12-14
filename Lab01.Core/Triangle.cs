using System;
using System.Collections.Generic;
using System.Text;

namespace Lab01.Core
{
    public class Triangle
    {
        public bool IsValid(double a, double b, double c)
        {
            if (a <= 0 || b <= 0 || c <= 0)
            {
                return false;
            }

            if (a + b <= c || a + c <= b || b + c <= a)
            {
                return false;
            }

            return true;
        }

        public double CalculateArea(double a, double b, double c)
        {
            double p = (a + b + c) / 2;

            double area = Math.Sqrt(p * (p - a) * (p - b) * (p - c));

            return area;
        }
    }
}
