using System.Text.Json;

namespace WinFormsTaskManagementSystem
{
    public partial class MainMenu : Form
    {

        private List<TaskItem> tasks = new();

        public MainMenu()
        {
            InitializeComponent();

            cboFilterCategory.Items.Add("All");
            cboFilterCategory.Items.AddRange(AddTaskForm.Categories);
            cboFilterCategory.SelectedIndex = 0;

            tsbUpdateTask.Click += EditTask;
            tsbDeleteTask.Click += DeleteTask;
            mnuAbout.Click += ShowAbout;
            mnuExit.Click += (s, e) => Close();

            cboFilterCategory.SelectedIndexChanged += (s, e) => RefreshGrid();
            txtSearch.TextChanged += (s, e) => RefreshGrid();

            LoadTasks();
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


        private void LoadTasks()
        {
            try
            {
                using var db = new AppDbContext();
                tasks = db.Tasks.ToList();
            }
            catch (Exception ex)
            {
                tasks = new List<TaskItem>();
                MessageBox.Show("Could not load the tasks.\n" + (ex.InnerException?.Message ?? ex.Message),
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private bool RunDb(Action<AppDbContext> change)
        {
            try
            {
                using var db = new AppDbContext();
                change(db);
                db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not save the change.\n" + (ex.InnerException?.Message ?? ex.Message),
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }



        private void AddTask(object? sender, EventArgs e)
        {
            TaskItem newTask;
            using (AddTaskForm form = new AddTaskForm())
            {
                if (form.ShowDialog(this) != DialogResult.OK) return;
                newTask = form.GetTask();
            }

            if (!RunDb(db => db.Tasks.Add(newTask))) return;

            LoadTasks();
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

            TaskItem updated;
            using (AddTaskForm form = new AddTaskForm(selected))
            {
                if (form.ShowDialog(this) != DialogResult.OK) return;
                updated = form.GetTask();
            }

            bool saved = RunDb(db => db.Tasks.Update(updated));   

            LoadTasks();
            RefreshGrid();
            if (saved) tslStatus.Text = "Task updated.";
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

            if (!RunDb(db => db.Tasks.Remove(selected))) return;

            LoadTasks();
            RefreshGrid();
            tslStatus.Text = "Task deleted.";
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
            tslCount.Text = $"{shown.Count} of {tasks.Count} records";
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

        private void UpdateTitle()
        {
            string who = UserStore.CurrentFullName ?? "";
            this.Text = who == "" ? "Task Management System" : "Task Management System - " + who;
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

        private void tsbRefreshTask_Click(object sender, EventArgs e)
        {
            LoadTasks();
            RefreshGrid();
            tslStatus.Text = "Tasks refreshed.";
        }
    }
}
