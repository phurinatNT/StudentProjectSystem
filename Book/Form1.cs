using Book.Forms;

namespace Book
{
    public partial class Form1 : Form
    {
        private Form? _activeForm;

        public Form1()
        {
            InitializeComponent();
            WireEvents();
            OpenChildForm(new DashboardForm(), "หน้าหลัก");
        }

        private void WireEvents()
        {
            btnDashboard.Click += (_, _) => OpenChildForm(new DashboardForm(), "หน้าหลัก");
            btnCategories.Click += (_, _) => OpenChildForm(new CategoriesForm(), "จัดการหมวดหมู่");
            btnTeachers.Click += (_, _) => OpenChildForm(new TeachersForm(), "จัดการข้อมูลอาจารย์");
            btnCreators.Click += (_, _) => OpenChildForm(new CreatorsForm(), "จัดการผู้จัดทำโครงงาน");
            btnMembers.Click += (_, _) => OpenChildForm(new MembersForm(), "จัดการสมาชิก");
            btnProjects.Click += (_, _) => OpenChildForm(new ProjectsForm(), "จัดการข้อมูลโครงงาน");
            btnBorrowing.Click += (_, _) => OpenChildForm(new BorrowingForm(), "จัดการยืม-คืนโครงงาน");
            btnSearch.Click += (_, _) => OpenChildForm(new SearchForm(), "ค้นหาข้อมูล");
        }

        private void OpenChildForm(Form childForm, string title)
        {
            _activeForm?.Close();

            _activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            panelContent.Controls.Clear();
            panelContent.Controls.Add(childForm);
            childForm.Show();

            lblPageTitle.Text = title;
        }
    }
}
