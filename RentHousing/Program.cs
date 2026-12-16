using System;
using System.Globalization;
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
            int[] ids = new int[Capacity];
            string[] addresses = new string[Capacity];
            int[] rooms = new int[Capacity];
            double[] areas = new double[Capacity];
            int[] floors = new int[Capacity];
            double[] prices = new double[Capacity];
            DateTime[] publishedDates = new DateTime[Capacity];
            bool[] isRented = new bool[Capacity];
            int[] districtIds = new int[Capacity];

            int count = 0;
            int nextId = 1;

            bool running = true;
            while (running)
            {
                ShowMenu();
                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        ShowAllListings(ids, addresses, rooms, areas, floors, prices, publishedDates, isRented, districtIds, count);
                        Pause();
                        break;
                    case "2":
                        AddListing(ids, addresses, rooms, areas, floors, prices, publishedDates, isRented, districtIds, ref count, ref nextId, Capacity);
                        Pause();
                        break;
                    case "3":
                        SeedListings(ids, addresses, rooms, areas, floors, prices, publishedDates, isRented, districtIds, ref count, ref nextId, Capacity);
                        Pause();
                        break;
                    case "4":
                        int pos = ReadInt("Введіть порядковий номер рядка для видалення: ", 1, Capacity);
                        RemoveListingAt(ids, addresses, rooms, areas, floors, prices, publishedDates, isRented, districtIds, ref count, pos - 1);
                        Pause();
                        break;
                    case "5":
                        ShowRentStatistics(ids, addresses, prices, areas, count);
                        Pause();
                        break;
                    case "6": ShowAbout(); Pause(); break;
                    case "7": RunRentTabulation(); Pause(); break;
                    case "8": ShowDistrictsRoomsTable(); Pause(); break;
                    case "0": running = false; Console.WriteLine("Роботу завершено."); break;
                    default: Console.WriteLine("Помилка: немає такого пункту меню."); Pause(); break;
                }
            }
        }

        static void ShowMenu()
        {
            Console.WriteLine("=== Оренда житла ===");
            Console.WriteLine("1 — показати всі оголошення");
            Console.WriteLine("2 — додати оголошення");
            Console.WriteLine("3 — заповнити тестовими оголошеннями");
            Console.WriteLine("4 — видалити оголошення за порядковим номером");
            Console.WriteLine("5 — статистика оголошень (найдорожче та середнє)");
            Console.WriteLine("6 — довідка про програму та сутність");
            Console.WriteLine("7 — розрахунок вартості оренди за площею (табулювання)");
            Console.WriteLine("8 — звіт за районами та кімнатами (таблиця на два входи)");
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
                if (int.TryParse(Console.ReadLine(), out int val) && val >= min && val <= max) return val;
                Console.WriteLine($"Потрібне ціле число від {min} до {max}.");
            }
        }

        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                if (double.TryParse(Console.ReadLine(), out double val) && val >= min && val <= max) return val;
                Console.WriteLine($"Потрібне число від {min} до {max}.");
            }
        }

        static string ReadText(string prompt, int minLen = 2)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? "").Trim();
                if (input.Length >= minLen) return input;
                Console.WriteLine($"Рядок не може бути порожнім (мінімум {minLen} символи).");
            }
        }

        static DateTime ReadDate(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? "").Trim();
                if (DateTime.TryParseExact(input, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dt) && dt <= DateTime.Today)
                    return dt;
                Console.WriteLine("Потрібна коректна дата у форматі дд.мм.рррр (не в майбутньому).");
            }
        }

        static bool ReadBool(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? "").Trim().ToLower();
                if (input == "так") return true;
                if (input == "ні") return false;
                Console.WriteLine("Введіть «так» або «ні».");
            }
        }

        static void AddListing(int[] ids, string[] addresses, int[] rooms, double[] areas, int[] floors,
            double[] prices, DateTime[] dates, bool[] rented, int[] districts,
            ref int count, ref int nextId, int capacity)
        {
            if (count == capacity)
            {
                Console.WriteLine("Сховище заповнене, видаліть щось зайве.");
                return;
            }

            Console.WriteLine("=== Додавання нового оголошення ===");
            string address = ReadText("Адреса (вулиця, будинок): ");
            int roomCount = ReadInt("Кількість кімнат (1–10): ", 1, 10);
            double area = ReadDouble("Площа, кв. м (10–1000): ", 10, 1000);
            int floor = ReadInt("Поверх (1–50): ", 1, 50);
            double price = ReadDouble("Ціна за місяць, грн (0–1000000): ", 0, 1000000);
            DateTime pubDate = ReadDate("Дата публікації (дд.мм.рррр): ");
            bool isRentedFlag = ReadBool("Чи здано житло (так/ні): ");
            int districtId = ReadInt("Код району з довідника (1–10): ", 1, 10);

            ids[count] = nextId++;
            addresses[count] = address;
            rooms[count] = roomCount;
            areas[count] = area;
            floors[count] = floor;
            prices[count] = price;
            dates[count] = pubDate;
            rented[count] = isRentedFlag;
            districts[count] = districtId;
            count++;

            Console.WriteLine($"\nДодано оголошення №{ids[count - 1]}.");
        }

        static void SeedListings(int[] ids, string[] addresses, int[] rooms, double[] areas, int[] floors,
            double[] prices, DateTime[] dates, bool[] rented, int[] districts,
            ref int count, ref int nextId, int capacity)
        {
            if (count + 6 > capacity)
            {
                Console.WriteLine("Недостатньо місця для тестових записів.");
                return;
            }

            string[] sampleAddr = { "вул. Корзо, 14", "пр. Свободи, 28", "вул. Минайська, 19", "вул. Заньковецької, 7", "вул. Собранецька, 45", "вул. Капушанська, 88" };
            int[] sampleRooms = { 2, 1, 3, 2, 1, 2 };
            double[] sampleAreas = { 54.0, 38.5, 76.0, 60.0, 41.0, 49.5 };
            int[] sampleFloors = { 3, 5, 4, 2, 6, 1 };
            double[] samplePrices = { 16500, 11500, 21000, 15000, 12800, 13200 };
            bool[] sampleRented = { false, true, false, false, true, false };
            int[] sampleDist = { 1, 2, 2, 3, 1, 3 };

            for (int i = 0; i < 6; i++)
            {
                ids[count] = nextId++;
                addresses[count] = sampleAddr[i];
                rooms[count] = sampleRooms[i];
                areas[count] = sampleAreas[i];
                floors[count] = sampleFloors[i];
                prices[count] = samplePrices[i];
                dates[count] = new DateTime(2026, 11, 10 + i * 4);
                rented[count] = sampleRented[i];
                districts[count] = sampleDist[i];
                count++;
            }
            Console.WriteLine($"Додано 6 тестових оголошень. Усього записів: {count}.");
        }

        static void RemoveListingAt(int[] ids, string[] addresses, int[] rooms, double[] areas, int[] floors,
            double[] prices, DateTime[] dates, bool[] rented, int[] districts,
            ref int count, int index)
        {
            if (index < 0 || index >= count)
            {
                Console.WriteLine("Помилка: запису з таким номером не існує.");
                return;
            }

            int removedId = ids[index];
            for (int i = index; i < count - 1; i++)
            {
                ids[i] = ids[i + 1];
                addresses[i] = addresses[i + 1];
                rooms[i] = rooms[i + 1];
                areas[i] = areas[i + 1];
                floors[i] = floors[i + 1];
                prices[i] = prices[i + 1];
                dates[i] = dates[i + 1];
                rented[i] = rented[i + 1];
                districts[i] = districts[i + 1];
            }
            count--;
            Console.WriteLine($"Оголошення №{removedId} видалено. Залишилось записів: {count}.");
        }
        static double CalculateAveragePricePerSqm(double[] priceArr, double[] areaArr, int itemCount)
        {
            if (itemCount <= 0) return 0;
            double totalPricePerSqm = 0;
            int valid = 0;
            for (int i = 0; i < itemCount; i++)
            {
                if (areaArr[i] > 0)
                {
                    totalPricePerSqm += priceArr[i] / areaArr[i];
                    valid++;
                }
            }
            return valid > 0 ? totalPricePerSqm / valid : 0;
        }
        static void ShowAllListings(int[] ids, string[] addresses, int[] rooms, double[] areas, int[] floors,
        double[] prices, DateTime[] dates, bool[] rented, int[] districts, int count)
        {
            Console.WriteLine("=== Список усіх оголошень ===");
            if (count == 0)
            {
                Console.WriteLine("Записів поки немає.");
                return;
            }
            Console.WriteLine($"{"№",4} {"Адреса",-24} {"Кімн",5} {"Площа",7} {"Пов",4} {"Ціна, грн",11} {"Дата",12} {"Здано",7} {"Район",6}");
            Console.WriteLine(new string('-', 88));
            for (int i = 0; i < count; i++)
            {
                string mark = rented[i] ? "так" : "ні";
                Console.WriteLine($"{ids[i],4} {addresses[i],-24} {rooms[i],5} {areas[i],7:F1} {floors[i],4} {prices[i],11:F2} {dates[i],12:dd.MM.yyyy} {mark,7} {districts[i],6}");
            }
            Console.WriteLine(new string('-', 88));
            double avgSqmPrice = CalculateAveragePricePerSqm(prices, areas, count);
            Console.WriteLine($"Записів: {count}.");
            Console.WriteLine($"Середня ціна за квадратний метр: {avgSqmPrice:F2} грн/м².");
        }
        static void FindMaxListing(double[] prices, int count, out double maxPrice, out int maxIndex)
        {
            if (count <= 0) { maxPrice = 0; maxIndex = -1; return; }
            maxPrice = prices[0];
            maxIndex = 0;
            for (int i = 1; i < count; i++)
                if (prices[i] > maxPrice) { maxPrice = prices[i]; maxIndex = i; }
        }
        static void ShowRentStatistics(int[] ids, string[] addresses, double[] prices, double[] areas, int count)
        {
            Console.WriteLine("=== Статистика оголошень ===");
            if (count == 0) { Console.WriteLine("Записів поки немає."); return; }
            FindMaxListing(prices, count, out double maxPrice, out int maxIdx);
            double avgSqm = CalculateAveragePricePerSqm(prices, areas, count);
            Console.WriteLine($"Усього оголошень: {count}");
            Console.WriteLine($"Середня ціна за квадратний метр: {avgSqm:F2} грн/м²");
            Console.WriteLine($"Найдорожче житло: №{ids[maxIdx]} ({addresses[maxIdx]}) — {maxPrice:F2} грн/міс.");
        }
        static void ShowAbout()
        {
            Console.WriteLine("=== Довідка про застосунок ===");
            Console.WriteLine("Тема №27: Оренда житла\nСутності: Користувач, Оголошення (головна), Район (довідник).");
            Console.WriteLine("Поля головної сутності (9): код (int), адреса (string), кімнати (int), площа (double), поверх (int), ціна (double), дата (DateTime), здано (bool), код району (int).");
        }
        static void RunRentTabulation()
        {
            double fromArea = ReadDouble("Початкова площа (10–500 м²): ", 10, 500);
            double toArea = ReadDouble($"Кінцева площа ({fromArea}–1000 м²): ", fromArea, 1000);
            double step = ReadDouble("Крок площі (0,5–100 м²): ", 0.5, 100);
            Console.WriteLine($"\n{"Площа, м²",12}{"Оренда, грн",16}{"Разом з утрим.",18}\n" + new string('-', 46));
            for (double a = fromArea; a <= toArea + 1e-9; a += step)
                Console.WriteLine($"{a,12:F1}{a * 280,16:F2}{a * 280 + 15 * Math.Sqrt(a),18:F2}");
        }
        static void ShowDistrictsRoomsTable()
        {
            int districts = ReadInt("Кількість районів (1–20): ", 1, 20);
            int roomTypes = ReadInt("Максимальна кількість кімнат (1–10): ", 1, 10);
            int[] colTotals = new int[roomTypes];
            int grandTotal = 0;
            Console.Write($"\n{"Район / Кімнати",-18}");
            for (int r = 1; r <= roomTypes; r++) Console.Write($"{r + "-кімн.",10}");
            Console.WriteLine($"{"Разом",12}\n" + new string('-', 18 + roomTypes * 10 + 12));
            for (int d = 1; d <= districts; d++)
            {
                Console.Write($"{"Район №" + d,-18}");
                int rowSum = 0;
                for (int r = 1; r <= roomTypes; r++)
                {
                    int val = (d * 2 + r) % 7 + 1;
                    rowSum += val; colTotals[r - 1] += val;
                    Console.Write($"{val,10}");
                }
                grandTotal += rowSum;
                Console.WriteLine($"{rowSum,12}");
            }
            Console.WriteLine(new string('-', 18 + roomTypes * 10 + 12));
            Console.Write($"{"Разом",-18}");
            for (int r = 0; r < roomTypes; r++) Console.Write($"{colTotals[r],10}");
            Console.WriteLine($"{grandTotal,12}");
        }
    }
}