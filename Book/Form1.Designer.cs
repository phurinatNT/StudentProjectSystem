namespace Book
{
    partial class Form1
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
            panelSidebar = new Panel();
            btnSearch = new Button();
            btnBorrowing = new Button();
            btnProjects = new Button();
            btnMembers = new Button();
            btnCreators = new Button();
            btnTeachers = new Button();
            btnCategories = new Button();
            btnDashboard = new Button();
            lblSystemName = new Label();
            panelTop = new Panel();
            lblPageTitle = new Label();
            panelContent = new Panel();
            panelSidebar.SuspendLayout();
            panelTop.SuspendLayout();
            SuspendLayout();
            // 
            // panelSidebar
            // 
            panelSidebar.BackColor = Color.FromArgb(31, 41, 55);
            panelSidebar.Controls.Add(btnSearch);
            panelSidebar.Controls.Add(btnBorrowing);
            panelSidebar.Controls.Add(btnProjects);
            panelSidebar.Controls.Add(btnMembers);
            panelSidebar.Controls.Add(btnCreators);
            panelSidebar.Controls.Add(btnTeachers);
            panelSidebar.Controls.Add(btnCategories);
            panelSidebar.Controls.Add(btnDashboard);
            panelSidebar.Controls.Add(lblSystemName);
            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Location = new Point(0, 0);
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Size = new Size(250, 800);
            panelSidebar.TabIndex = 0;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(55, 65, 81);
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(16, 464);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(218, 42);
            btnSearch.TabIndex = 8;
            btnSearch.Text = "ค้นหา";
            btnSearch.UseVisualStyleBackColor = false;
            // 
            // btnBorrowing
            // 
            btnBorrowing.BackColor = Color.FromArgb(55, 65, 81);
            btnBorrowing.FlatAppearance.BorderSize = 0;
            btnBorrowing.FlatStyle = FlatStyle.Flat;
            btnBorrowing.ForeColor = Color.White;
            btnBorrowing.Location = new Point(16, 416);
            btnBorrowing.Name = "btnBorrowing";
            btnBorrowing.Size = new Size(218, 42);
            btnBorrowing.TabIndex = 7;
            btnBorrowing.Text = "ยืม-คืนโครงงาน";
            btnBorrowing.UseVisualStyleBackColor = false;
            // 
            // btnProjects
            // 
            btnProjects.BackColor = Color.FromArgb(55, 65, 81);
            btnProjects.FlatAppearance.BorderSize = 0;
            btnProjects.FlatStyle = FlatStyle.Flat;
            btnProjects.ForeColor = Color.White;
            btnProjects.Location = new Point(16, 368);
            btnProjects.Name = "btnProjects";
            btnProjects.Size = new Size(218, 42);
            btnProjects.TabIndex = 6;
            btnProjects.Text = "ข้อมูลโครงงาน";
            btnProjects.UseVisualStyleBackColor = false;
            // 
            // btnMembers
            // 
            btnMembers.BackColor = Color.FromArgb(55, 65, 81);
            btnMembers.FlatAppearance.BorderSize = 0;
            btnMembers.FlatStyle = FlatStyle.Flat;
            btnMembers.ForeColor = Color.White;
            btnMembers.Location = new Point(16, 320);
            btnMembers.Name = "btnMembers";
            btnMembers.Size = new Size(218, 42);
            btnMembers.TabIndex = 5;
            btnMembers.Text = "ข้อมูลสมาชิก";
            btnMembers.UseVisualStyleBackColor = false;
            // 
            // btnCreators
            // 
            btnCreators.BackColor = Color.FromArgb(55, 65, 81);
            btnCreators.FlatAppearance.BorderSize = 0;
            btnCreators.FlatStyle = FlatStyle.Flat;
            btnCreators.ForeColor = Color.White;
            btnCreators.Location = new Point(16, 272);
            btnCreators.Name = "btnCreators";
            btnCreators.Size = new Size(218, 42);
            btnCreators.TabIndex = 4;
            btnCreators.Text = "ผู้จัดทำโครงงาน";
            btnCreators.UseVisualStyleBackColor = false;
            // 
            // btnTeachers
            // 
            btnTeachers.BackColor = Color.FromArgb(55, 65, 81);
            btnTeachers.FlatAppearance.BorderSize = 0;
            btnTeachers.FlatStyle = FlatStyle.Flat;
            btnTeachers.ForeColor = Color.White;
            btnTeachers.Location = new Point(16, 224);
            btnTeachers.Name = "btnTeachers";
            btnTeachers.Size = new Size(218, 42);
            btnTeachers.TabIndex = 3;
            btnTeachers.Text = "ข้อมูลอาจารย์";
            btnTeachers.UseVisualStyleBackColor = false;
            // 
            // btnCategories
            // 
            btnCategories.BackColor = Color.FromArgb(55, 65, 81);
            btnCategories.FlatAppearance.BorderSize = 0;
            btnCategories.FlatStyle = FlatStyle.Flat;
            btnCategories.ForeColor = Color.White;
            btnCategories.Location = new Point(16, 176);
            btnCategories.Name = "btnCategories";
            btnCategories.Size = new Size(218, 42);
            btnCategories.TabIndex = 2;
            btnCategories.Text = "ข้อมูลหมวดหมู่";
            btnCategories.UseVisualStyleBackColor = false;
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.FromArgb(37, 99, 235);
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.ForeColor = Color.White;
            btnDashboard.Location = new Point(16, 128);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(218, 42);
            btnDashboard.TabIndex = 1;
            btnDashboard.Text = "หน้าหลัก";
            btnDashboard.UseVisualStyleBackColor = false;
            // 
            // lblSystemName
            // 
            lblSystemName.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblSystemName.ForeColor = Color.White;
            lblSystemName.Location = new Point(16, 20);
            lblSystemName.Name = "lblSystemName";
            lblSystemName.Size = new Size(218, 95);
            lblSystemName.TabIndex = 0;
            lblSystemName.Text = "Project Room\r\nManagement";
            lblSystemName.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelTop
            // 
            panelTop.BackColor = Color.White;
            panelTop.Controls.Add(lblPageTitle);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(250, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(1150, 80);
            panelTop.TabIndex = 1;
            // 
            // lblPageTitle
            // 
            lblPageTitle.AutoSize = true;
            lblPageTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblPageTitle.ForeColor = Color.FromArgb(31, 41, 55);
            lblPageTitle.Location = new Point(20, 22);
            lblPageTitle.Name = "lblPageTitle";
            lblPageTitle.Size = new Size(116, 37);
            lblPageTitle.TabIndex = 0;
            lblPageTitle.Text = "หน้าหลัก";
            // 
            // panelContent
            // 
            panelContent.BackColor = Color.FromArgb(243, 244, 246);
            panelContent.Dock = DockStyle.Fill;
            panelContent.Location = new Point(250, 80);
            panelContent.Name = "panelContent";
            panelContent.Padding = new Padding(14);
            panelContent.Size = new Size(1150, 720);
            panelContent.TabIndex = 2;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 244, 246);
            ClientSize = new Size(1400, 800);
            Controls.Add(panelContent);
            Controls.Add(panelTop);
            Controls.Add(panelSidebar);
            Font = new Font("Segoe UI", 10F);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Student Project Lending System";
            WindowState = FormWindowState.Maximized;
            panelSidebar.ResumeLayout(false);
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Panel panelSidebar;
        private Label lblSystemName;
        private Panel panelTop;
        private Label lblPageTitle;
        private Panel panelContent;
        private Button btnDashboard;
        private Button btnCategories;
        private Button btnTeachers;
        private Button btnCreators;
        private Button btnMembers;
        private Button btnProjects;
        private Button btnBorrowing;
        private Button btnSearch;
    }
}
