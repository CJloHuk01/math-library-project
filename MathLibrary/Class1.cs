using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MathLibrary
{
    public class Calculator
    {
        public static double Add(double a, double b)
        {
           double sum = a + b;
            return sum;
        }

        public static double Subtract(double a, double b)
        {
            double sum = a - b;
            return sum;
        }

        public static double Multiply(double a, double b)
        {
            double sum = a * b;
            return sum;
        }

        public static double Divide(double a, double b)
        {
            if (b==0)
            {
                throw new DivideByZeroException("Делитель не может быть равен нулю");
            }
            double sum = a / b;

            return sum;
        }

        public static double Powder(double number, double power)
        {
            double sum = Math.Pow(number, power);
            return sum;
        }

        public static double Factorial(double n)
        {
            if (n < 0)
                throw new ArgumentException("Число не может быть отрицательным", nameof(n));

            double result = 1;
            for (double i = 2; i <= n; i++)
                result *= i;
            return result;
        }

        public static bool SolveQuadratic(double a, double b, double c, out double? x1, out double? x2)
        {
            if (a == 0)
            {
                if (b == 0)
                {
                    x1 = x2 = null;
                    throw new ArgumentException("Коэффициенты a и b не могут одновременно быть равны нулю. Это не уравнение.");
                }

                x1 = -c / b;
                x2 = null;
                return true;
            }

            double D = Math.Pow(b,2) - 4 * a * c; 

            if (D < 0)
            {
                x1 = x2 = null;
                return false; 
            }

            if (D == 0)
            {
                x1 = x2 = -b / (2 * a);
                return true;
            }

            double sqrtD = Math.Sqrt(D);
            x1 = (-b + sqrtD) / (2 * a);
            x2 = (-b - sqrtD) / (2 * a);
            return true;
        }

        public static bool IsPrime(int number)
        {
            if (number < 2)
                return false;

            for (int i = 2; i < number; i++)
            {
                if (number % i == 0)
                    return false;
            }

            return true;
        }

    }
}
