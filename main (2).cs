using System;

namespace Lab_1 // Оголошення простору імен
{
    public class Program // Оголошення класу Program
    {
        // Метод, який обчислює гіпотенузу та периметр прямокутного трикутника
        public static (double, double) CalculateHypotenuseAndPerimeter(double a, double b)
        {
            double c; // Гіпотенуза
            double p; // Периметр

            c = Math.Sqrt(a * a + b * b); // Формула гіпотенузи
            p = a + b + c; // Формула периметра

            return (c, p); // Повертаємо обидва значення (гіпотенузу, периметр)
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("Введіть катет a:");
            double a = double.Parse(Console.ReadLine()); // Зчитуємо значення катета a

            Console.WriteLine("Введіть катет b:");
            double b = double.Parse(Console.ReadLine()); // Зчитуємо значення катета b

            // Викликаємо метод, який повертає два значення – гіпотенузу та периметр
            (double c, double p) = CalculateHypotenuseAndPerimeter(a, b);

            // Виводимо результати
            Console.WriteLine("Гіпотенуза: " + c.ToString("0.00"));
            Console.WriteLine("Периметр: " + p.ToString("0.00"));

            Console.ReadLine();
        }
    }
}
