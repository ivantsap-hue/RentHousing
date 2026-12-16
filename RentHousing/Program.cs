using System;
using System.Text;

namespace RentHousing
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            bool running = true;
            while (running)
            {
                Console.WriteLine("=== Оренда житла ===");
                Console.WriteLine("1 — довідка про програму та сутність");
                Console.WriteLine("2 — розрахунок вартості оренди за площею (табулювання)");
                Console.WriteLine("3 — звіт за районами та кімнатами (таблиця на два входи)");
                Console.WriteLine("0 — вихід");
                Console.Write("Ваш вибір: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        ShowAbout();
                        Pause();
                        break;
                    case "2":
                        Console.WriteLine("Поки не зроблено.");
                        Pause();
                        break;
                    case "3":
                        Console.WriteLine("Поки не зроблено.");
                        Pause();
                        break;
                    case "0":
                        running = false;
                        Console.WriteLine("Роботу завершено. До побачення!");
                        break;
                    default:
                        Console.WriteLine("Помилка: немає такого пункту меню. Спробуйте ще раз.");
                        Pause();
                        break;
                }
            }
        }

        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу для повернення в меню...");
            Console.ReadKey(true);
            Console.Clear();
        }

        static void ShowAbout()
        {
            Console.WriteLine("=== Довідка про застосунок ===");
            Console.WriteLine("Оренда житла");
            Console.WriteLine("Сутності: Користувач, Оголошення (головна), Район (довідник).");
            Console.WriteLine("\nПоля головної сутності «Оголошення» (9 полів):");
            Console.WriteLine("  1. int — код оголошення");
            Console.WriteLine("  2. string — адреса");
            Console.WriteLine("  3. int — кількість кімнат");
            Console.WriteLine("  4. double — площа (кв. м)");
            Console.WriteLine("  5. int — поверх");
            Console.WriteLine("  6. double — ціна за місяць (грн)");
            Console.WriteLine("  7. DateTime — дата публікації");
            Console.WriteLine("  8. bool — чи здано");
            Console.WriteLine("  9. int — код району (із довідника)");
            Console.WriteLine("\nПідсумкова величина: середня ціна за квадратний метр по районах.");
        }
    }
}
