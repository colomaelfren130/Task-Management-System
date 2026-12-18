using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsTaskManagementSystem
{
    
    public partial class AddTaskForm : Form
    {
        public static readonly string[] Categories =
            { "Done", "Pending", "Planned", "On Hold", "Ongoing", "Others" };

        private readonly TaskItem tasks;

        public AddTaskForm(TaskItem? existing = null)
        {
            InitializeComponent();

            cboCategory.Items.AddRange(Categories);
            cboCategory.SelectedIndex = 0;

            if (existing == null)
            {
                tasks = new TaskItem();
                this.Text = "Add Task";
            }
            else
            {
                tasks = existing;
                this.Text = "Edit Task";

                dtpDate.Value = existing.Date;
                txtDescription.Text = existing.Description;
                cboCategory.SelectedItem = existing.Category;
                txtNotes.Text = existing.Notes;
            }
        }

        public TaskItem GetTask() => tasks;

        private bool ValidateInput()
        {
            errorProvider.Clear();
            bool ok = true;

            if (string.IsNullOrWhiteSpace(txtDescription.Text))
            {
                errorProvider.SetError(txtDescription, "Task Name is required.");
                ok = false;
            }
            if (cboCategory.SelectedIndex < 0)
            {
                errorProvider.SetError(cboCategory, "Please choose a category.");
                ok = false;
            }

            return ok;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;     

            tasks.Date = dtpDate.Value.Date;
            tasks.Description = txtDescription.Text.Trim();
            tasks.Category = cboCategory.Text;
            tasks.Notes = txtNotes.Text.Trim();

            this.DialogResult = DialogResult.OK;   
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void AddTaskForm_Load(object sender, EventArgs e)
        {

        }
    }
}