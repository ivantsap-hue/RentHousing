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

            const int UserCap = 50;
            int[] userIds = new int[UserCap];
            string[] logins = new string[UserCap];
            int[] hashes = new int[UserCap];
            string[] fullNames = new string[UserCap];
            string[] roles = new string[UserCap];
            bool[] userActive = new bool[UserCap];
            int userCount = 0, nextUserId = 1;

            EnsureDefaultAdmin(userIds, logins, hashes, fullNames, roles, userActive, ref userCount, ref nextUserId);

            bool appRunning = true;
            while (appRunning)
            {
                Console.WriteLine("=== Оренда житла — Авторизація ===");
                Console.WriteLine("1 — увійти | 2 — зареєструватися | 0 — вихід");
                Console.Write("Вибір: ");
                string authChoice = Normalize(Console.ReadLine());
                Console.WriteLine();

                if (authChoice == "0") { appRunning = false; break; }
                if (authChoice == "2") { RegisterUser(userIds, logins, hashes, fullNames, roles, userActive, ref userCount, ref nextUserId, UserCap); continue; }
                if (authChoice != "1") { Console.WriteLine("Невідомий пункт.\n"); continue; }

                int currentUser = LoginUser(logins, hashes, userActive, userCount);
                if (currentUser == -1) continue;

                Console.WriteLine($"\nВітаємо, {fullNames[currentUser]} (роль: {roles[currentUser]})! Доступ до меню відкрито.\n");
            }
        }

        static string Normalize(string s) { if (s == null) return ""; string r = s.Trim(); while (r.Contains("  ")) r = r.Replace("  ", " "); return r; }

        static string ReadText(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string val = Normalize(Console.ReadLine());
                if (val.Length >= min && val.Length <= max) return val;
                Console.WriteLine($"Довжина має бути від {min} до {max} символів.");
            }
        }

        static void EnsureDefaultAdmin(int[] uIds, string[] logins, int[] hashes, string[] names, string[] roles, bool[] act, ref int uCnt, ref int nextU)
        {
            if (uCnt > 0) return;
            uIds[0] = nextU++; logins[0] = "admin"; hashes[0] = PasswordHash("admin123");
            names[0] = "Головний Адміністратор"; roles[0] = "адміністратор"; act[0] = true; uCnt = 1;
        }

        static int PasswordHash(string password)
        {
            int hash = 7;
            for (int i = 0; i < password.Length; i++) hash = hash * 31 + (int)password[i];
            return hash;
        }

        static string ReadPassword(string prompt)
        {
            Console.Write(prompt);
            string password = "";
            while (true)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.Enter) { Console.WriteLine(); return password; }
                if (key.Key == ConsoleKey.Backspace) { if (password.Length > 0) { password = password.Substring(0, password.Length - 1); Console.Write("\b \b"); } continue; }
                if (!char.IsControl(key.KeyChar)) { password += key.KeyChar; Console.Write("*"); }
            }
        }

        static bool RegisterUser(int[] uIds, string[] logins, int[] hashes, string[] names, string[] roles, bool[] act, ref int uCnt, ref int nextU, int cap)
        {
            if (uCnt == cap) { Console.WriteLine("Ліміт користувачів вичерпано."); return false; }
            string login = ReadText("Логін (3–20 символів): ", 3, 20);
            for (int i = 0; i < uCnt; i++)
                if (logins[i].Equals(login, StringComparison.OrdinalIgnoreCase)) { Console.WriteLine("Такий логін уже зайнятий.\n"); return false; }

            string pass = ReadPassword("Пароль (мін. 4 символи): ");
            if (pass.Length < 4) { Console.WriteLine("Пароль закороткий.\n"); return false; }

            string fullName = ReadText("Прізвище та ім'я: ", 2, 40);
            uIds[uCnt] = nextU++; logins[uCnt] = login; hashes[uCnt] = PasswordHash(pass);
            names[uCnt] = fullName; roles[uCnt] = "користувач"; act[uCnt] = true; uCnt++;
            Console.WriteLine($"Користувача «{login}» створено з роллю «користувач».\n");
            return true;
        }

        static int LoginUser(string[] logins, int[] hashes, bool[] act, int uCnt)
        {
            string login = ReadText("Логін: ", 1, 20);
            string pass = ReadPassword("Пароль: ");
            int hash = PasswordHash(pass);
            for (int i = 0; i < uCnt; i++)
                if (logins[i].Equals(login, StringComparison.OrdinalIgnoreCase) && hashes[i] == hash && act[i]) return i;

            Console.WriteLine("Неправильний логін або пароль.\n");
            return -1;
        }
    }
}