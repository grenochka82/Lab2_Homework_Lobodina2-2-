namespace Lab2_Homework_Lobodina2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1 задание
            Console.Write("Введите число: ");
            string input = Console.ReadLine();
            if (int.TryParse(input, out var number))
            {
                Console.WriteLine(number % 2 == 0 ? $"Число {number} чётное" : $"Число {number} нечётное");
            }
            else
            {
                Console.WriteLine("Ошибка: Введено не число!");
            }
            // 2 задание 
            {
                Console.Write("Введите пароль: ");
                string password = Console.ReadLine();
                Console.Write("Подтвердите пароль: ");
                string sndPassword = Console.ReadLine();
                if (password == sndPassword)
                {
                    Console.WriteLine("Пароль принят");
                }
                else
                {
                    Console.WriteLine("Пароль не принят");
                }
            }
            // 3 задание 
            {
                Console.Write("Введите четырёхзначное число: ");
                int num = int.Parse(Console.ReadLine());
                int stnum = num / 1000;
                int ndnum = (num / 100) % 10;
                int rdnum = (num / 10) % 10;
                int rtnum = num % 10;
                if (stnum + rtnum == ndnum - rdnum
                    )
                {
                    Console.WriteLine("ДА");
                }
                else
                {
                    Console.WriteLine("НЕТ");
                }
            }
            // 4 задание
            {
                Console.Write("Введите ваш возраст: ");
                int age = int.Parse(Console.ReadLine());
                if (age >= 18)
                {
                    Console.WriteLine("Доступ разрешен");
                }
                else
                {
                    Console.WriteLine("Доступ запрещен");
                }
            }
            // 5 задание 
            {
                Console.Write("Введите первое число: ");
                int a = int.Parse(Console.ReadLine());

                Console.Write("Введите второе число: ");
                int b = int.Parse(Console.ReadLine());
                if (a < b)
                {
                    Console.WriteLine($"Наименьшее число: {a}");
                }
                else
                {
                    Console.WriteLine($"Наименьшее число: {b}");
                }
            }
            // 6 задание 
            {
                Console.Write("Введите первое число: ");
                double a = double.Parse(Console.ReadLine());
                Console.Write("Введите второе число: ");
                double b = double.Parse(Console.ReadLine());
                Console.Write("Введите операцию(действие) (+, -, *, /): ");
                string operation = Console.ReadLine();
                double result;
                if (operation == "+")
                {
                    result = a + b;
                    Console.WriteLine($"{a} + {b} = {result}");
                }
                else if (operation == "-")
                {
                    result = a - b;
                    Console.WriteLine($"{a} - {b} = {result}");
                }
                else if (operation == "*")
                {
                    result = a * b;
                    Console.WriteLine($"{a} * {b} = {result}");
                }
                else if (operation == "/")
                {
                    if (b != 0)
                    {
                        result = a / b;
                        Console.WriteLine($"{a} / {b} = {result}");
                    }
                    else
                    {
                        Console.WriteLine("Ошибка: деление на ноль!");
                    }
                }
                else
                {
                    Console.WriteLine("Ошибка: неверная операция!");
                }
            }
            // 7 задание 
            {
                Console.Write("Введите номер дня недели (1-7): ");
                int dNumber = int.Parse(Console.ReadLine());
                string day;
                switch (dNumber)
                {
                    case 1:
                        day = "Понедельник";
                        break;
                    case 2:
                        day = "Вторник";
                        break;
                    case 3:
                        day = "Среда";
                        break;
                    case 4:
                        day = "Четверг";
                        break;
                    case 5:
                        day = "Пятница";
                        break;
                    case 6:
                        day = "Суббота";
                        break;
                    case 7:
                        day = "Воскресенье";
                        break;
                    default:
                        day = "Ошибка. Введите число от 1 до 7!";
                        break;
                }
                Console.WriteLine(day);
            }
            // 8 задание
            {
                Console.Write("Введите первое число: ");
                double num1 = double.Parse(Console.ReadLine());

                Console.Write("Введите второе число: ");
                double num2 = double.Parse(Console.ReadLine());

                Console.Write("Введите операцию (+, -, *, /): ");
                string operation = Console.ReadLine();

                switch (operation)
                {
                    case "+":
                        Console.WriteLine($"{num1} + {num2} = {num1 + num2}");
                        break;
                    case "-":
                        Console.WriteLine($"{num1} - {num2} = {num1 - num2}");
                        break;
                    case "*":
                        Console.WriteLine($"{num1} * {num2} = {num1 * num2}");
                        break;
                    case "/":
                        if (num2 != 0)
                        {
                            Console.WriteLine($"{num1} / {num2} = {num1 / num2}");
                        }
                        else
                        {
                            Console.WriteLine("Ошибка: деление на ноль!");
                        }
                        break;
                    default:
                        Console.WriteLine("Ошибка: неверная операция!");
                        break;
                }
            }
            // 9 задание
            {
                Console.WriteLine("Выбор уровня сложности игры");
                Console.WriteLine("1 - Легкий");
                Console.WriteLine("2 - Средний");
                Console.WriteLine("3 - Сложный");
                Console.Write("Введите номер уровня (1-3): ");
                int level = int.Parse(Console.ReadLine());
                switch (level)
                {
                    case 1:
                        Console.WriteLine("Выбран легкий уровень:");
                        Console.WriteLine("- Медленные противники");
                        Console.WriteLine("- Больше времени на выполнение заданий");
                        Console.WriteLine("- Подсказки доступны");
                        break;
                    case 2:
                        Console.WriteLine("Выбран средний уровень:");
                        Console.WriteLine("- Стандартная скорость игры");
                        Console.WriteLine("- Умеренная сложность заданий");
                        Console.WriteLine("- Ограниченное количество подсказок");
                        break;
                    case 3:
                        Console.WriteLine("Выбран сложный уровень:");
                        Console.WriteLine("- Быстрые и умные противники");
                        Console.WriteLine("- Ограниченное время на выполнение");
                        Console.WriteLine("- Подсказки отключены");
                        break;
                    default:
                        Console.WriteLine("Ошибка: введите число от 1 до 3!");
                        break;
                }
            }

        }
    }
}