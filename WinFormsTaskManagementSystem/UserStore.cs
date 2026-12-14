using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace WinFormsTaskManagementSystem
{
    public static class UserStore
    {
        // users.json lives in the user's AppData folder, so it survives rebuilds and Clean Solution.
        // Example: C:\Users\<you>\AppData\Roaming\TaskManagementSystem\users.json
        private static readonly string folderPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "TaskManagementSystem");
        private static readonly string filePath = Path.Combine(folderPath, "users.json");

        // Who is logged in right now (MainForm can read these)
        public static string? CurrentUsername { get; private set; }
        public static string? CurrentFullName { get; private set; }

        // Set to true by MainForm's Logout so Program.cs knows to show the login form again
        public static bool LogoutRequested { get; set; }

        // ---------- JSON: load and save (same pattern as your task file) ----------

        public static string GetFilePath() => filePath;

        public static List<User> LoadUsers()
        {
            if (!File.Exists(filePath)) return new List<User>();   // first run: no users yet

            string json = File.ReadAllText(filePath);
            List<User>? loaded = JsonSerializer.Deserialize<List<User>>(json);
            return loaded ?? new List<User>();
        }

        private static void SaveUsers(List<User> users)
        {
            Directory.CreateDirectory(folderPath);                 // does nothing if it already exists
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(users, options);
            File.WriteAllText(filePath, json);
        }

        // ---------- Sign up ----------

        public static bool UsernameExists(string username)
        {
            return LoadUsers().Any(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
        }

        public static void Register(string fullName, string username, string password)
        {
            List<User> users = LoadUsers();

            if (users.Any(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("That username is already taken.");

            byte[] salt = RandomNumberGenerator.GetBytes(16);      // random "extra ingredient"

            users.Add(new User
            {
                Id = users.Count == 0 ? 1 : users.Max(u => u.Id) + 1,   // highest Id + 1, like your tasks
                FullName = fullName,
                Username = username,
                Salt = Convert.ToBase64String(salt),
                PasswordHash = HashPassword(password, salt),
                DateCreated = DateTime.Now
            });

            SaveUsers(users);
        }

        // ---------- Login ----------

        public static bool Login(string username, string password)
        {
            User? user = LoadUsers().FirstOrDefault(
                u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));

            if (user == null) return false;

            // Scramble the typed password the same way, then compare with the saved scramble
            byte[] salt = Convert.FromBase64String(user.Salt);
            byte[] attempt = Convert.FromBase64String(HashPassword(password, salt));
            byte[] saved = Convert.FromBase64String(user.PasswordHash);

            if (!CryptographicOperations.FixedTimeEquals(attempt, saved)) return false;

            CurrentUsername = user.Username;
            CurrentFullName = user.FullName;
            return true;
        }

        public static void Logout()
        {
            CurrentUsername = null;
            CurrentFullName = null;
        }

        // ---------- Password scrambling ----------

        private static string HashPassword(string password, byte[] salt)
        {
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, 100_000, HashAlgorithmName.SHA256, 32);
            return Convert.ToBase64String(hash);
        }
    }

}
