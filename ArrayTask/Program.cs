using System.Text;
using ArrayTask;

class Program
    {
        static void Main(string[] args)
        {
            
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            while (true)
            {
                Console.WriteLine("==================================");
                Console.WriteLine("   Меню задач по масивах (1–10)   ");
                Console.WriteLine("==================================");
                Console.WriteLine("1  – Максимальна кількість 1 підряд");
                Console.WriteLine("2  – Числа з парною кількістю цифр");
                Console.WriteLine("3  – Квадрати відсортованого масиву");
                Console.WriteLine("4  – Подвійні нулі");
                Console.WriteLine("5  – Об’єднати відсортовані масиви");
                Console.WriteLine("6  – Видалити дублікати з відсортованого масиву");
                Console.WriteLine("7  – Перевірити, чи існують N і 2*N");
                Console.WriteLine("8  – Дійсний гірський масив");
                Console.WriteLine("9  – Замінити елементи на найбільший справа");
                Console.WriteLine("10 – Відсортувати масив за парністю");
                Console.WriteLine("0  – Вихід");
                Console.WriteLine("==================================");
                Console.Write("Ваш вибір: ");

                string input = Console.ReadLine();
                if (!int.TryParse(input, out int choice))
                {
                    Console.WriteLine("Некоректне число. Спробуйте ще раз.\n");
                    continue;
                }

                if (choice == 0)
                {
                    Console.WriteLine("Вихід із програми. До побачення!");
                    break;
                }

                Console.WriteLine();

                switch (choice)
                {
                    case 1:
                        Task1.Run();
                        break;
                    case 2:
                        Task2.Run();
                        break;
                    case 3:
                        Task3.Run();
                        break;
                    case 4:
                        Task4.Run();
                        break;
                    case 5:
                        Task5.Run();
                        break;
                    case 6:
                        Task6.Run();
                        break;
                    case 7:
                        Task7.Run();
                        break;
                    case 8:
                        Task8.Run();
                        break;
                    case 9:
                        Task9.Run();
                        break;
                    case 10:
                        Task10.Run();
                        break;
                    default:
                        Console.WriteLine("Нема такого пункту меню. Спробуйте ще раз.");
                        break;
                }

                Console.WriteLine();
                Console.WriteLine("Натисніть Enter, щоб повернутися в меню...");
                Console.ReadLine();
                Console.Clear();
            }
        }
    }
    