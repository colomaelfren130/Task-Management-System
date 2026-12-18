namespace WinFormsTaskManagementSystem
{
    partial class MainMenu
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainMenu));
            menuStrip1 = new MenuStrip();
            toolStripMenuItem1 = new ToolStripMenuItem();
            mnuOpen = new ToolStripMenuItem();
            mnuSave = new ToolStripMenuItem();
            mnuExit = new ToolStripMenuItem();
            mnuAbout = new ToolStripMenuItem();
            helpToolStripMenuItem1 = new ToolStripMenuItem();
            settingsToolStripMenuItem = new ToolStripMenuItem();
            toolStrip1 = new ToolStrip();
            tsbAddTask = new ToolStripButton();
            tsbUpdateTask = new ToolStripButton();
            tsbDeleteTask = new ToolStripButton();
            tsbRefreshTask = new ToolStripButton();
            dgvTasks = new DataGridView();
            tslCount = new Label();
            label2 = new Label();
            lblTime = new Label();
            cboFilterCategory = new ComboBox();
            label3 = new Label();
            txtSearch = new TextBox();
            label4 = new Label();
            tslStatus = new Label();
            label1 = new Label();
            tmr_Clock_Tick = new System.Windows.Forms.Timer(components);
            pictureBox1 = new PictureBox();
            menuStrip1.SuspendLayout();
            toolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTasks).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { toolStripMenuItem1, mnuAbout, helpToolStripMenuItem1 });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(882, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.DropDownItems.AddRange(new ToolStripItem[] { mnuOpen, mnuSave, mnuExit });
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(46, 24);
            toolStripMenuItem1.Text = "&File";
            // 
            // mnuOpen
            // 
            mnuOpen.DisplayStyle = ToolStripItemDisplayStyle.Text;
            mnuOpen.Name = "mnuOpen";
            mnuOpen.ShortcutKeys = Keys.Control | Keys.O;
            mnuOpen.Size = new Size(181, 26);
            mnuOpen.Text = "&Open";
            // 
            // mnuSave
            // 
            mnuSave.Name = "mnuSave";
            mnuSave.ShortcutKeys = Keys.Control | Keys.S;
            mnuSave.Size = new Size(181, 26);
            mnuSave.Text = "&Save";
            // 
            // mnuExit
            // 
            mnuExit.Name = "mnuExit";
            mnuExit.ShortcutKeys = Keys.Control | Keys.X;
            mnuExit.Size = new Size(181, 26);
            mnuExit.Text = "Exit";
            // 
            // mnuAbout
            // 
            mnuAbout.Name = "mnuAbout";
            mnuAbout.Size = new Size(64, 24);
            mnuAbout.Text = "&About";
            // 
            // helpToolStripMenuItem1
            // 
            helpToolStripMenuItem1.DropDownItems.AddRange(new ToolStripItem[] { settingsToolStripMenuItem });
            helpToolStripMenuItem1.Name = "helpToolStripMenuItem1";
            helpToolStripMenuItem1.Size = new Size(55, 24);
            helpToolStripMenuItem1.Text = "&Help";
            // 
            // settingsToolStripMenuItem
            // 
            settingsToolStripMenuItem.Name = "settingsToolStripMenuItem";
            settingsToolStripMenuItem.Size = new Size(145, 26);
            settingsToolStripMenuItem.Text = "&Settings";
            // 
            // toolStrip1
            // 
            toolStrip1.ImageScalingSize = new Size(20, 20);
            toolStrip1.Items.AddRange(new ToolStripItem[] { tsbAddTask, tsbUpdateTask, tsbDeleteTask, tsbRefreshTask });
            toolStrip1.Location = new Point(0, 28);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(882, 27);
            toolStrip1.TabIndex = 1;
            toolStrip1.Text = "toolStrip1";
            // 
            // tsbAddTask
            // 
            tsbAddTask.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbAddTask.Image = (Image)resources.GetObject("tsbAddTask.Image");
            tsbAddTask.ImageTransparentColor = Color.Magenta;
            tsbAddTask.Name = "tsbAddTask";
            tsbAddTask.Size = new Size(72, 24);
            tsbAddTask.Text = "&Add Task";
            tsbAddTask.Click += tsbAddTask_Click;
            // 
            // tsbUpdateTask
            // 
            tsbUpdateTask.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbUpdateTask.Image = (Image)resources.GetObject("tsbUpdateTask.Image");
            tsbUpdateTask.ImageTransparentColor = Color.Magenta;
            tsbUpdateTask.Name = "tsbUpdateTask";
            tsbUpdateTask.Size = new Size(93, 24);
            tsbUpdateTask.Text = "&Update Task";
            // 
            // tsbDeleteTask
            // 
            tsbDeleteTask.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbDeleteTask.Image = (Image)resources.GetObject("tsbDeleteTask.Image");
            tsbDeleteTask.ImageTransparentColor = Color.Magenta;
            tsbDeleteTask.Name = "tsbDeleteTask";
            tsbDeleteTask.Size = new Size(88, 24);
            tsbDeleteTask.Text = "&Delete Task";
            // 
            // tsbRefreshTask
            // 
            tsbRefreshTask.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbRefreshTask.Image = (Image)resources.GetObject("tsbRefreshTask.Image");
            tsbRefreshTask.ImageTransparentColor = Color.Magenta;
            tsbRefreshTask.Name = "tsbRefreshTask";
            tsbRefreshTask.Size = new Size(93, 24);
            tsbRefreshTask.Text = "&Refresh Task";
            tsbRefreshTask.Click += tsbRefreshTask_Click;
            // 
            // dgvTasks
            // 
            dgvTasks.AllowUserToAddRows = false;
            dgvTasks.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvTasks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTasks.BackgroundColor = SystemColors.ActiveCaption;
            dgvTasks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTasks.Location = new Point(6, 129);
            dgvTasks.MultiSelect = false;
            dgvTasks.Name = "dgvTasks";
            dgvTasks.ReadOnly = true;
            dgvTasks.RowHeadersWidth = 51;
            dgvTasks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTasks.Size = new Size(864, 258);
            dgvTasks.TabIndex = 2;
            // 
            // tslCount
            // 
            tslCount.AutoSize = true;
            tslCount.Location = new Point(106, 403);
            tslCount.Name = "tslCount";
            tslCount.Size = new Size(17, 20);
            tslCount.TabIndex = 4;
            tslCount.Text = "0";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(677, 524);
            label2.Name = "label2";
            label2.Size = new Size(49, 20);
            label2.TabIndex = 5;
            label2.Text = "Time: ";
            // 
            // lblTime
            // 
            lblTime.AutoSize = true;
            lblTime.Location = new Point(732, 524);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(63, 20);
            lblTime.TabIndex = 6;
            lblTime.Text = "00:00:00";
            // 
            // cboFilterCategory
            // 
            cboFilterCategory.BackColor = SystemColors.Window;
            cboFilterCategory.FormattingEnabled = true;
            cboFilterCategory.Location = new Point(148, 73);
            cboFilterCategory.Name = "cboFilterCategory";
            cboFilterCategory.Size = new Size(151, 28);
            cboFilterCategory.TabIndex = 7;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 76);
            label3.Name = "label3";
            label3.Size = new Size(113, 20);
            label3.TabIndex = 8;
            label3.Text = "Filter by Status: ";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(422, 73);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(225, 27);
            txtSearch.TabIndex = 9;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(356, 76);
            label4.Name = "label4";
            label4.Size = new Size(60, 20);
            label4.TabIndex = 10;
            label4.Text = "Search: ";
            // 
            // tslStatus
            // 
            tslStatus.AutoSize = true;
            tslStatus.Location = new Point(38, 485);
            tslStatus.Name = "tslStatus";
            tslStatus.Size = new Size(0, 20);
            tslStatus.TabIndex = 11;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 403);
            label1.Name = "label1";
            label1.Size = new Size(94, 20);
            label1.TabIndex = 12;
            label1.Text = "No. of Tasks: ";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.task_icon_1024;
            pictureBox1.Location = new Point(801, 58);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(60, 60);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 13;
            pictureBox1.TabStop = false;
            // 
            // MainMenu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientActiveCaption;
            ClientSize = new Size(882, 553);
            Controls.Add(pictureBox1);
            Controls.Add(label1);
            Controls.Add(tslStatus);
            Controls.Add(label4);
            Controls.Add(txtSearch);
            Controls.Add(label3);
            Controls.Add(cboFilterCategory);
            Controls.Add(lblTime);
            Controls.Add(label2);
            Controls.Add(tslCount);
            Controls.Add(dgvTasks);
            Controls.Add(toolStrip1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "MainMenu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Main Menu";
            FormClosing += MainMenu_FormClosing;
            Load += Form1_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTasks).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem toolStripMenuItem1;
        private ToolStripMenuItem mnuAbout;
        private ToolStripMenuItem mnuOpen;
        private ToolStripMenuItem mnuSave;
        private ToolStripMenuItem mnuExit;
        private ToolStripMenuItem helpToolStripMenuItem1;
        private ToolStripMenuItem settingsToolStripMenuItem;
        private ToolStrip toolStrip1;
        private ToolStripButton tsbAddTask;
        private ToolStripButton tsbUpdateTask;
        private ToolStripButton tsbDeleteTask;
        private ToolStripButton tsbRefreshTask;
        private DataGridView dgvTasks;
        private Label tslCount;
        private Label label2;
        private Label lblTime;
        private ComboBox cboFilterCategory;
        private Label label3;
        private TextBox txtSearch;
        private Label label4;
        private Label tslStatus;
        private Label label1;
        private System.Windows.Forms.Timer tmr_Clock_Tick;
        private PictureBox pictureBox1;
    }
}
