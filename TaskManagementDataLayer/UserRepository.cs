using System;
using System.Collections.Generic;
using System.Text;

using System.Text.Json;

namespace TaskManagementDataLayer
{


    public class UserRepository
    {
        private readonly string _filePath;
        private readonly List<UserData> _users;

        public UserRepository(string filePath = null)
        {
            _filePath = filePath ?? Path.Combine(AppContext.BaseDirectory, "users.json");
            _users = Load();
        }


        public int Count
        {
            get { return _users.Count; }

        }

        public UserData GetByUsername(string username)
        {
            return _users.FirstOrDefault(u =>
                string.Equals(u.Username, username, StringComparison.OrdinalIgnoreCase));
        }

        public bool Add(UserData user)
        {
            if (user == null || GetByUsername(user.Username) != null)
            {
                return false;   
            }

            _users.Add(user);
            Save();
            return true;


        }
       
        private List<UserData> Load()
        {
            if (!File.Exists(_filePath))
            {
                return new List<UserData>();

            }

            string json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<UserData>>(json) ?? new List<UserData>();
        }

            

        private void Save()
        {
            string json = JsonSerializer.Serialize(_users, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_filePath, json);
        }
    }
}