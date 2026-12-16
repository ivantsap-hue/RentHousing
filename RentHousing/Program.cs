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
                    case "1": ShowAllListings(ids, addresses, rooms, areas, floors, prices, publishedDates, isRented, districtIds, count); Pause(); break;
                    case "2": AddListing(ids, addresses, rooms, areas, floors, prices, publishedDates, isRented, districtIds, ref count, ref nextId, Capacity); Pause(); break;
                    case "3": SearchListings(ids, addresses, rooms, areas, floors, prices, publishedDates, isRented, districtIds, count); Pause(); break;
                    case "4": EditListing(ids, addresses, rooms, areas, floors, prices, publishedDates, isRented, districtIds, count); Pause(); break;
                    case "5": DeleteListing(ids, addresses, rooms, areas, floors, prices, publishedDates, isRented, districtIds, ref count); Pause(); break;
                    case "6": ShowSummary(ids, prices, areas, count); Pause(); break;
                    case "7": SeedListings(ids, addresses, rooms, areas, floors, prices, publishedDates, isRented, districtIds, ref count, ref nextId, Capacity); Pause(); break;
                    case "8": ShowAbout(); Pause(); break;
                    case "0": running = false; Console.WriteLine("Роботу завершено."); break;
                    default: Console.WriteLine("Помилка: немає такого пункту меню."); Pause(); break;
                }
            }
        }

        static void ShowMenu()
        {
            Console.WriteLine("=== Оренда житла (CRUD) ===");
            Console.WriteLine("1 — показати всі оголошення");
            Console.WriteLine("2 — додати оголошення");
            Console.WriteLine("3 — знайти оголошення (за адресою або ціною)");
            Console.WriteLine("4 — змінити оголошення за номером");
            Console.WriteLine("5 — видалити оголошення за номером");
            Console.WriteLine("6 — підсумки за один прохід");
            Console.WriteLine("7 — заповнити тестовими оголошеннями");
            Console.WriteLine("8 — довідка про програму та сутність");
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

        static int FindIndexById(int[] ids, int count, int id)
        {
            for (int i = 0; i < count; i++)
                if (ids[i] == id) return i;
            return -1;
        }

        static void CalculateSinglePassSummary(int[] ids, double[] prices, double[] areas, int count,
            out double avgPricePerSqm, out double maxPrice, out int maxId, out double minPrice, out int minId, out double avgPrice)
        {
            if (count <= 0)
            {
                avgPricePerSqm = 0; maxPrice = 0; maxId = -1; minPrice = 0; minId = -1; avgPrice = 0;
                return;
            }

            double sumPrices = prices[0];
            double sumSqmPrices = areas[0] > 0 ? prices[0] / areas[0] : 0;
            maxPrice = prices[0]; maxId = ids[0];
            minPrice = prices[0]; minId = ids[0];

            for (int i = 1; i < count; i++)
            {
                sumPrices += prices[i];
                if (areas[i] > 0) sumSqmPrices += prices[i] / areas[i];
                if (prices[i] > maxPrice) { maxPrice = prices[i]; maxId = ids[i]; }
                if (prices[i] < minPrice) { minPrice = prices[i]; minId = ids[i]; }
            }

            avgPrice = sumPrices / count;
            avgPricePerSqm = sumSqmPrices / count;
        }

        static void ShowSummary(int[] ids, double[] prices, double[] areas, int count)
        {
            Console.WriteLine("=== Підсумки за всіма оголошеннями ===");
            if (count == 0) { Console.WriteLine("Сховище порожнє. Немає даних для підрахунку підсумків."); return; }

            CalculateSinglePassSummary(ids, prices, areas, count,
                out double avgSqm, out double maxPr, out int maxId, out double minPr, out int minId, out double avgPr);

            Console.WriteLine($"Кількість записів: {count}");
            Console.WriteLine($"Середня ціна за квадратний метр: {avgSqm:F2} грн/м²");
            Console.WriteLine($"Найбільша ціна оренди: {maxPr:F2} грн (оголошення №{maxId})");
            Console.WriteLine($"Найменша ціна оренди: {minPr:F2} грн (оголошення №{minId})");
            Console.WriteLine($"Середня місячна ціна оренди: {avgPr:F2} грн");
        }

        static void DeleteListing(int[] ids, string[] addresses, int[] rooms, double[] areas, int[] floors,
            double[] prices, DateTime[] dates, bool[] rented, int[] districts, ref int count)
        {
            if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }
            int id = ReadInt("Введіть номер (код) оголошення для видалення: ", 1, int.MaxValue);
            int idx = FindIndexById(ids, count, id);
            if (idx == -1) { Console.WriteLine($"Оголошення №{id} немає."); return; }

            Console.Write($"Справді видалити оголошення №{id} ({addresses[idx]})? (так/ні): ");
            if ((Console.ReadLine() ?? "").Trim().ToLower() != "так") { Console.WriteLine("Видалення скасовано."); return; }

            for (int i = idx; i < count - 1; i++)
            {
                ids[i] = ids[i + 1]; addresses[i] = addresses[i + 1]; rooms[i] = rooms[i + 1];
                areas[i] = areas[i + 1]; floors[i] = floors[i + 1]; prices[i] = prices[i + 1];
                dates[i] = dates[i + 1]; rented[i] = rented[i + 1]; districts[i] = districts[i + 1];
            }
            count--;
            Console.WriteLine($"Оголошення №{id} видалено. Лишилося записів: {count}.");
        }

        static void EditListing(int[] ids, string[] addresses, int[] rooms, double[] areas, int[] floors,
            double[] prices, DateTime[] dates, bool[] rented, int[] districts, int count)
        {
            if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }
            int id = ReadInt("Введіть номер (код) оголошення для зміни: ", 1, int.MaxValue);
            int idx = FindIndexById(ids, count, id);
            if (idx == -1) { Console.WriteLine($"Оголошення №{id} не знайдено."); return; }
            Console.WriteLine($"\nРедагування оголошення №{ids[idx]} (порожній Enter залишає без змін):");
            Console.Write($"Адреса [{addresses[idx]}]: ");
            string sAddr = (Console.ReadLine() ?? "").Trim();
            if (sAddr.Length >= 2) addresses[idx] = sAddr;
            Console.Write($"Кількість кімнат [{rooms[idx]}]: ");
            if (int.TryParse(Console.ReadLine(), out int newRooms) && newRooms >= 1 && newRooms <= 10) rooms[idx] = newRooms;
            Console.Write($"Площа, кв. м [{areas[idx]:F1}]: ");
            if (double.TryParse(Console.ReadLine(), out double newArea) && newArea >= 10 && newArea <= 1000) areas[idx] = newArea;
            Console.Write($"Поверх [{floors[idx]}]: ");
            if (int.TryParse(Console.ReadLine(), out int newFloor) && newFloor >= 1 && newFloor <= 50) floors[idx] = newFloor;
            Console.Write($"Ціна за місяць, грн [{prices[idx]:F2}]: ");
            if (double.TryParse(Console.ReadLine(), out double newPrice) && newPrice >= 0 && newPrice <= 1000000) prices[idx] = newPrice;
            string curRented = rented[idx] ? "так" : "ні";
            Console.Write($"Чи здано (так/ні) [{curRented}]: ");
            string sRent = (Console.ReadLine() ?? "").Trim().ToLower();
            if (sRent == "так") rented[idx] = true; else if (sRent == "ні") rented[idx] = false;
            Console.Write($"Код району [{districts[idx]}]: ");
            if (int.TryParse(Console.ReadLine(), out int newDist) && newDist >= 1 && newDist <= 10) districts[idx] = newDist;
            Console.WriteLine($"\nОголошення №{ids[idx]} оновлено.");
        }
        static void PrintTableHeader()
        {
            Console.WriteLine($"{"№",4} {"Адреса",-24} {"Кімн",5} {"Площа",7} {"Пов",4} {"Ціна, грн",11} {"Дата",12} {"Здано",7} {"Район",6}");
            Console.WriteLine(new string('-', 88));
        }
        static void PrintRow(int i, int[] ids, string[] addresses, int[] rooms, double[] areas, int[] floors,
        double[] prices, DateTime[] dates, bool[] rented, int[] districts)
        {
            string mark = rented[i] ? "так" : "ні";
            Console.WriteLine($"{ids[i],4} {addresses[i],-24} {rooms[i],5} {areas[i],7:F1} {floors[i],4} {prices[i],11:F2} {dates[i],12:dd.MM.yyyy} {mark,7} {districts[i],6}");
        }
        static void SearchListings(int[] ids, string[] addresses, int[] rooms, double[] areas, int[] floors,
        double[] prices, DateTime[] dates, bool[] rented, int[] districts, int count)
        {
            if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }
            Console.WriteLine("=== Пошук оголошень ===\n1 — за частиною адреси\n2 — за діапазоном місячної ціни");
            int mode = ReadInt("Оберіть режим (1 або 2): ", 1, 2);
            int found = 0;
            if (mode == 1)
            {
                string query = ReadText("Частина адреси: ", 1);
                for (int i = 0; i < count; i++)
                    if (addresses[i].Contains(query)) { if (found == 0) PrintTableHeader(); PrintRow(i, ids, addresses, rooms, areas, floors, prices, dates, rented, districts); found++; }
            }
            else
            {
                double from = ReadDouble("Мінімальна ціна (грн): ", 0, 1000000);
                double to = ReadDouble("Максимальна ціна (грн): ", 0, 1000000);
                if (from > to) { Console.WriteLine("Помилка: нижня межа більша за верхню."); return; }
                for (int i = 0; i < count; i++)
                    if (prices[i] >= from && prices[i] <= to)
                    {
                        if (found == 0) PrintTableHeader
                    (); PrintRow(i, ids, addresses, rooms, areas, floors, prices, dates, rented, districts); found++;
                    }
            }
            Console.WriteLine(found == 0 ? "За вашим запитом нічого не знайдено." : new string('-', 88) + $"\nЗнайдено записів: {found}.");
        }
        static void AddListing(int[] ids, string[] addresses, int[] rooms, double[] areas, int[] floors,
        double[] prices, DateTime[] dates, bool[] rented, int[] districts, ref int count, ref int nextId, int capacity)
        {
            if (count == capacity) { Console.WriteLine("Сховище заповнене."); return; }
            string address = ReadText("Адреса: ");
            int roomCount = ReadInt("Кількість кімнат (1–10): ", 1, 10);
            double area = ReadDouble("Площа, кв. м (10–1000): ", 10, 1000);
            int floor = ReadInt("Поверх (1–50): ", 1, 50);
            double price = ReadDouble("Ціна за місяць, грн (0–1000000): ", 0, 1000000);
            DateTime pubDate = ReadDate("Дата публікації (дд.мм.рррр): ");
            bool isRentedFlag = ReadBool("Чи здано (так/ні): ");
            int districtId = ReadInt("Код району (1–10): ", 1, 10);
            ids[count] = nextId++; addresses[count] = address; rooms[count] = roomCount;
            areas[count] = area; floors[count] = floor; prices[count] = price;
            dates[count] = pubDate; rented[count] = isRentedFlag; districts[count] = districtId;
            count++;
            Console.WriteLine($"\nДодано оголошення №{ids[count - 1]}.");
        }
        static void SeedListings(int[] ids, string[] addresses, int[] rooms, double[] areas, int[] floors,
        double[] prices, DateTime[] dates, bool[] rented, int[] districts, ref int count, ref int nextId, int capacity)
        {
            if (count + 6 > capacity) { Console.WriteLine("Недостатньо місця."); return; }
            string[] addr = { "вул. Корзо, 14", "пр. Свободи, 28", "вул. Минайська, 19", "вул. Заньковецької, 7", "вул. Собранецька, 45", "вул. Капушанська, 88" };
            int[] rm = { 2, 1, 3, 2, 1, 2 };
            double[] ar = { 54.0, 38.5, 76.0, 60.0, 41.0, 49.5 };
            int[] fl = { 3, 5, 4, 2, 6, 1 };
            double[] pr = { 16500, 11500, 21000, 15000, 12800, 13200 };
            bool[] rn = { false, true, false, false, true, false };
            int[] ds = { 1, 2, 2, 3, 1, 3 };
            for (int i = 0; i < 6; i++)
            {
                ids[count] = nextId++; addresses[count] = addr[i]; rooms[count] = rm[i];
                areas[count] = ar[i]; floors[count] = fl[i]; prices[count] = pr[i];
                dates[count] = new DateTime(2026, 11, 10 + i * 4); rented[count] = rn[i]; districts[count] = ds[i];
                count++;
            }
            Console.WriteLine($"Додано 6 тестових оголошень. Усього записів: {count}.");
        }
        static void ShowAllListings(int[] ids, string[] addresses, int[] rooms, double[] areas, int[] floors,
        double[] prices, DateTime[] dates, bool[] rented, int[] districts, int count)
        {
            Console.WriteLine("=== Список усіх оголошень ===");
            if (count == 0) { Console.WriteLine("Записів поки немає."); return; }
            PrintTableHeader();
            for (int i = 0; i < count; i++) PrintRow(i, ids, addresses, rooms, areas, floors, prices, dates, rented, districts);
            Console.WriteLine(new string('-', 88) + $"\nЗаписів: {count}.");
        }
        static void ShowAbout()
        {
            Console.WriteLine("=== Довідка про застосунок ===");
            Console.WriteLine("Тема №27: Оренда житла | Сутність: Оголошення (9 полів) | Підсумок: середня ціна за кв. м.");
        }
    }
}