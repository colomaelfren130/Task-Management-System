using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace WinFormsTaskManagementSystem
{
    public class TaskItem
    {
        public int Id { get; set; }
        public DateTime Date { get; set; } = DateTime.Today;
        public string Description { get; set; } = "";
        public string Category { get; set; } = "";
        public string Notes { get; set; } = "";
    }
    
       
}
