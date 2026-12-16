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

            Console.WriteLine($"Створено початкового адміністратора: логін «{logins[0]}», відбиток пароля = {hashes[0]}");
            string testPass = ReadPassword("Перевірка прихованого введення пароля (введіть пароль): ");
            Console.WriteLine($"Обчислений відбиток введеного пароля: {PasswordHash(testPass)}");
        }

        static void EnsureDefaultAdmin(int[] uIds, string[] logins, int[] hashes, string[] names, string[] roles, bool[] act, ref int uCnt, ref int nextU)
        {
            if (uCnt > 0) return;
            uIds[0] = nextU++;
            logins[0] = "admin";
            hashes[0] = PasswordHash("admin123");
            names[0] = "Головний Адміністратор";
            roles[0] = "адміністратор";
            act[0] = true;
            uCnt = 1;
        }

        static int PasswordHash(string password)
        {
            int hash = 7;
            for (int i = 0; i < password.Length; i++)
                hash = hash * 31 + (int)password[i];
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
                if (key.Key == ConsoleKey.Backspace)
                {
                    if (password.Length > 0)
                    {
                        password = password.Substring(0, password.Length - 1);
                        Console.Write("\b \b");
                    }
                    continue;
                }
                if (!char.IsControl(key.KeyChar))
                {
                    password += key.KeyChar;
                    Console.Write("*");
                }
            }
        }
    }
}