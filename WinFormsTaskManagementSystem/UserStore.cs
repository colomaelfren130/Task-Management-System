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
     
        public static string? CurrentUsername { get; private set; }
        public static string? CurrentFullName { get; private set; }

       
        public static bool LogoutRequested { get; set; }

     

        public static bool UsernameExists(string username)
        {
            using var db = new AppDbContext();
            
            return db.Users.Any(u => u.Username == username);
        }

        public static void Register(string fullName, string username, string password)
        {
            using var db = new AppDbContext();

            if (db.Users.Any(u => u.Username == username))
                throw new InvalidOperationException("That username is already taken.");

            byte[] salt = RandomNumberGenerator.GetBytes(16);

            db.Users.Add(new User
            {
             
                FullName = fullName,
                Username = username,
                Salt = Convert.ToBase64String(salt),
                PasswordHash = HashPassword(password, salt),
                DateCreated = DateTime.Now
            });

            db.SaveChanges();
        }



        public static bool Login(string username, string password)
        {
            using var db = new AppDbContext();

            User? user = db.Users.FirstOrDefault(u => u.Username == username);
            if (user == null) return false;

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

     

        private static string HashPassword(string password, byte[] salt)
        {
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, 100_000, HashAlgorithmName.SHA256, 32);
            return Convert.ToBase64String(hash);
        }
    }
}