using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MathLibrary
{
    public class Calculator
    {
        public static double Add(double a, double b)
        {
            double c = a+b;
            return c;
        }
        public static double Subtract(double a, double b)
        {
            double c = a - b;
            return c;
        }
        public static double Multiply(double a, double b)
        {
            double c = a * b;
            return c;
        }
        public static double Divide(double a, double b)
        {
            if (b == 0)
            {
                throw new DivideByZeroException("Делить на ноль нельзя");
            }
            else {
                double c = a / b;
                return c;
            }
        }
        //метод возведения в степень
        public static double Power(double a, double b)
        {
            double c = Math.Pow(a,b);
            return c;
        }
        //метод вычисления факториал числа
        public static long Factorial(double a)
        {
            if (a == 0 || a == 1)
            {
                return 1;
            }
            else if (a < 0) { throw new DivideByZeroException("Число не можт быть отрицательное"); }
            else {
                long c = 1;
                for (int i = 2; i <= a; i++)
                    {
                        c *= i;
                    }
                return c; 
            }
        }
        public static bool IsPrime(int number)
        {
            if (number <= 1)
                return false;

            for (int i = 2; i < number; i++)
            {
                if (number % i == 0)
                    return false;
            }
            return true;
        }
        //метод решения квадратного уравнения
        public static string SolveQuadratic(double a, double b, double c, out double? x1, out double? x2)
        {
            x1 = null;
            x2 = null;
            if (a == 0)
            {
                if (b == 0)
                {
                    if (c == 0)
                        return "x - любое число";
                    else
                        return "нет решений";
                }
                x1 = -c / b;
                return $"x = {x1}";
            }
            double discriminant = b * b - 4 * a * c;
            if (discriminant < 0) { return "нет решений"; }
            if (discriminant == 0)
            {
                x1 = -b / (2 * a);
                x2 = x1;
                return $"x = {x1}";
            }
            else
            {
                double sqrtD = Math.Sqrt(discriminant);
                x1 = (-b - sqrtD) / (2 * a);
                x2 = (-b + sqrtD) / (2 * a);
            }
            return $"x1 = {x1}, x2 = {x2}";

        }
        public static double CalculateCircleArea(double radius)
        {
            if (radius < 0)
                throw new ArgumentException("Радиус не может быть отрицательным");

            return Math.PI * Math.Pow(radius, 2);
        }
        // Цельсий в Фаренгейт
        public static double CelsiusToFahrenheit(double celsius)
        {
            return (celsius * 9 / 5) + 32;
        }

        // Фаренгейт в Цельсий
        public static double FahrenheitToCelsius(double fahrenheit)
        {
            return (fahrenheit - 32) * 5 / 9;
        }

        // Цельсий в Кельвин
        public static double CelsiusToKelvin(double celsius)
        {
            return celsius + 273.15;
        }

        // Кельвин в Цельсий
        public static double KelvinToCelsius(double kelvin)
        {
            return kelvin - 273.15;
        }
        public static double CalculateHypotenuseSafe(double a, double b)
        {
            if (a < 0 || b < 0)
                throw new ArgumentException("Длины сторон не могут быть отрицательными");
            if (a > Math.Sqrt(double.MaxValue) || b > Math.Sqrt(double.MaxValue))
                throw new ArgumentException("Слишком большие значения сторон");

            return Math.Sqrt(a * a + b * b);
        }
    }
}
