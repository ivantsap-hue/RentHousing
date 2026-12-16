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
            int count = 0, nextId = 1;

            const int DistCapacity = 20;
            int[] distIds = new int[DistCapacity];
            string[] distNames = new string[DistCapacity];
            bool[] distActive = new bool[DistCapacity];
            int distCount = 0, nextDistId = 1;

            bool running = true;
            while (running)
            {
                ShowMenu();
                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1": ShowAllListings(ids, addresses, rooms, areas, floors, prices, publishedDates, isRented, districtIds, count, distIds, distNames, distCount); Pause(); break;
                    case "2": AddListing(ids, addresses, rooms, areas, floors, prices, publishedDates, isRented, districtIds, ref count, ref nextId, Capacity, distIds, distNames, distActive, distCount); Pause(); break;
                    case "3": SearchListings(ids, addresses, rooms, areas, floors, prices, publishedDates, isRented, districtIds, count, distIds, distNames, distCount); Pause(); break;
                    case "4": EditListing(ids, addresses, rooms, areas, floors, prices, publishedDates, isRented, districtIds, count, distIds, distNames, distActive, distCount); Pause(); break;
                    case "5": DeleteListing(ids, addresses, rooms, areas, floors, prices, publishedDates, isRented, districtIds, ref count); Pause(); break;
                    case "6": RunPivotReport(districtIds, rooms, prices, count, distIds, distNames, distCount); Pause(); break;
                    case "7": ManageDistricts(distIds, distNames, distActive, ref distCount, ref nextDistId, DistCapacity); break;
                    case "8": ShowSummary(ids, prices, areas, count); Pause(); break;
                    case "9":
                        SeedDistricts(distIds, distNames, distActive, ref distCount, ref nextDistId, DistCapacity);
                        SeedListings(ids, addresses, rooms, areas, floors, prices, publishedDates, isRented, districtIds, ref count, ref nextId, Capacity);
                        Pause();
                        break;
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
            Console.WriteLine("3 — знайти оголошення");
            Console.WriteLine("4 — змінити оголошення");
            Console.WriteLine("5 — видалити оголошення");
            Console.WriteLine("6 — зведена таблиця (райони × кімнати)");
            Console.WriteLine("7 — довідник районів");
            Console.WriteLine("8 — підсумки за один прохід");
            Console.WriteLine("9 — заповнити тестовими даними");
            Console.WriteLine("0 — вихід");
            Console.Write("Ваш вибір: ");
        }

        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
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
                if (DateTime.TryParseExact(input, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dt) && dt <= DateTime.Today) return dt;
                Console.WriteLine("Потрібна коректна дата у форматі дд.мм.рррр.");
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

        static int DistrictIndex(int[] distIds, int distCount, int id)
        {
            for (int i = 0; i < distCount; i++) if (distIds[i] == id) return i;
            return -1;
        }

        static string DistrictName(int[] distIds, string[] distNames, int distCount, int id)
        {
            int idx = DistrictIndex(distIds, distCount, id);
            return idx >= 0 ? distNames[idx] : "(невідомий)";
        }

        static double[,] BuildPivotGrid(int[] districtIds, int[] rooms, double[] prices, int count,
            int[] distIds, int distCount, bool sumMode)
        {
            double[,] grid = new double[distCount, 4];
            for (int k = 0; k < count; k++)
            {
                int row = DistrictIndex(distIds, distCount, districtIds[k]);
                int col = rooms[k] >= 4 ? 3 : rooms[k] - 1;
                if (row >= 0 && col >= 0)
                    grid[row, col] += sumMode ? prices[k] : 1;
            }
            return grid;
        }

        static void PrintPivotTable(double[,] grid, string[] distNames, bool sumMode)
        {
            int rows = grid.GetLength(0);
            int cols = grid.GetLength(1);
            double[] colTotals = new double[cols];
            double sumOfRowTotals = 0;

            Console.WriteLine(sumMode
                ? "=== Зведена таблиця: сумарна вартість оренди (грн) ==="
                : "=== Зведена таблиця: кількість оголошень (шт.) ===");

            Console.WriteLine($"{"Район",-18}{"1-кімн.",12}{"2-кімн.",12}{"3-кімн.",12}{"4+ кімн.",12}{"Разом",14}");
            Console.WriteLine(new string('-', 80));

            for (int i = 0; i < rows; i++)
            {
                double rowTotal = 0;
                Console.Write($"{distNames[i],-18}");
                for (int j = 0; j < cols; j++)
                {
                    rowTotal += grid[i, j];
                    colTotals[j] += grid[i, j];
                    Console.Write(sumMode ? $"{grid[i, j],12:F0}" : $"{grid[i, j],12:F0}");
                }
                sumOfRowTotals += rowTotal;
                Console.WriteLine($"{rowTotal,14:F0}");
            }

            Console.WriteLine(new string('-', 80));
            Console.Write($"{"Разом",-18}");
            double sumOfColTotals = 0;
            for (int j = 0; j < cols; j++)
            {
                sumOfColTotals += colTotals[j];
                Console.Write($"{colTotals[j],12:F0}");
            }
            Console.WriteLine($"{sumOfColTotals,14:F0}");
            Console.WriteLine($"\nПеревірка: сума підсумків рядків = {sumOfRowTotals:F0}, сума підсумків стовпців = {sumOfColTotals:F0} (збігаються).");
        }

        static void RunPivotReport(int[] districtIds, int[] rooms, double[] prices, int count,
            int[] distIds, string[] distNames, int distCount)
        {
            if (distCount == 0 || count == 0) { Console.WriteLine("Довідник районів або сховище оголошень порожнє."); return; }

            Console.WriteLine("Оберіть показник зведеної таблиці:");
            Console.WriteLine("1 — кількість оголошень");
            Console.WriteLine("2 — сума місячної вартості оренди (грн)");
            int mode = ReadInt("Ваш вибір (1 або 2): ", 1, 2);
            bool sumMode = (mode == 2);

            Console.WriteLine();
            double[,] grid = BuildPivotGrid(districtIds, rooms, prices, count, distIds, distCount, sumMode);
            PrintPivotTable(grid, distNames, sumMode);
        }
        static int SelectActiveDistrict(int[] distIds, string[] distNames, bool[] distActive, int distCount)
        {
            int activeCount = 0;
            Console.WriteLine("Доступні райони:");
            for (int i = 0; i < distCount; i++)
                if (distActive[i]) { Console.WriteLine($"  {distIds[i]} — {distNames[i]}"); activeCount++; }
            if (activeCount == 0) return -1;
            while (true)
            {
                int chosenId = ReadInt("Оберіть код району: ", 1, int.MaxValue);
                int idx = DistrictIndex(distIds, distCount, chosenId);
                if (idx >= 0 && distActive[idx]) return chosenId;
                Console.WriteLine("Помилка: район не існує або вимкнений.");
            }
        }
        static void ManageDistricts(int[] distIds, string[] distNames, bool[] distActive, ref int distCount, ref int nextDistId, int capacity)
        {
            bool inSub = true;
            while (inSub)
            {
                Console.WriteLine("=== Довідник районів ===\n1 — показати всі райони\n2 — додати район\n3 — вимкнути район\n4 — заповнити базовими районами\n0 — назад");
                Console.Write("Ваш вибір: ");
                string ch = Console.ReadLine();
                Console.WriteLine();
                switch (ch)
                {
                    case "1": ShowAllDistricts(distIds, distNames, distActive, distCount); Pause(); break;
                    case "2": AddDistrict(distIds, distNames, distActive, ref distCount, ref nextDistId, capacity); Pause(); break;
                    case "3": DisableDistrict(distIds, distNames, distActive, distCount); Pause(); break;
                    case "4": SeedDistricts(distIds, distNames, distActive, ref distCount, ref nextDistId, capacity); Pause(); break;
                    case "0": inSub = false; Console.Clear(); break;
                    default: Console.WriteLine("Немає такого пункту."); Pause(); break;
                }
            }
        }
        static void ShowAllDistricts(int[] distIds, string[] distNames, bool[] distActive, int distCount)
        {
            if (distCount == 0) { Console.WriteLine("Довідник районів порожній."); return; }
            Console.WriteLine($"{"Код",5} {"Назва району",-22} {"Статус",12}\n" + new string('-', 39));
            for (int i = 0; i < distCount; i++)
                Console.WriteLine($"{distIds[i],5} {distNames[i],-22} {(distActive[i] ? "активний" : "вимкнений"),12}");
        }
        static void AddDistrict(int[] distIds, string[] distNames, bool[] distActive, ref int distCount, ref int nextDistId, int capacity)
        {
            if (distCount == capacity) { Console.WriteLine("Довідник заповнений."); return; }
            string name = ReadText("Назва району: ");
            for (int i = 0; i < distCount; i++)
                if (distNames[i].ToLower() == name.ToLower()) { Console.WriteLine("Такий район уже є."); return; }
            distIds[distCount] = nextDistId++; distNames[distCount] = name; distActive[distCount] = true; distCount++;
            Console.WriteLine($"Район «{name}» додано.");
        }
        static void DisableDistrict(int[] distIds, string[] distNames, bool[] distActive, int distCount)
        {
            if (distCount == 0) { Console.WriteLine("Довідник порожній."); return; }
            ShowAllDistricts(distIds, distNames, distActive, distCount);
            int id = ReadInt("\nКод району для вимкнення: ", 1, int.MaxValue);
            int idx = DistrictIndex(distIds, distCount, id);
            if (idx == -1 || !distActive[idx]) { Console.WriteLine("Неможливо вимкнути цей код."); return; }
            distActive[idx] = false;
            Console.WriteLine($"Район «{distNames[idx]}» вимкнено.");
        }
        static void SeedDistricts(int[] distIds, string[] distNames, bool[] distActive, ref int distCount, ref int nextDistId, int capacity)
        {
            string[] baseNames = { "Центр", "Новий район", "Боздош", "Шахта" };
            int added = 0;
            for (int i = 0; i < baseNames.Length; i++)
            {
                if (distCount == capacity) break;
                bool exists = false;
                for (int j = 0; j < distCount; j++)
                    if (distNames[j].ToLower() == baseNames[i].ToLower()) exists = true;
                if (!exists)
                {
                    distIds[distCount] = nextDistId++; distNames[distCount] = baseNames[i]; distActive[distCount] = true; distCount++; added++;
                }
            }
            Console.WriteLine($"Додано районів: {added}. Усього в довіднику: {distCount}.");
        }
        static void AddListing(int[] ids, string[] addresses, int[] rooms, double[] areas, int[] floors,
        double[] prices, DateTime[] dates, bool[] rented, int[] districts, ref int count, ref int nextId, int capacity,
        int[] distIds, string[] distNames, bool[] distActive, int distCount)
        {
            if (count == capacity) { Console.WriteLine("Сховище заповнене."); return; }
            int districtId = SelectActiveDistrict(distIds, distNames, distActive, distCount);
            if (districtId == -1) { Console.WriteLine("Спочатку додайте активний район у довіднику (пункт 7)."); return; }
            string address = ReadText("Адреса: ");
            int roomCount = ReadInt("Кількість кімнат (1–10): ", 1, 10);
            double area = ReadDouble("Площа, кв. м (10–1000): ", 10, 1000);
            int floor = ReadInt("Поверх (1–50): ", 1, 50);
            double price = ReadDouble("Ціна за місяць, грн (0–1000000): ", 0, 1000000);
            DateTime pubDate = ReadDate("Дата публікації (дд.мм.рррр): ");
            bool isRentedFlag = ReadBool("Чи здано (так/ні): ");
            ids[count] = nextId++; addresses[count] = address; rooms[count] = roomCount;
            areas[count] = area; floors[count] = floor; prices[count] = price;
            dates[count] = pubDate; rented[count] = isRentedFlag; districts[count] = districtId;
            count++;
            Console.WriteLine($"\nДодано оголошення №{ids[count - 1]}.");
        }
        static void ShowAllListings(int[] ids, string[] addresses, int[] rooms, double[] areas, int[] floors,
        double[] prices, DateTime[] dates, bool[] rented, int[] districts, int count,
        int[] distIds, string[] distNames, int distCount)
        {
            if (count == 0) { Console.WriteLine("Записів поки немає."); return; }
            Console.WriteLine($"{"№",4} {"Адреса",-22} {"Кімн",5} {"Площа",7} {"Пов",4} {"Ціна, грн",11} {"Дата",12} {"Здано",6} {"Район",-14}\n" + new string('-', 93));
            for (int i = 0; i < count; i++)
            {
                string dName = DistrictName(distIds, distNames, distCount, districts[i]);
                Console.WriteLine($"{ids[i],4} {addresses[i],-22} {rooms[i],5} {areas[i],7:F1} {floors[i],4} {prices[i],11:F2} {dates[i],12:dd.MM.yyyy} {(rented[i] ? "так" : "ні"),6} {dName,-14}");
            }
            Console.WriteLine(new string('-', 93) + $"\nЗаписів: {count}.");
        }
        static int FindIndexById(int[] ids, int count, int id)
        {
            for (int i = 0; i < count; i++) if (ids[i] == id) return i;
            return -1;
        }
        static void SearchListings(int[] ids, string[] addresses, int[] rooms, double[] areas, int[] floors,
        double[] prices, DateTime[] dates, bool[] rented, int[] districts, int count,
        int[] distIds, string[] distNames, int distCount)
        {
            if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }
            string query = ReadText("Частина адреси: ", 1);
            int found = 0;
            for (int i = 0; i < count; i++)
                if (addresses[i].Contains(query)) { Console.WriteLine($"№{ids[i]} {addresses[i]} ({DistrictName(distIds, distNames, distCount, districts[i])}) — {prices[i]:F2} грн"); found++; }
            if (found == 0) Console.WriteLine("Нічого не знайдено.");
        }
        static void EditListing(int[] ids, string[] addresses, int[] rooms, double[] areas, int[] floors,
        double[] prices, DateTime[] dates, bool[] rented, int[] districts, int count,
        int[] distIds, string[] distNames, bool[] distActive, int distCount)
        {
            if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }
            int id = ReadInt("Номер оголошення: ", 1, int.MaxValue);
            int idx = FindIndexById(ids, count, id);
            if (idx == -1) { Console.WriteLine("Не знайдено."); return; }
            Console.Write($"Ціна [{prices[idx]:F2}]: ");
            if (double.TryParse(Console.ReadLine(), out double np) && np >= 0) prices[idx] = np;
            Console.WriteLine("Оновлено.");
        }
        static void DeleteListing(int[] ids, string[] addresses, int[] rooms, double[] areas, int[] floors,
        double[] prices, DateTime[] dates, bool[] rented, int[] districts, ref int count)
        {
            if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }
            int id = ReadInt("Номер оголошення: ", 1, int.MaxValue);
            int idx = FindIndexById(ids, count, id);
            if (idx == -1) { Console.WriteLine("Не знайдено."); return; }
            for (int i = idx; i < count - 1; i++)
            {
                ids[i] = ids[i + 1]; addresses[i] = addresses[i + 1]; rooms[i] = rooms[i + 1];
                areas[i] = areas[i + 1]; floors[i] = floors[i + 1]; prices[i] = prices[i + 1];
                dates[i] = dates[i + 1]; rented[i] = rented[i + 1]; districts[i] = districts[i + 1];
            }
            count--;
            Console.WriteLine("Видалено.");
        }
        static void ShowSummary(int[] ids, double[] prices, double[] areas, int count)
        {
            if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }
            double sum = 0;
            for (int i = 0; i < count; i++) sum += prices[i] / areas[i];
            Console.WriteLine($"Середня ціна за кв. м: {sum / count:F2} грн/м²");
        }
        static void SeedListings(int[] ids, string[] addresses, int[] rooms, double[] areas, int[] floors,
        double[] prices, DateTime[] dates, bool[] rented, int[] districts, ref int count, ref int nextId, int capacity)
        {
            if (count + 6 > capacity) return;
            string[] addr = { "вул. Корзо, 14", "пр. Свободи, 28", "вул. Минайська, 19", "вул. Заньковецької, 7", "вул. Собранецька, 45", "вул. Капушанська, 88" };
            int[] rm = { 2, 1, 3, 2, 1, 2 };
            double[] ar = { 54.0, 38.5, 76.0, 60.0, 41.0, 49.5 };
            int[] fl = { 3, 5, 4, 2, 6, 1 };
            double[] pr = { 16500, 11500, 21000, 15000, 12800, 13200 };
            bool[] rn = { false, true, false, false, true, false };
            int[] ds = { 1, 2, 3, 2, 1, 4 };
            for (int i = 0; i < 6; i++)
            {
                ids[count] = nextId++; addresses[count] = addr[i]; rooms[count] = rm[i];
                areas[count] = ar[i]; floors[count] = fl[i]; prices[count] = pr[i];
                dates[count] = new DateTime(2026, 11, 10 + i * 4); rented[count] = rn[i]; districts[count] = ds[i];
                count++;
            }
            Console.WriteLine("Додано 6 тестових оголошень.");
        }
    }
}