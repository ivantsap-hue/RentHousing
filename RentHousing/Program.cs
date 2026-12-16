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
                        ShowRentTabulation();
                        Pause();
                        break;
                    case "3":
                        ShowDistrictsRoomsTable();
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
            Console.WriteLine("Тема №27: Оренда житла");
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

        static void ShowRentTabulation()
        {
            Console.WriteLine("=== Розрахунок вартості оренди залежно від площі ===");
            Console.WriteLine("Формула: базова ставка 280 грн/кв.м + обслуговування (15 * sqrt(площа))\n");

            double fromArea = 25.0;
            double toArea = 75.0;
            double step = 5.5;
            double ratePerSqm = 280.0;

            Console.WriteLine($"{"Площа, м²",12}{"Оренда, грн",16}{"Разом з утрим.",18}");
            Console.WriteLine(new string('-', 46));

            for (double area = fromArea; area <= toArea + 1e-9; area += step)
            {
                double baseRent = area * ratePerSqm;
                double totalRent = baseRent + 15.0 * Math.Sqrt(area);

                Console.WriteLine($"{area,12:F1}{baseRent,16:F2}{totalRent,18:F2}");
            }
        }

        static void ShowDistrictsRoomsTable()
        {
            Console.WriteLine("=== Кількість доступних квартир за районами та кімнатами ===");

            int districts = 4;
            int roomTypes = 3;

            Console.Write($"{"Район / Кімнати",-18}");
            for (int room = 1; room <= roomTypes; room++)
            {
                Console.Write($"{room + "-кімн.",10}");
            }
            Console.WriteLine($"{"Разом",12}");
            Console.WriteLine(new string('-', 18 + roomTypes * 10 + 12));

            for (int d = 1; d <= districts; d++)
            {
                Console.Write($"{"Район №" + d,-18}");
                int rowSum = 0;

                for (int r = 1; r <= roomTypes; r++)
                {
                    int adsCount = (d * 2 + r) % 7 + 1;
                    rowSum += adsCount;
                    Console.Write($"{adsCount,10}");
                }

                Console.WriteLine($"{rowSum,12}");
            }
        }
    }
}
