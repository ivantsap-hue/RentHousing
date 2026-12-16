using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace RentHousing
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Console.WriteLine($"Каталог даних: {AppContext.BaseDirectory}");

            const int Cap = 100, DistCap = 20, UserCap = 50;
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

            int[] userIds = new int[UserCap], hashes = new int[UserCap];
            string[] logins = new string[UserCap], fullNames = new string[UserCap], roles = new string[UserCap];
            bool[] userActive = new bool[UserCap];
            int userCount = 0, nextUserId = 1;

            bool hasUnsavedChanges = false;

            LoadAllEntities(distIds, distNames, distActive, ref distCount, ref nextDistId, DistCap,
                userIds, logins, hashes, fullNames, roles, userActive, ref userCount, ref nextUserId, UserCap,
                ids, addresses, rooms, areas, floors, prices, dates, isRented, districtIds, ref count, ref nextId, Cap, ref hasUnsavedChanges);
            Console.WriteLine();

            bool appRunning = true;
            while (appRunning)
            {
                Console.WriteLine("=== Оренда житла — Вхід у систему ===");
                Console.WriteLine("1 — увійти | 2 — зареєструватися | 3 — дослід UTF-8 | 0 — вихід");
                Console.Write("Вибір: ");
                string authCh = Normalize(Console.ReadLine());
                Console.WriteLine();

                if (authCh == "0")
                {
                    if (hasUnsavedChanges)
                    {
                        Console.Write("Є незбережені зміни. Зберегти у файли перед виходом? (так/ні): ");
                        if (Normalize(Console.ReadLine()).ToLower() == "так")
                        {
                            SaveAllEntities(distIds, distNames, distActive, distCount,
                                userIds, logins, hashes, fullNames, roles, userActive, userCount,
                                ids, addresses, rooms, areas, floors, prices, dates, isRented, districtIds, count, ref hasUnsavedChanges);
                        }
                    }
                    appRunning = false;
                    break;
                }
                if (authCh == "2")
                {
                    if (RegisterUser(userIds, logins, hashes, fullNames, roles, userActive, ref userCount, ref nextUserId, UserCap))
                        hasUnsavedChanges = true;
                    continue;
                }
                if (authCh == "3") { RunEncodingExperiment(); Pause(); continue; }
                if (authCh != "1") { Console.WriteLine("Невідомий пункт.\n"); continue; }

                int uIdx = LoginUser(logins, hashes, userActive, userCount);
                if (uIdx == -1) continue;

                Console.Clear();
                Console.WriteLine($"Вітаємо, {fullNames[uIdx]}! Ваша роль: {roles[uIdx]}\n");
                RunSessionMenu(roles[uIdx], uIdx, hashes, ids, addresses, rooms, areas, floors, prices, dates, isRented, districtIds, ref count, ref nextId, Cap,
                    distIds, distNames, distActive, ref distCount, ref nextDistId, DistCap,
                    userIds, logins, fullNames, roles, userActive, ref userCount, ref nextUserId, UserCap, ref hasUnsavedChanges);
            }
        }

        static string PathTo(string name) => Path.Combine(AppContext.BaseDirectory, name);

        static void SaveAllEntities(int[] dIds, string[] dNames, bool[] dAct, int dCnt,
            int[] uIds, string[] logins, int[] hashes, string[] names, string[] roles, bool[] uAct, int uCnt,
            int[] ids, string[] addr, int[] rm, double[] ar, int[] fl, double[] pr, DateTime[] dt, bool[] rn, int[] dId, int cnt,
            ref bool dirty)
        {
            try
            {
                string[] dLines = new string[dCnt];
                for (int i = 0; i < dCnt; i++) dLines[i] = dIds[i] + ";" + dNames[i] + ";" + dAct[i];
                File.WriteAllLines(PathTo("districts.txt"), dLines, Encoding.UTF8);

                string[] uLines = new string[uCnt];
                for (int i = 0; i < uCnt; i++) uLines[i] = uIds[i] + ";" + logins[i] + ";" + hashes[i] + ";" + names[i] + ";" + roles[i] + ";" + uAct[i];
                File.WriteAllLines(PathTo("users.txt"), uLines, Encoding.UTF8);

                string[] lLines = new string[cnt];
                for (int i = 0; i < cnt; i++)
                {
                    lLines[i] = ids[i] + ";" + addr[i] + ";" + rm[i] + ";" + ar[i].ToString(CultureInfo.InvariantCulture) + ";" + fl[i] + ";"
                              + pr[i].ToString(CultureInfo.InvariantCulture) + ";" + dt[i].ToString("dd.MM.yyyy", CultureInfo.InvariantCulture) + ";" + rn[i] + ";" + dId[i];
                }
                File.WriteAllLines(PathTo("listings.txt"), lLines, Encoding.UTF8);

                dirty = false;
                Console.WriteLine($"Усі три сутності (райони: {dCnt}, користувачі: {uCnt}, оголошення: {cnt}) збережено у файли.");
            }
            catch (IOException e) { Console.WriteLine($"Помилка збереження: {e.Message}"); }
        }

        static void LoadAllEntities(int[] dIds, string[] dNames, bool[] dAct, ref int dCnt, ref int nextD, int dCap,
            int[] uIds, string[] logins, int[] hashes, string[] names, string[] roles, bool[] uAct, ref int uCnt, ref int nextU, int uCap,
            int[] ids, string[] addr, int[] rm, double[] ar, int[] fl, double[] pr, DateTime[] dt, bool[] rn, int[] dId, ref int cnt, ref int nextId, int cap,
            ref bool dirty)
        {
            string dPath = PathTo("districts.txt");
            if (File.Exists(dPath))
            {
                dCnt = 0; int maxD = 0;
                foreach (string line in File.ReadAllLines(dPath, Encoding.UTF8))
                {
                    if (line.Trim().Length == 0 || dCnt == dCap) continue;
                    string[] p = line.Split(';');
                    if (p.Length == 3 && int.TryParse(p[0], out int id) && bool.TryParse(p[2], out bool act))
                    {
                        dIds[dCnt] = id; dNames[dCnt] = p[1]; dAct[dCnt] = act; dCnt++;
                        if (id > maxD) maxD = id;
                    }
                }
                nextD = maxD + 1;
                Console.WriteLine($"Завантажено районів: {dCnt}.");
            }
            else Console.WriteLine("Файл districts.txt не знайдено.");

            string uPath = PathTo("users.txt");
            if (File.Exists(uPath))
            {
                uCnt = 0; int maxU = 0;
                foreach (string line in File.ReadAllLines(uPath, Encoding.UTF8))
                {
                    if (line.Trim().Length == 0 || uCnt == uCap) continue;
                    string[] p = line.Split(';');
                    if (p.Length == 6 && int.TryParse(p[0], out int id) && int.TryParse(p[2], out int h) && bool.TryParse(p[5], out bool act))
                    {
                        uIds[uCnt] = id; logins[uCnt] = p[1]; hashes[uCnt] = h; names[uCnt] = p[3]; roles[uCnt] = p[4]; uAct[uCnt] = act; uCnt++;
                        if (id > maxU) maxU = id;
                    }
                }
                nextU = maxU + 1;
                Console.WriteLine($"Завантажено користувачів: {uCnt}.");
            }
            if (uCnt == 0)
            {
                EnsureDefaultAdmin(uIds, logins, hashes, names, roles, uAct, ref uCnt, ref nextU);
                Console.WriteLine("Файл users.txt не знайдено — створено адміністратора за замовчуванням (admin / admin123).");
            }

            string lPath = PathTo("listings.txt");
            if (File.Exists(lPath))
            {
                cnt = 0; int maxId = 0;
                foreach (string line in File.ReadAllLines(lPath, Encoding.UTF8))
                {
                    if (line.Trim().Length == 0 || cnt == cap) continue;
                    string[] p = line.Split(';');
                    if (p.Length != 9) continue;
                    if (!int.TryParse(p[0], out int id) || !int.TryParse(p[2], out int rVal) ||
                        !double.TryParse(p[3], NumberStyles.Float, CultureInfo.InvariantCulture, out double aVal) ||
                        !int.TryParse(p[4], out int fVal) ||
                        !double.TryParse(p[5], NumberStyles.Float, CultureInfo.InvariantCulture, out double pVal) ||
                        !DateTime.TryParseExact(p[6], "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dtVal) ||
                        !bool.TryParse(p[7], out bool rnVal) || !int.TryParse(p[8], out int distVal)) continue;

                    ids[cnt] = id; addr[cnt] = p[1]; rm[cnt] = rVal; ar[cnt] = aVal; fl[cnt] = fVal; pr[cnt] = pVal; dt[cnt] = dtVal; rn[cnt] = rnVal; dId[cnt] = distVal;
                    cnt++; if (id > maxId) maxId = id;
                }
                nextId = maxId + 1;
                Console.WriteLine($"Завантажено оголошень: {cnt}.");
            }
            else Console.WriteLine("Файл listings.txt не знайдено — стартуємо з порожнім списком оголошень.");
            dirty = false;
        }
        static bool IsAdmin(string role) => role == "адміністратор";
        static void RunSessionMenu(string role, int uIdx, int[] hashes, int[] ids, string[] addr, int[] rm, double[] ar, int[] fl, double[] pr, DateTime[] dt, bool[] rn, int[] dId,
        ref int cnt, ref int nextId, int cap, int[] dIds, string[] dNames, bool[] dAct, ref int dCnt, ref int nextD, int dCap,
        int[] uIds, string[] logins, string[] names, string[] roles, bool[] uAct, ref int uCnt, ref int nextU, int uCap, ref bool dirty)
        {
            bool loggedIn = true;
            while (loggedIn)
            {
                if (IsAdmin(role))
                {
                    Console.WriteLine("=== Меню адміністратора ===\n1 — усі | 2 — додати | 3 — пошук | 4 — змінити | 5 — видалити\n6 — зведена | 7 — зберегти все | 8 — завантажити все | 9 — довідник | 10 — підсумки | 11 — тест-дані | 12 — пароль | 0 — вийти з акаунту");
                }
                else
                {
                    Console.WriteLine("=== Меню користувача ===\n1 — усі | 2 — пошук | 3 — зведена | 4 — змінити пароль | 0 — вийти з акаунту");
                }
                Console.Write("Вибір: ");
                string ch = Normalize(Console.ReadLine());
                Console.WriteLine();
                if (!IsAdmin(role))
                {
                    switch (ch)
                    {
                        case "1": ShowListings(ids, addr, rm, ar, pr, rn, dId, cnt, dIds, dNames, dCnt); Pause(); break;
                        case "2": SearchListings(ids, addr, pr, dId, cnt, dIds, dNames, dCnt); Pause(); break;
                        case "3": RunPivot(dId, rm, pr, cnt, dIds, dNames, dCnt); Pause(); break;
                        case "4": if (ChangePassword(uIdx, hashes)) dirty = true; Pause(); break;
                        case "0": loggedIn = false; Console.Clear(); break;
                        default: Console.WriteLine("Недоступний або невідомий пункт."); Pause(); break;
                    }
                }
                else
                {
                    switch (ch)
                    {
                        case "1": ShowListings(ids, addr, rm, ar, pr, rn, dId, cnt, dIds, dNames, dCnt); Pause(); break;
                        case "2": if (AddListing(role, ids, addr, rm, ar, fl, pr, dt, rn, dId, ref cnt, ref nextId, cap, dIds, dNames, dAct, dCnt)) dirty = true; Pause(); break;
                        case "3": SearchListings(ids, addr, pr, dId, cnt, dIds, dNames, dCnt); Pause(); break;
                        case "4": if (EditListing(role, ids, addr, pr, cnt)) dirty = true; Pause(); break;
                        case "5": if (DeleteListing(role, ids, addr, rm, ar, fl, pr, dt, rn, dId, ref cnt)) dirty = true; Pause(); break;
                        case "6": RunPivot(dId, rm, pr, cnt, dIds, dNames, dCnt); Pause(); break;
                        case "7": SaveAllEntities(dIds, dNames, dAct, dCnt, uIds, logins, hashes, names, roles, uAct, uCnt, ids, addr, rm, ar, fl, pr, dt, rn, dId, cnt, ref dirty); Pause(); break;
                        case "8": LoadAllEntities(dIds, dNames, dAct, ref dCnt, ref nextD, dCap, uIds, logins, hashes, names, roles, uAct, ref uCnt, ref nextU, uCap, ids, addr, rm, ar, fl, pr, dt, rn, dId, ref cnt, ref nextId, cap, ref dirty); Pause(); break;
                        case "9": if (ManageDistricts(role, dIds, dNames, dAct, ref dCnt, ref nextD, dCap)) dirty = true; Pause(); break;
                        case "10": ShowSummary(ids, pr, ar, cnt); Pause(); break;
                        case "11": if (SeedAll(role, ids, addr, rm, ar, fl, pr, dt, rn, dId, ref cnt, ref nextId, cap, dIds, dNames, dAct, ref dCnt, ref nextD, dCap)) dirty = true; Pause(); break;
                        case "12": if (ChangePassword(uIdx, hashes)) dirty = true; Pause(); break;
                        case "0": loggedIn = false; Console.Clear(); break;
                        default: Console.WriteLine("Невідомий пункт."); Pause(); break;
                    }
                }
            }
        }
        static bool ChangePassword(int uIdx, int[] hashes)
        {
            if (PasswordHash(ReadPassword("Поточний пароль: ")) != hashes[uIdx]) { Console.WriteLine("Неправильний поточний пароль."); return false; }
            string p1 = ReadPassword("Новий пароль (мін. 4): "); if (p1.Length < 4) return false;
            if (p1 != ReadPassword("Повторіть пароль: ")) { Console.WriteLine("Не збігаються."); return false; }
            hashes[uIdx] = PasswordHash(p1); Console.WriteLine("Пароль змінено."); return true;
        }
        static void EnsureDefaultAdmin(int[] uIds, string[] logins, int[] hashes, string[] names, string[] roles, bool[] act, ref int uCnt, ref int nextU)
        {
            if (uCnt > 0) return;
            uIds[0] = nextU++; logins[0] = "admin"; hashes[0] = PasswordHash("admin123");
            names[0] = "Головний Адміністратор"; roles[0] = "адміністратор"; act[0] = true; uCnt = 1;
        }
        static int PasswordHash(string p) { int h = 7; for (int i = 0; i < p.Length; i++) h = h * 31 + (int)p[i]; return h; }
        static string ReadPassword(string prompt)
        {
            Console.Write(prompt); string p = "";
            while (true)
            {
                ConsoleKeyInfo k = Console.ReadKey(true);
                if (k.Key == ConsoleKey.Enter) { Console.WriteLine(); return p; }
                if (k.Key == ConsoleKey.Backspace) { if (p.Length > 0) { p = p.Substring(0, p.Length - 1); Console.Write("\b \b"); } continue; }
                if (!char.IsControl(k.KeyChar)) { p += k.KeyChar; Console.Write("*"); }
            }
        }
        static bool RegisterUser(int[] uIds, string[] logins, int[] hashes, string[] names, string[] roles, bool[] act, ref int uCnt, ref int nextU, int cap)
        {
            if (uCnt == cap) return false;
            string login = ReadText("Логін (3–20): ", 3, 20);
            for (int i = 0; i < uCnt; i++) if (logins[i].Equals(login, StringComparison.OrdinalIgnoreCase)) { Console.WriteLine("Зайнятий.\n"); return false; }
            string pass = ReadPassword("Пароль (мін. 4): "); if (pass.Length < 4) return false;
            uIds[uCnt] = nextU++; logins[uCnt] = login; hashes[uCnt] = PasswordHash(pass); names[uCnt] = ReadText("ПІБ: ", 2, 40); roles[uCnt] = "користувач"; act[uCnt] = true; uCnt++;
            Console.WriteLine("Зареєстровано.\n"); return true;
        }
        static int LoginUser(string[] logins, int[] hashes, bool[] act, int uCnt)
        {
            string l = ReadText("Логін: ", 1, 20), p = ReadPassword("Пароль: "); int h = PasswordHash(p);
            for (int i = 0; i < uCnt; i++) if (logins[i].Equals(l, StringComparison.OrdinalIgnoreCase) && hashes[i] == h && act[i]) return i;
            Console.WriteLine("Неправильний логін або пароль.\n"); return -1;
        }
        static void RunEncodingExperiment()
        {
            Console.Write("Рядок: "); string t = Console.ReadLine() ?? "";
            for (int i = 0; i < t.Length; i++) Console.WriteLine($"{t[i],-4} Unicode: {(int)t[i],6} | UTF-8: {Encoding.UTF8.GetByteCount(t[i].ToString())} б.");
        }
        static string Normalize(string s) { if (s == null) return ""; string r = s.Trim(); while (r.Contains("  ")) r = r.Replace("  ", " "); return r; }
        static string Fit(string v, int w) => (v ?? "").Length <= w ? (v ?? "").PadRight(w) : v.Substring(0, w - 1) + "…";
        static void Pause() { Console.WriteLine("\nНатисніть клавішу..."); Console.ReadKey(true); Console.Clear(); }
        static string ReadText(string p, int min, int max) { while (true) { Console.Write(p); string v = Normalize(Console.ReadLine()); if (v.Length >= min && v.Length <= max) return v; Console.WriteLine($"Від {min} до {max}."); } }
        static int ReadInt(string p, int min, int max) { while (true) { Console.Write(p); if (int.TryParse(Normalize(Console.ReadLine()), out int v) && v >= min && v <= max) return v; Console.WriteLine($"Від {min} до {max}."); } }
        static double ReadDouble(string p, double min, double max) { while (true) { Console.Write(p); if (double.TryParse(Normalize(Console.ReadLine()), out double v) && v >= min && v <= max) return v; Console.WriteLine($"Від {min} до {max}."); } }
        static int DistIndex(int[] dIds, int dCnt, int id) { for (int i = 0; i < dCnt; i++) if (dIds[i] == id) return i; return -1; }
        static string DistName(int[] dIds, string[] dNames, int dCnt, int id) { int i = DistIndex(dIds, dCnt, id); return i >= 0 ? dNames[i] : "(невідомий)"; }
        static int FindById(int[] ids, int cnt, int id) { for (int i = 0; i < cnt; i++) if (ids[i] == id) return i; return -1; }
        static bool ManageDistricts(string role, int[] dIds, string[] dNames, bool[] dAct, ref int dCnt, ref int nextD, int cap)
        {
            if (!IsAdmin(role)) return false;
            int op = ReadInt("1 — список | 2 — додати | 3 — вимкнути: ", 1, 3);
            if (op == 1) { for (int i = 0; i < dCnt; i++) Console.WriteLine($"{dIds[i],3} {Fit(dNames[i], 22)} {(dAct[i] ? "активний" : "вимкнений")}"); return false; }
            if (op == 2 && dCnt < cap) { dIds[dCnt] = nextD++; dNames[dCnt] = ReadText("Назва: ", 2, 40); dAct[dCnt] = true; dCnt++; Console.WriteLine("Додано."); return true; }
            if (op == 3) { int idx = DistIndex(dIds, dCnt, ReadInt("Код: ", 1, int.MaxValue)); if (idx >= 0 && dAct[idx]) { dAct[idx] = false; Console.WriteLine("Вимкнено."); return true; } }
            return false;
        }
        static bool AddListing(string role, int[] ids, string[] addr, int[] rm, double[] ar, int[] fl, double[] pr, DateTime[] dt, bool[] rn, int[] dId, ref int cnt, ref int nextId, int cap, int[] dIds, string[] dNames, bool[] dAct, int dCnt)
        {
            if (!IsAdmin(role) || cnt == cap) return false;
            for (int i = 0; i < dCnt; i++) if (dAct[i]) Console.WriteLine($"  {dIds[i]} — {dNames[i]}");
            int cD = ReadInt("Код району: ", 1, int.MaxValue); int dIdx = DistIndex(dIds, dCnt, cD);
            if (dIdx == -1 || !dAct[dIdx]) { Console.WriteLine("Район недоступний."); return false; }
            ids[cnt] = nextId++; addr[cnt] = ReadText("Адреса: ", 3, 60); rm[cnt] = ReadInt("Кімнат: ", 1, 10);
            ar[cnt] = ReadDouble("Площа: ", 10, 1000); fl[cnt] = ReadInt("Поверх: ", 1, 50); pr[cnt] = ReadDouble("Ціна: ", 0, 1000000);
            dt[cnt] = DateTime.Today; Console.Write("Здано (так/ні): "); rn[cnt] = Normalize(Console.ReadLine()).ToLower() == "так"; dId[cnt] = cD; cnt++;
            Console.WriteLine($"Додано оголошення №{ids[cnt - 1]}."); return true;
        }
        static void ShowListings(int[] ids, string[] addr, int[] rm, double[] ar, double[] pr, bool[] rn, int[] dId, int cnt, int[] dIds, string[] dNames, int dCnt)
        {
            if (cnt == 0) { Console.WriteLine("Записів поки немає."); return; }
            Console.WriteLine($"{"№",4} {Fit("Адреса", 24)} {"Кімн",5} {"Площа",7} {"Ціна, грн",11} {"Здано",6} {Fit("Район", 15)}\n" + new string('-', 78));
            for (int i = 0; i < cnt; i++) Console.WriteLine($"{ids[i],4} {Fit(addr[i], 24)} {rm[i],5} {ar[i],7:F1} {pr[i],11:F2} {(rn[i] ? "так" : "ні"),6} {Fit(DistName(dIds, dNames, dCnt, dId[i]), 15)}");
        }
        static void SearchListings(int[] ids, string[] addr, double[] pr, int[] dId, int cnt, int[] dIds, string[] dNames, int dCnt)
        {
            string q = ReadText("Запит: ", 1, 50);
            for (int i = 0; i < cnt; i++) { string dn = DistName(dIds, dNames, dCnt, dId[i]); if (addr[i].IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0 || dn.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0) Console.WriteLine($"{ids[i],4} {Fit(addr[i], 24)} {Fit(dn, 14)} {pr[i],10:F2}"); }
        }
        static bool EditListing(string role, int[] ids, string[] addr, double[] pr, int cnt)
        {
            if (!IsAdmin(role)) return false;
            int idx = FindById(ids, cnt, ReadInt("Номер: ", 1, int.MaxValue)); if (idx == -1) return false;
            Console.Write($"Ціна [{pr[idx]:F2}]: "); if (double.TryParse(Normalize(Console.ReadLine()), out double v) && v >= 0) { pr[idx] = v; Console.WriteLine("Оновлено."); return true; }
            return false;
        }
        static bool DeleteListing(string role, int[] ids, string[] addr, int[] rm, double[] ar, int[] fl, double[] pr, DateTime[] dt, bool[] rn, int[] dId, ref int cnt)
        {
            if (!IsAdmin(role)) return false;
            int idx = FindById(ids, cnt, ReadInt("Номер: ", 1, int.MaxValue)); if (idx == -1) return false;
            for (int i = idx; i < cnt - 1; i++) { ids[i] = ids[i + 1]; addr[i] = addr[i + 1]; rm[i] = rm[i + 1]; ar[i] = ar[i + 1]; fl[i] = fl[i + 1]; pr[i] = pr[i + 1]; dt[i] = dt[i + 1]; rn[i] = rn[i + 1]; dId[i] = dId[i + 1]; }
            cnt--; Console.WriteLine("Видалено."); return true;
        }
        static void RunPivot(int[] dId, int[] rm, double[] pr, int cnt, int[] dIds, string[] dNames, int dCnt)
        {
            double[,] grid = new double[dCnt, 4];
            for (int k = 0; k < cnt; k++) { int r = DistIndex(dIds, dCnt, dId[k]), c = rm[k] >= 4 ? 3 : rm[k] - 1; if (r >= 0) grid[r, c] += pr[k]; }
            for (int i = 0; i < dCnt; i++) Console.WriteLine($"{Fit(dNames[i], 16)}{grid[i, 0],8:F0}{grid[i, 1],8:F0}{grid[i, 2],8:F0}{grid[i, 3],8:F0}");
        }
        static void ShowSummary(int[] ids, double[] pr, double[] ar, int cnt) { if (cnt == 0) return; double s = 0; for (int i = 0; i < cnt; i++) s += pr[i] / ar[i]; Console.WriteLine($"Сер. ціна/м²: {s / cnt:F2} грн"); }
        static bool SeedAll(string role, int[] ids, string[] addr, int[] rm, double[] ar, int[] fl, double[] pr, DateTime[] dt, bool[] rn, int[] dId, ref int cnt, ref int nextId, int cap, int[] dIds, string[] dNames, bool[] dAct, ref int dCnt, ref int nextD, int dCap)
        {
            if (!IsAdmin(role)) return false;
            if (dCnt == 0) { string[] dn = { "Центр", "Новий район", "Боздош", "Шахта" }; for (int i = 0; i < 4; i++) { dIds[dCnt] = nextD++; dNames[dCnt] = dn[i]; dAct[dCnt] = true; dCnt++; } }
            string[] a = { "вул. Корзо, 14", "пр. Свободи, 28", "вул. Минайська, 19", "вул. Заньковецької, 7", "вул. Капушанська, 88" };
            int[] r = { 2, 1, 3, 2, 2 }, d = { 1, 2, 3, 2, 4 }; double[] s = { 54, 38.5, 76, 60, 49.5 }, p = { 16500, 11500, 21000, 15000, 13200 };
            for (int i = 0; i < 5 && cnt < cap; i++) { ids[cnt] = nextId++; addr[cnt] = a[i]; rm[cnt] = r[i]; ar[cnt] = s[i]; fl[cnt] = i + 1; pr[cnt] = p[i]; dt[cnt] = DateTime.Today; rn[cnt] = i % 2 == 1; dId[cnt] = d[i]; cnt++; }
            Console.WriteLine("Тестові дані додано."); return true;
        }
    }
}