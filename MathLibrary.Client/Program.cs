using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MathLibrary;
namespace MathLibrary.Client
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Демонстрация работы MathLibrary.dll ===\n");
            double a = 3, b = -5, c =2;
            Console.WriteLine($"Сложение: {a} + {b} = {Calculator.Add(a, b)}");
            try
            {
                Calculator.Divide(a, 0);
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
            Console.WriteLine("\n--- Проверка чисел на простоту ---");
            int[] numbersToCheck = { 2, 3, 4, 5, 7, 9, 11, 12, 13, 15 };
            foreach (int num in numbersToCheck)
            {
                bool isPrime = Calculator.IsPrime(num);
                Console.WriteLine($"Число {num} является простым? -> {isPrime}");
            }
            Console.WriteLine($"Вычитание: {a} - {b} = {Calculator.Subtract(a, b)}");
            Console.WriteLine($"Умножение: {a} * {b} = {Calculator.Multiply(a, b)}");
            Console.WriteLine($"Возведение в степень: {a} ^ {b} = {Calculator.Power(a, b)}");
            Console.WriteLine($"Факториал: {a} ! = {Calculator.Factorial(a)}");
            Console.WriteLine($"Уравнение: {a}x² + {b}x + {c} = 0\n {Calculator.SolveQuadratic(a,b,c,out double? x1, out double? x2)}");
        }
    }
}
