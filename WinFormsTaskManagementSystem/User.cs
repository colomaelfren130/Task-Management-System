using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormsTaskManagementSystem
{
    public class User
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public string Username { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public string Salt { get; set; } = "";

        public DateTime DateCreated { get; set; } = DateTime.Now;
    }

}
