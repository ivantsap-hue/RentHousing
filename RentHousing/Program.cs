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
                Console.WriteLine("=== Оренда житла ===\n1 — усі | 2 — додати | 3 — пошук | 4 — змінити | 5 — видалити\n6 — зведена | 7 — довідник | 8 — підсумки | 9 — тест-дані | 10 — дослід UTF-8 | 0 — вихід");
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
                    case "10": RunEncodingExperiment(); Pause(); break;
                    case "0": running = false; break;
                    default: Console.WriteLine("Невідомий пункт."); Pause(); break;
                }
            }
        }

        static void RunEncodingExperiment()
        {
            Console.WriteLine("=== Дослід: коди символів Unicode та байти UTF-8 ===");
            Console.Write("Введіть рядок (латиниця, кирилиця, цифри, емодзі): ");
            string text = Console.ReadLine() ?? "";
            if (text.Length == 0) { Console.WriteLine("Рядок порожній."); return; }

            Console.WriteLine($"\n{"Символ",-10}{"Код Unicode",14}{"Байтів UTF-8",15}");
            Console.WriteLine(new string('-', 39));

            int realChars = 0;
            for (int i = 0; i < text.Length; i++)
            {
                if (char.IsHighSurrogate(text[i]) && i + 1 < text.Length && char.IsLowSurrogate(text[i + 1]))
                {
                    string emoji = text.Substring(i, 2);
                    int codePoint = char.ConvertToUtf32(text[i], text[i + 1]);
                    int bytes = Encoding.UTF8.GetByteCount(emoji);
                    Console.WriteLine($"{emoji,-10}{codePoint,14}{bytes,15}");
                    i++;
                }
                else
                {
                    string ch = text[i].ToString();
                    int code = (int)text[i];
                    int bytes = Encoding.UTF8.GetByteCount(ch);
                    Console.WriteLine($"{ch,-10}{code,14}{bytes,15}");
                }
                realChars++;
            }

            Console.WriteLine(new string('-', 39));
            Console.WriteLine($"Кількість символів: {realChars} (Length = {text.Length})");
            Console.WriteLine($"Загальний обсяг у UTF-8: {Encoding.UTF8.GetByteCount(text)} байтів");
        }

        static string Normalize(string s)
        {
            if (s == null) return "";
            string res = s.Trim();
            while (res.Contains("  ")) res = res.Replace("  ", " ");
            return res;
        }

        static string Fit(string val, int w) => (val ?? "").Length <= w ? (val ?? "").PadRight(w) : val.Substring(0, w - 1) + "…";
        static bool LooksLikeName(string v) { if (v.Length < 2) return false; int l = 0; for (int i = 0; i < v.Length; i++) { char c = v[i]; if (char.IsLetter(c)) l++; else if (c != ' ' && c != '-' && c != '\'') return false; } return l >= 2; }
        static bool IsValidAddress(string v) { if (v.Length < 3) return false; int l = 0; for (int i = 0; i < v.Length; i++) { char c = v[i]; if (char.IsLetter(c)) l++; else if (!char.IsDigit(c) && c != ' ' && c != '.' && c != ',' && c != '-' && c != '\'' && c != '/') return false; } return l >= 2; }
        static void Pause() { Console.WriteLine("\nНатисніть клавішу..."); Console.ReadKey(true); Console.Clear(); }
        static int ReadInt(string p, int min, int max) { while (true) { Console.Write(p); if (int.TryParse(Normalize(Console.ReadLine()), out int v) && v >= min && v <= max) return v; Console.WriteLine($"Від {min} до {max}."); } }
        static double ReadDouble(string p, double min, double max) { while (true) { Console.Write(p); if (double.TryParse(Normalize(Console.ReadLine()), out double v) && v >= min && v <= max) return v; Console.WriteLine($"Від {min} до {max}."); } }
        static string ReadAddress(string p) { while (true) { Console.Write(p); string v = Normalize(Console.ReadLine()); if (IsValidAddress(v) && v.Length <= 80) return v; Console.WriteLine("Некоректна адреса."); } }
        static int DistIndex(int[] dIds, int dCnt, int id) { for (int i = 0; i < dCnt; i++) if (dIds[i] == id) return i; return -1; }
        static string DistName(int[] dIds, string[] dNames, int dCnt, int id) { int i = DistIndex(dIds, dCnt, id); return i >= 0 ? dNames[i] : "(невідомий)"; }
        static int FindById(int[] ids, int cnt, int id) { for (int i = 0; i < cnt; i++) if (ids[i] == id) return i; return -1; }
        static bool MatchText(string src, string q, bool startsWith) => startsWith ? src.StartsWith(q, StringComparison.OrdinalIgnoreCase) : src.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0;

        static void ManageDistricts(int[] dIds, string[] dNames, bool[] dAct, ref int dCnt, ref int nextD, int cap)
        {
            int op = ReadInt("1 — список | 2 — додати | 3 — вимкнути: ", 1, 3);
            if (op == 1) { for (int i = 0; i < dCnt; i++) Console.WriteLine($"{dIds[i],3} {Fit(dNames[i], 22)} {(dAct[i] ? "активний" : "вимкнений")}"); }
            else if (op == 2 && dCnt < cap) { Console.Write("Назва: "); string n = Normalize(Console.ReadLine()); if (!LooksLikeName(n)) return; dIds[dCnt] = nextD++; dNames[dCnt] = n; dAct[dCnt] = true; dCnt++; }
            else if (op == 3) { int idx = DistIndex(dIds, dCnt, ReadInt("Код: ", 1, int.MaxValue)); if (idx >= 0) dAct[idx] = false; }
        }

        static void AddListing(int[] ids, string[] addr, int[] rm, double[] ar, int[] fl, double[] pr, DateTime[] dt, bool[] rn, int[] dId, ref int cnt, ref int nextId, int cap, int[] dIds, string[] dNames, bool[] dAct, int dCnt)
        {
            if (cnt == cap) return;
            for (int i = 0; i < dCnt; i++) if (dAct[i]) Console.WriteLine($"  {dIds[i]} — {dNames[i]}");
            int cD = ReadInt("Код району: ", 1, int.MaxValue); int dIdx = DistIndex(dIds, dCnt, cD);
            if (dIdx == -1 || !dAct[dIdx]) return;
            ids[cnt] = nextId++; addr[cnt] = ReadAddress("Адреса: "); rm[cnt] = ReadInt("Кімнат: ", 1, 10);
            ar[cnt] = ReadDouble("Площа: ", 10, 1000); fl[cnt] = ReadInt("Поверх: ", 1, 50); pr[cnt] = ReadDouble("Ціна: ", 0, 1000000);
            dt[cnt] = DateTime.Today; Console.Write("Здано (так/ні): "); rn[cnt] = Normalize(Console.ReadLine()).ToLower() == "так"; dId[cnt] = cD; cnt++;
        }

        static void ShowListings(int[] ids, string[] addr, int[] rm, double[] ar, double[] pr, bool[] rn, int[] dId, int cnt, int[] dIds, string[] dNames, int dCnt)
        {
            if (cnt == 0) { Console.WriteLine("Порожньо."); return; }
            for (int i = 0; i < cnt; i++) Console.WriteLine($"{ids[i],4} {Fit(addr[i], 24)} {rm[i],5} {ar[i],7:F1} {pr[i],11:F2} {(rn[i] ? "так" : "ні"),6} {Fit(DistName(dIds, dNames, dCnt, dId[i]), 15)}");
        }

        static void SearchListings(int[] ids, string[] addr, double[] pr, int[] dId, int cnt, int[] dIds, string[] dNames, int dCnt)
        {
            Console.Write("Запит: "); string q = Normalize(Console.ReadLine());
            for (int i = 0; i < cnt; i++) if (MatchText(addr[i], q, false)) Console.WriteLine($"{ids[i],4} {Fit(addr[i], 24)} {pr[i],10:F2}");
        }

        static void EditListing(int[] ids, string[] addr, double[] pr, int cnt)
        {
            int idx = FindById(ids, cnt, ReadInt("Номер: ", 1, int.MaxValue)); if (idx == -1) return;
            Console.Write($"Ціна [{pr[idx]:F2}]: "); if (double.TryParse(Normalize(Console.ReadLine()), out double v) && v >= 0) pr[idx] = v;
        }

        static void DeleteListing(int[] ids, string[] addr, int[] rm, double[] ar, int[] fl, double[] pr, DateTime[] dt, bool[] rn, int[] dId, ref int cnt)
        {
        
int idx = FindById(ids, cnt, ReadInt("Номер: ", 1, int.MaxValue)); if (idx == -1) return;
            for (int i = idx; i < cnt - 1; i++) { ids[i] = ids[i + 1]; addr[i] = addr[i + 1]; rm[i] = rm[i + 1]; ar[i] = ar[i + 1]; fl[i] = fl[i + 1]; pr[i] = pr[i + 1]; dt[i] = dt[i + 1]; rn[i] = rn[i + 1]; dId[i] = dId[i + 1]; }
            cnt--;
        }
        static void RunPivot(int[] dId, int[] rm, double[] pr, int cnt, int[] dIds, string[] dNames, int dCnt)
        {
            double[,] grid = new double[dCnt, 4];
            for (int k = 0; k < cnt; k++) { int r = DistIndex(dIds, dCnt, dId[k]), c = rm[k] >= 4 ? 3 : rm[k] - 1; if (r >= 0) grid[r, c] += pr[k]; }
            for (int i = 0; i < dCnt; i++) Console.WriteLine($"{Fit(dNames[i], 16)}{grid[i, 0],8:F0}{grid[i, 1],8:F0}{grid[i, 2],8:F0}{grid[i, 3],8:F0}");
        }
        static void ShowSummary(int[] ids, double[] pr, double[] ar, int cnt) { if (cnt == 0) return; double s = 0; for (int i = 0; i < cnt; i++) s += pr[i] / ar[i]; Console.WriteLine($"Сер. ціна/м²: {s / cnt:F2}"); }
        static void SeedAll(int[] ids, string[] addr, int[] rm, double[] ar, int[] fl, double[] pr, DateTime[] dt, bool[] rn, int[] dId, ref int cnt, ref int nextId, int cap, int[] dIds, string[] dNames, bool[] dAct, ref int dCnt, ref int nextD, int dCap)
        {
            if (dCnt == 0) { string[] dn = { "Центр", "Новий район", "Боздош", "Шахта" }; for (int i = 0; i < 4; i++) { dIds[dCnt] = nextD++; dNames[dCnt] = dn[i]; dAct[dCnt] = true; dCnt++; } }
            string[] a = { "вул. Корзо, 14", "пр. Свободи, 28", "вул. Минайська, 19", "вул. Заньковецької, 7", "вул. Капушанська, 88" };
            int[] r = { 2, 1, 3, 2, 2 }, d = { 1, 2, 3, 2, 4 }; double[] s = { 54, 38.5, 76, 60, 49.5 }, p = { 16500, 11500, 21000, 15000, 13200 };
            for (int i = 0; i < 5 && cnt < cap; i++) { ids[cnt] = nextId++; addr[cnt] = a[i]; rm[cnt] = r[i]; ar[cnt] = s[i]; fl[cnt] = i + 1; pr[cnt] = p[i]; dt[cnt] = DateTime.Today; rn[cnt] = i % 2 == 1; dId[cnt] = d[i]; cnt++; }
            Console.WriteLine("Тестові дані додано.");
        }
    }
}