using System;

namespace Tasks
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            while (true)
            {
                Console.WriteLine("\nОберіть завдання:");
                Console.WriteLine("1 - FizzBuzz");
                Console.WriteLine("2 - Розрахунок відсотків");
                Console.WriteLine("3 - Створення числа з чотирьох цифр");
                Console.WriteLine("0 - Вихід");
                Console.Write("Ваш вибір: ");

                if (int.TryParse(Console.ReadLine(), out int choice))
                {
                    switch (choice)
                    {
                        case 1:
                            Task1_FizzBuzz();
                            break;
                        case 2:
                            Task2_Percent();
                            break;
                        case 3:
                            Task3_CreateNumber();
                            break;
                        case 0:
                            return;
                        default:
                            Console.WriteLine("Неправильний вибір. Спробуйте ще раз.");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Будь ласка, введіть число.");
                }
            }
        }
        
        // Завдання 1: FizzBuzz
        static void Task1_FizzBuzz()
        {
            Console.Write("Введіть число від 1 до 100: ");
            string input = Console.ReadLine();

            if (int.TryParse(input, out int number))
            {
                if (number < 1 || number > 100)
                {
                    Console.WriteLine("Помилка: число має бути в діапазоні від 1 до 100");
                }
                else
                {
                    if (number % 3 == 0 && number % 5 == 0)
                    {
                        Console.WriteLine("Fizz Buzz");
                    }
                    else if (number % 3 == 0)
                    {
                        Console.WriteLine("Fizz");
                    }
                    else if (number % 5 == 0)
                    {
                        Console.WriteLine("Buzz");
                    }
                    else
                    {
                        Console.WriteLine(number);
                    }
                }
            }
            else
            {
                Console.WriteLine("Помилка: введіть коректне ціле число");
            }
        }

        // Завдання 2: Розрахунок відсотків
        static void Task2_Percent()
        {
            Console.Write("Введіть число: ");
            string valueInput = Console.ReadLine();
            Console.Write("Введіть відсоток: ");
            string percentInput = Console.ReadLine();

            if (double.TryParse(valueInput, out double value) && double.TryParse(percentInput, out double percent))
            {
                double result = (value * percent) / 100;
                Console.WriteLine($"{percent}% від {value} = {result}");
            }
            else
            {
                Console.WriteLine("Помилка: введіть коректні числа");
            }
        }

        // Завдання 3: Створення числа з чотирьох цифр
        static void Task3_CreateNumber()
        {
            Console.Write("Введіть першу цифру: ");
            string d1 = Console.ReadLine();
            Console.Write("Введіть другу цифру: ");
            string d2 = Console.ReadLine();
            Console.Write("Введіть третю цифру: ");
            string d3 = Console.ReadLine();
            Console.Write("Введіть четверту цифру: ");
            string d4 = Console.ReadLine();

            if (IsSingleDigit(d1) && IsSingleDigit(d2) && IsSingleDigit(d3) && IsSingleDigit(d4))
            {
                int number = int.Parse(d1 + d2 + d3 + d4);
                Console.WriteLine($"Сформоване число: {number}");
            }
            else
            {
                Console.WriteLine("Помилка: введіть лише цифри (0-9)");
            }
        }

        // Допоміжний метод для перевірки, чи є рядок однією цифрою
        static bool IsSingleDigit(string s)
        {
            return s.Length == 1 && char.IsDigit(s[0]);
        }
    }
}