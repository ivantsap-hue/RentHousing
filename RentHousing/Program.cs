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

            const int Cap = 100, DistCap = 20;
            int[] ids = new int[Cap], rooms = new int[Cap], floors = new int[Cap], districtIds = new int[Cap];
            string[] addresses = new string[Cap];
            double[] areas = new double[Cap], prices = new double[Cap];
            DateTime[] dates = new DateTime[Cap];
            bool[] isRented = new bool[Cap];
            int count = 0, nextId = 1;

            int[] distIds = new int[DistCap];
            string[] distNames = new string[DistCap];
            bool[] distActive = new bool[DistCap];
            int distCount = 0, nextDistId = 1;

            bool running = true;
            while (running)
            {
                Console.WriteLine("=== Оренда житла ===\n1 — усі | 2 — додати | 3 — пошук | 4 — змінити | 5 — видалити\n6 — зведена | 7 — довідник | 8 — підсумки | 9 — тест-дані | 0 — вихід");
                Console.Write("Вибір: ");
                string ch = Normalize(Console.ReadLine());
                Console.WriteLine();

                switch (ch)
                {
                    case "1": ShowListings(ids, addresses, rooms, areas, prices, isRented, districtIds, count, distIds, distNames, distCount); Pause(); break;
                    case "2": AddListing(ids, addresses, rooms, areas, floors, prices, dates, isRented, districtIds, ref count, ref nextId, Cap, distIds, distNames, distActive, distCount); Pause(); break;
                    case "3": SearchListings(ids, addresses, prices, districtIds, count, distIds, distNames, distCount); Pause(); break;
                    case "4": EditListing(ids, addresses, prices, count); Pause(); break;
                    case "5": DeleteListing(ids, addresses, rooms, areas, floors, prices, dates, isRented, districtIds, ref count); Pause(); break;
                    case "6": RunPivot(districtIds, rooms, prices, count, distIds, distNames, distCount); Pause(); break;
                    case "7": ManageDistricts(distIds, distNames, distActive, ref distCount, ref nextDistId, DistCap); Pause(); break;
                    case "8": ShowSummary(ids, prices, areas, count); Pause(); break;
                    case "9": SeedAll(ids, addresses, rooms, areas, floors, prices, dates, isRented, districtIds, ref count, ref nextId, Cap, distIds, distNames, distActive, ref distCount, ref nextDistId, DistCap); Pause(); break;
                    case "0": running = false; break;
                    default: Console.WriteLine("Невідомий пункт."); Pause(); break;
                }
            }
        }

        static string Normalize(string s)
        {
            if (s == null) return "";
            string res = s.Trim();
            while (res.Contains("  ")) res = res.Replace("  ", " ");
            return res;
        }

        static string Fit(string val, int w)
        {
            if (val == null) val = "";
            return val.Length <= w ? val.PadRight(w) : val.Substring(0, w - 1) + "…";
        }

        static bool LooksLikeName(string v)
        {
            if (v.Length < 2) return false;
            int letters = 0;
            for (int i = 0; i < v.Length; i++) { char c = v[i]; if (char.IsLetter(c)) letters++; else if (c != ' ' && c != '-' && c != '\'') return false; }
            return letters >= 2;
        }

        static bool IsValidAddress(string v)
        {
            if (v.Length < 3) return false;
            int letters = 0;
            for (int i = 0; i < v.Length; i++) { char c = v[i]; if (char.IsLetter(c)) letters++; else if (!char.IsDigit(c) && c != ' ' && c != '.' && c != ',' && c != '-' && c != '\'' && c != '/') return false; }
            return letters >= 2;
        }

        static void Pause() { Console.WriteLine("\nНатисніть клавішу..."); Console.ReadKey(true); Console.Clear(); }
        static int ReadInt(string p, int min, int max) { while (true) { Console.Write(p); if (int.TryParse(Normalize(Console.ReadLine()), out int v) && v >= min && v <= max) return v; Console.WriteLine($"Від {min} до {max}."); } }
        static double ReadDouble(string p, double min, double max) { while (true) { Console.Write(p); if (double.TryParse(Normalize(Console.ReadLine()), out double v) && v >= min && v <= max) return v; Console.WriteLine($"Від {min} до {max}."); } }
        static string ReadAddress(string p) { while (true) { Console.Write(p); string v = Normalize(Console.ReadLine()); if (IsValidAddress(v) && v.Length <= 80) return v; Console.WriteLine("Некоректна адреса."); } }
        static int DistIndex(int[] dIds, int dCnt, int id) { for (int i = 0; i < dCnt; i++) if (dIds[i] == id) return i; return -1; }
        static string DistName(int[] dIds, string[] dNames, int dCnt, int id) { int i = DistIndex(dIds, dCnt, id); return i >= 0 ? dNames[i] : "(невідомий)"; }
        static int FindById(int[] ids, int cnt, int id) { for (int i = 0; i < cnt; i++) if (ids[i] == id) return i; return -1; }

        static bool MatchText(string src, string q, bool startsWith) =>
            startsWith ? src.StartsWith(q, StringComparison.OrdinalIgnoreCase) : src.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0;

        static void SearchListings(int[] ids, string[] addr, double[] pr, int[] dId, int cnt, int[] dIds, string[] dNames, int dCnt)
        {
            if (cnt == 0) { Console.WriteLine("Сховище порожнє."); return; }
            int mode = ReadInt("Пошук: 1 — будь-де в тексті, 2 — з початку слова, 3 — діапазон цін: ", 1, 3);
            if (mode == 3)
            {
                double from = ReadDouble("Від: ", 0, 1000000), to = ReadDouble("До: ", 0, 1000000);
                if (from > to) { Console.WriteLine("Нижня межа більша за верхню."); return; }
                for (int i = 0; i < cnt; i++) if (pr[i] >= from && pr[i] <= to) Console.WriteLine($"{ids[i],4} {Fit(addr[i], 24)} {pr[i],10:F2} грн");
                return;
            }

            Console.Write("Запит: ");
            string q = Normalize(Console.ReadLine());
            if (q.Length == 0) { Console.WriteLine("Порожній запит."); return; }

            int found = 0;
            for (int i = 0; i < cnt; i++)
            {
                string dn = DistName(dIds, dNames, dCnt, dId[i]);
                bool mAddr = MatchText(addr[i], q, mode == 2);
                bool mDist = MatchText(dn, q, mode == 2);
                if (mAddr || mDist)
                {
                    string where = (mAddr && mDist) ? "Адреса, Район" : (mAddr ? "Адреса" : "Район");
                    Console.WriteLine($"{ids[i],4} {Fit(addr[i], 24)} {Fit(dn, 14)} {pr[i],10:F2} грн  [Збіг: {where}]");
                    found++;
                }
            }
            Console.WriteLine(found == 0 ? $"За запитом «{q}» нічого не знайдено." : $"Знайдено: {found}.");
        }

        static void ManageDistricts(int[] dIds, string[] dNames, bool[] dAct, ref int dCnt, ref int nextD, int cap)
        {
            int op = ReadInt("1 — список | 2 — додати | 3 — вимкнути: ", 1, 3);
            if (op == 1) { for (int i = 0; i < dCnt; i++) Console.WriteLine($"{dIds[i],3} {Fit(dNames[i], 22)} {(dAct[i] ? "активний" : "вимкнений")}"); }
            else if (op == 2 && dCnt < cap)
            {
                Console.Write("Назва району: "); string name = Normalize(Console.ReadLine());
                if (!LooksLikeName(name)) { Console.WriteLine("Некоректна назва."); return; }
                for (int i = 0; i < dCnt; i++) if (dNames[i].Equals(name, StringComparison.OrdinalIgnoreCase)) { Console.WriteLine("Вже існує."); return; }
                dIds[dCnt] = nextD++; dNames[dCnt] = name; dAct[dCnt] = true; dCnt++; Console.WriteLine("Додано.");
            }
            else if (op == 3) { int idx = DistIndex(dIds, dCnt, ReadInt("Код: ", 1, int.MaxValue)); if (idx >= 0) { dAct[idx] = false; Console.WriteLine("Вимкнено."); } }
        }

        static void AddListing(int[] ids, string[] addr, int[] rm, double[] ar, int[] fl, double[] pr, DateTime[] dt, bool[] rn, int[] dId, ref int cnt, ref int nextId, int cap, int[] dIds, string[] dNames, bool[] dAct, int dCnt)
        {
            if (cnt == cap) return;
            for (int i = 0; i < dCnt; i++) if (dAct[i]) Console.WriteLine($"  {dIds[i]} — {dNames[i]}");
            int chosenD = ReadInt("Код району: ", 1, int.MaxValue);
            int dIdx = DistIndex(dIds, dCnt, chosenD);
            if (dIdx == -1 || !dAct[dIdx]) { Console.WriteLine("Неактивний район."); return; }

            ids[cnt] = nextId++; addr[cnt] = ReadAddress("Адреса: "); rm[cnt] = ReadInt("Кімнат: ", 1, 10);
            ar[cnt] = ReadDouble("Площа: ", 10, 1000); fl[cnt] = ReadInt("Поверх: ", 1, 50); pr[cnt] = ReadDouble("Ціна: ", 0, 1000000);
            dt[cnt] = DateTime.Today; Console.Write("Здано (так/ні): "); rn[cnt] = Normalize(Console.ReadLine()).ToLower() == "так";
            dId[cnt] = chosenD; cnt++; Console.WriteLine($"Додано №{ids[cnt - 1]}.");
        }

        static void ShowListings(int[] ids, string[] addr, int[] rm, double[] ar, double[] pr, bool[] rn, int[] dId, int cnt, int[] dIds, string[] dNames, int dCnt)
        {
            if (cnt == 0) { Console.WriteLine("Порожньо."); return; }
            Console.WriteLine($"{"№",4} {Fit("Адреса", 24)} {"Кімн",5} {"Площа",7} {"Ціна, грн",11} {"Здано",6} {Fit("Район", 15)}\n" + new string('-', 78));
            for (int i = 0; i < cnt; i++)
                Console.WriteLine($"{ids[i],4} {Fit(addr[i], 24)} {rm[i],5} {ar[i],7:F1} {pr[i],11:F2} {(rn[i] ? "так" : "ні"),6} {Fit(DistName(dIds, dNames, dCnt, dId[i]), 15)}");
            Console.WriteLine(new string('-', 78) + $"\nЗаписів: {cnt}.");
        }
        static void EditListing(int[] ids, string[] addr, double[] pr, int cnt)
        {
            int idx = FindById(ids, cnt, ReadInt("Номер: ", 1, int.MaxValue));
            if (idx == -1) return;
            Console.Write($"Адреса [{addr[idx]}]: "); string na = Normalize(Console.ReadLine());
            if (na.Length > 0 && IsValidAddress(na)) addr[idx] = na;
            Console.Write($"Ціна [{pr[idx]:F2}]: ");
            if (double.TryParse(Normalize(Console.ReadLine()), out double val) && val >= 0) pr[idx] = val;
        }
        static void DeleteListing(int[] ids, string[] addr, int[] rm, double[] ar, int[] fl, double[] pr, DateTime[] dt, bool[] rn, int[] dId, ref int cnt)
        {
            int idx = FindById(ids, cnt, ReadInt("Номер: ", 1, int.MaxValue));
            if (idx == -1) return;
            for (int i = idx; i < cnt - 1; i++) { ids[i] = ids[i + 1]; addr[i] = addr[i + 1]; rm[i] = rm[i + 1]; ar[i] = ar[i + 1]; fl[i] = fl[i + 1]; pr[i] = pr[i + 1]; dt[i] = dt[i + 1]; rn[i] = rn[i + 1]; dId[i] = dId[i + 1]; }
            cnt--; Console.WriteLine("Видалено.");
        }
        static void RunPivot(int[] dId, int[] rm, double[] pr, int cnt, int[] dIds, string[] dNames, int dCnt)
        {
            double[,] grid = new double[dCnt, 4];
            for (int k = 0; k < cnt; k++) { int r = DistIndex(dIds, dCnt, dId[k]), c = rm[k] >= 4 ? 3 : rm[k] - 1; if (r >= 0) grid[r, c] += pr[k]; }
            for (int i = 0; i < dCnt; i++) Console.WriteLine($"{Fit(dNames[i], 16)}{grid[i, 0],8:F0}{grid[i, 1],8:F0}{grid[i, 2],8:F0}{grid[i, 3],8:F0}");
        }
        static void ShowSummary(int[] ids, double[] pr, double[] ar, int cnt)
        {
            if (cnt == 0) return; double sqm = 0;
            for (int i = 0; i < cnt; i++) sqm += pr[i] / ar[i];
            Console.WriteLine($"Сер. ціна/м²: {sqm / cnt:F2} грн");
        }
        static void SeedAll(int[] ids, string[] addr, int[] rm, double[] ar, int[] fl, double[] pr, DateTime[] dt, bool[] rn, int[] dId, ref int cnt, ref int nextId, int cap, int[] dIds, string[] dNames, bool[] dAct, ref int dCnt, ref int nextD, int dCap)
        {
            if (dCnt == 0) { string[] dn = { "Центр", "Новий район", "Боздош", "Шахта" }; for (int i = 0; i < 4; i++) { dIds[dCnt] = nextD++; dNames[dCnt] = dn[i]; dAct[dCnt] = true; dCnt++; } }
            string[] a = { "вул. Корзо, 14", "пр. Свободи, 28", "вул. Минайська, 19", "вул. Заньковецької, 7", "вул. Капушанська, 88 (корпус А, під'їзд 3)" };
            int[] r = { 2, 1, 3, 2, 2 }, d = { 1, 2, 3, 2, 4 }; double[] s = { 54, 38.5, 76, 60, 49.5 }, p = { 16500, 11500, 21000, 15000, 13200 };
            for (int i = 0; i < 5 && cnt < cap; i++) { ids[cnt] = nextId++; addr[cnt] = a[i]; rm[cnt] = r[i]; ar[cnt] = s[i]; fl[cnt] = i + 1; pr[cnt] = p[i]; dt[cnt] = DateTime.Today; rn[cnt] = i % 2 == 1; dId[cnt] = d[i]; cnt++; }
            Console.WriteLine("Тестові дані додано.");
        }
    }
}