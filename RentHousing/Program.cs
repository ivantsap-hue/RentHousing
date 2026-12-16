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

            const int Capacity = 100;
            double[] rentPrices = new double[Capacity];
            int count = 0;

            bool running = true;
            while (running)
            {
                ShowMenu();
                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1": ShowAbout(); Pause(); break;
                    case "2": RunRentTabulation(); Pause(); break;
                    case "3": ShowDistrictsRoomsTable(); Pause(); break;
                    case "4": RunPricePerSqmCalculator(); Pause(); break;
                    case "5":
                        double newPrice = ReadDouble("Введіть місячну ціну оренди (від 500 до 1000000 грн): ", 500, 1000000);
                        AddRentPrice(rentPrices, ref count, newPrice, Capacity);
                        Console.WriteLine($"Поточна кількість записів у Main: {count}");
                        Pause();
                        break;
                    case "6": PrintRentPricesTable(rentPrices, count); Pause(); break;
                    case "0": running = false; Console.WriteLine("Роботу завершено. До побачення!"); break;
                    default: Console.WriteLine("Помилка: немає такого пункту меню. Спробуйте ще раз."); Pause(); break;
                }
            }
        }

        static void ShowMenu()
        {
            Console.WriteLine("=== Оренда житла ===");
            Console.WriteLine("1 — довідка про програму та сутність");
            Console.WriteLine("2 — розрахунок вартості оренди за площею (табулювання)");
            Console.WriteLine("3 — звіт за районами та кімнатами (таблиця на два входи)");
            Console.WriteLine("4 — розрахунок ціни за квадратний метр");
            Console.WriteLine("5 — додати ціну оренди до списку");
            Console.WriteLine("6 — вивести таблицю збережених цін оренди");
            Console.WriteLine("0 — вихід");
            Console.Write("Ваш вибір: ");
        }

        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу для повернення в меню...");
            Console.ReadKey(true);
            Console.Clear();
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                if (!int.TryParse(Console.ReadLine(), out int value))
                {
                    Console.WriteLine("Помилка: введено не ціле число. Спробуйте ще раз.");
                    continue;
                }
                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: число має бути в межах від {min} до {max}.");
                    continue;
                }
                return value;
            }
        }

        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                if (!double.TryParse(Console.ReadLine(), out double value))
                {
                    Console.WriteLine("Помилка: введено не число. Спробуйте ще раз.");
                    continue;
                }
                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: значення має бути в межах від {min} до {max}.");
                    continue;
                }
                return value;
            }
        }

        static void AddRentPrice(double[] prices, ref int count, double newPrice, int capacity)
        {
            if (count >= capacity)
            {
                Console.WriteLine("Помилка: масив заповнений, місця більше немає.");
                return;
            }
            prices[count] = newPrice;
            count++;
            Console.WriteLine($"Ціну {newPrice:F2} грн успішно додано.");
        }

        static void PrintRentPricesTable(double[] prices, int count)
        {
            Console.WriteLine("=== Збережені ціни оренди квартир ===");
            if (count == 0)
            {
                Console.WriteLine("Список порожній. Додайте хоча б одне значення.");
                return;
            }

            Console.WriteLine($"{"№",5}{"Ціна оренди, грн",20}");
            Console.WriteLine(new string('-', 25));
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"{i + 1,5}{prices[i],20:F2}");
            }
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

        static double CalculateTotalRent(double area, double ratePerSqm)
        {
            double baseRent = area * ratePerSqm;
            return baseRent + 15.0 * Math.Sqrt(area);
        }

        static double CalculatePricePerSqm(double monthlyPrice, double area)
        {
            return monthlyPrice / area;
        }

        static void RunPricePerSqmCalculator()
        {
            Console.WriteLine("=== Розрахунок ціни за квадратний метр ===");
            double price = ReadDouble("Введіть місячну вартість оренди (від 500 до 1000000 грн): ", 500, 1000000);
            double area = ReadDouble("Введіть площу житла (від 10 до 1000 кв. м): ", 10, 1000);

            double pricePerSqm = CalculatePricePerSqm(price, area);
            Console.WriteLine($"\nВартість 1 кв. м становить: {pricePerSqm:F2} грн/м²");
        }

        static void RunRentTabulation()
        {
            Console.WriteLine("=== Розрахунок вартості оренди залежно від площі ===");
            double fromArea = ReadDouble("Введіть початкову площу (від 10 до 500 м²): ", 10, 500);
            double toArea = ReadDouble($"Введіть кінцеву площу (від {fromArea} до 1000 м²): ", fromArea, 1000);
            double step = ReadDouble("Введіть крок площі (від 0,5 до 100 м²): ", 0.5, 100);

            PrintRentTabulation(fromArea, toArea, step);
        }

        static void PrintRentTabulation(double fromArea, double toArea, double step)
        {
            double ratePerSqm = 280.0;
            Console.WriteLine("\nБазова ставка: 280 грн/кв.м + обслуговування (15 * sqrt(площа))\n");
            Console.WriteLine($"{"Площа, м²",12}{"Оренда, грн",16}{"Разом з утрим.",18}");
            Console.WriteLine(new string('-', 46));

            for (double area = fromArea; area <= toArea + 1e-9; area += step)
            {
                double baseRent = area * ratePerSqm;
                double totalRent = CalculateTotalRent(area, ratePerSqm);

                Console.WriteLine($"{area,12:F1}{baseRent,16:F2}{totalRent,18:F2}");
            }
        }

        static void ShowDistrictsRoomsTable()
        {
            Console.WriteLine("=== Кількість доступних квартир за районами та кімнатами ===");
            int districts = ReadInt("Введіть кількість районів (рядків, від 1 до 20): ", 1, 20);
            int roomTypes = ReadInt("Введіть максимальну кількість кімнат (стовпців, від 1 до 10): ", 1, 10);

            Console.WriteLine();

            int[] colTotals = new int[roomTypes];
            int grandTotal = 0;

            Console.Write($"{"Район / Кімнати",-18}");
            for (int room = 1; room <= roomTypes; room++)
            {
                Console.Write($"{room + "-кімн.",10}");
            }
            Console.WriteLine($"{"Разом",12}");

            int lineWidth = 18 + roomTypes * 10 + 12;
            Console.WriteLine(new string('-', lineWidth));

            for (int d = 1; d <= districts; d++)
            {
                Console.Write($"{"Район №" + d,-18}");
                int rowSum = 0;

                for (int r = 1; r <= roomTypes; r++)
                {
                    int adsCount = (d * 2 + r) % 7 + 1;
                    rowSum += adsCount;
                    colTotals[r - 1] += adsCount;
                    Console.Write($"{adsCount,10}");
                }

                grandTotal += rowSum;
                Console.WriteLine($"{rowSum,12}");
            }

            Console.WriteLine(new string('-', lineWidth));

            Console.Write($"{"Разом",-18}");
            for (int r = 0; r < roomTypes; r++)
            {
                Console.Write($"{colTotals[r],10}");
            }
            Console.WriteLine($"{grandTotal,12}");
        }
    }
}
