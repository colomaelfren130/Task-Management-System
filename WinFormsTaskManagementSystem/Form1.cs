using System.Text.Json;

namespace WinFormsTaskManagementSystem
{
    public partial class MainMenu : Form
    {
        private readonly List<TaskItem> tasks = new();
        private string? currentFile = null;
        private bool isDirty = false;

        public MainMenu()
        {
            InitializeComponent();

            cboFilterCategory.Items.Add("All");
            cboFilterCategory.Items.AddRange(AddTaskForm.Categories);
            cboFilterCategory.SelectedIndex = 0;

           
            tsbUpdateTask.Click += EditTask;
            tsbDeleteTask.Click += DeleteTask;
            tsbSaveTask.Click += SaveFile;
            mnuOpen.Click += OpenFile;
            mnuSave.Click += SaveFile;
            mnuAbout.Click += ShowAbout;
            mnuExit.Click += (s, e) => Close();

            cboFilterCategory.SelectedIndexChanged += (s, e) => RefreshGrid();
            txtSearch.TextChanged += (s, e) => RefreshGrid();

            RefreshGrid();
            UpdateTitle();
            
            tmr_Clock_Tick.Tick -= tmrClock_Tick;
            tmr_Clock_Tick.Tick -= tmrClock_Tick1;
            tmr_Clock_Tick.Tick += tmrClock_Tick;    

            tmr_Clock_Tick.Interval = 1000;          
            tmr_Clock_Tick.Start();                 

            ShowTime();            
            
        }




        private void MainMenu_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult answer = MessageBox.Show(
               "Do you really want to exit?",
               "Confirm Exit",
               MessageBoxButtons.YesNo,
               MessageBoxIcon.Question);

            if (answer == DialogResult.No)
            {
                e.Cancel = true;
            }

        }

        private void OpenFile(object? sender, EventArgs e)
        {
            if (!ConfirmDiscardOrSave()) return;

            using OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*";
            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                string json = File.ReadAllText(dialog.FileName);
                List<TaskItem>? loaded = JsonSerializer.Deserialize<List<TaskItem>>(json);

                tasks.Clear();
                if (loaded != null) tasks.AddRange(loaded);

                currentFile = dialog.FileName;
                isDirty = false;

                UpdateTitle();
                RefreshGrid();  
                tslStatus.Text = $"Opened {tasks.Count} task(s).";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not open the file.\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ConfirmDiscardOrSave()
        {
            if (!isDirty) return true;

            DialogResult answer = MessageBox.Show(
                "You have unsaved changes. Save them first?", "Unsaved Changes",
                MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);

            if (answer == DialogResult.Yes) return SaveToCurrent();
            if (answer == DialogResult.No) return true;
            return false;
        }

        private void AddTask(object? sender, EventArgs e)
        {
            using (AddTaskForm form = new AddTaskForm())
            {
                if (form.ShowDialog(this) != DialogResult.OK) return;

                TaskItem newTask = form.GetTask();
                newTask.Id = tasks.Count == 0 ? 1 : tasks.Max(x => x.Id) + 1;
                tasks.Add(newTask);
            }
            MarkDirty();
            RefreshGrid();
            tslStatus.Text = "Task added.";
        }

        private void EditTask(object? sender, EventArgs e)
        {
            TaskItem? selected = dgvTasks.CurrentRow?.DataBoundItem as TaskItem;
            if (selected == null)
            {
                MessageBox.Show("Select a task to edit.", "Edit",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (AddTaskForm form = new AddTaskForm(selected))
            {
                
                if (form.ShowDialog(this) != DialogResult.OK) return;
            }
            MarkDirty();
            RefreshGrid();
            tslStatus.Text = "Task updated.";
        }

        private void DeleteTask(object? sender, EventArgs e)
        {
            TaskItem? selected = dgvTasks.CurrentRow?.DataBoundItem as TaskItem;
            if (selected == null)
            {
                MessageBox.Show("Select a task to delete.", "Delete",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult answer = MessageBox.Show(
                $"Delete \"{selected.Description}\"?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            tasks.Remove(selected);
            MarkDirty();
            RefreshGrid();
            tslStatus.Text = "Task deleted.";
        }

        private void SaveFile(object? sender, EventArgs e)
        {
            SaveToCurrent();
        }

        private bool SaveToCurrent()
        {
            if (currentFile == null) return SaveAs();
            return WriteFile(currentFile);
        }

        private bool SaveAs()
        {
            using SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*";
            dialog.FileName = "Tasks.json";
            if (dialog.ShowDialog(this) != DialogResult.OK) return false;   

            return WriteFile(dialog.FileName);
        }

        private bool WriteFile(string path)
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(tasks, options);
                File.WriteAllText(path, json);

                currentFile = path;
                isDirty = false;           
                UpdateTitle();
                tslStatus.Text = $"Saved {tasks.Count} task(s) to {Path.GetFileName(path)}.";
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not save the file.\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void ShowAbout(object? sender, EventArgs e)
        {
            MessageBox.Show(
                "Task Management System by: Elfren Coloma",
                "About", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void UpdateSummary()
        {
            var shown = dgvTasks.DataSource as List<TaskItem> ?? new List<TaskItem>();
            tslCount.Text = $"{tasks.Count} records";
        }

        private void RefreshGrid()
        {
            IEnumerable<TaskItem> query = tasks;

          
            if (cboFilterCategory.SelectedIndex > 0)
                query = query.Where(x => x.Category == cboFilterCategory.Text);

          
            string term = txtSearch.Text.Trim();
            if (term != "")
                query = query.Where(x =>
                    x.Description.Contains(term, StringComparison.OrdinalIgnoreCase));

        
            List<TaskItem> shown = query
                .OrderByDescending(x => x.Date)
                .ToList();

            dgvTasks.DataSource = shown;
            ConfigureColumns();
            UpdateSummary();
        }

        private void ConfigureColumns()
        {
            if (dgvTasks.Columns.Count == 0) return;

            if (dgvTasks.Columns["Id"] is DataGridViewColumn id) id.Visible = false;

            if (dgvTasks.Columns["Date"] is DataGridViewColumn date)
                date.DefaultCellStyle.Format = "MM/dd/yyyy";

           
            if (dgvTasks.Columns["Notes"] is DataGridViewColumn notes)
            {
                notes.Visible = true;
                notes.HeaderText = "Notes";
                notes.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
        }

        private void MarkDirty()
        {
            isDirty = true;
            UpdateTitle();
        }

        private void UpdateTitle()
        {
            string name = currentFile == null ? "Untitled" : Path.GetFileName(currentFile);
            this.Text = "Task Management System - " + name + (isDirty ? "*" : "");
        }

       
        private void tsbAddTask_Click(object sender, EventArgs e)
        {
            AddTask(sender, e);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ShowTime();
        }

        private void tmrClock_Tick(object sender, EventArgs e)
        {
            ShowTime();
        }

        private void ShowTime()
        {
            lblTime.Text = DateTime.Now.ToString("hh:mm:ss tt");
        }

        private void tmrClock_Tick1(object sender, EventArgs e)
        {
            ShowTime();
        }

    }
}