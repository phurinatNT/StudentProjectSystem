using System.Data;
using Book.Data;
using Microsoft.Data.SqlClient;

namespace Book.Forms;

public class ProjectsForm : Form
{
    private readonly TextBox _txtProjectId = new();
    private readonly TextBox _txtNameTH = new();
    private readonly TextBox _txtNameEN = new();
    private readonly TextBox _txtAcademicYear = new();
    private readonly ComboBox _cboTeacher = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly CheckedListBox _clbCategories = new() { Dock = DockStyle.Fill };
    private readonly CheckedListBox _clbCreators = new() { Dock = DockStyle.Fill };
    private readonly DataGridView _grid = new();

    public ProjectsForm()
    {
        BackColor = Color.FromArgb(243, 244, 246);

        var card = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(16) };
        var title = new Label
        {
            Text = "จัดการข้อมูลโครงงาน",
            Dock = DockStyle.Top,
            Height = 36,
            Font = new Font("Segoe UI", 13, FontStyle.Bold),
            ForeColor = Color.FromArgb(31, 41, 55)
        };

        var split = new SplitContainer { Dock = DockStyle.Top, Height = 220, SplitterDistance = 620 };
        split.Panel1.Controls.Add(CreateProjectInfoPanel());
        split.Panel2.Controls.Add(CreateRelationPanel());

        var btnAdd = CreateButton("เพิ่ม", Color.FromArgb(37, 99, 235));
        var btnEdit = CreateButton("แก้ไข", Color.FromArgb(5, 150, 105));
        var btnDelete = CreateButton("ลบ", Color.FromArgb(220, 38, 38));
        var btnClear = CreateButton("ล้างข้อมูล", Color.FromArgb(75, 85, 99));

        btnAdd.Click += (_, _) => AddProject();
        btnEdit.Click += (_, _) => UpdateProject();
        btnDelete.Click += (_, _) => DeleteProject();
        btnClear.Click += (_, _) => ClearInputs();

        var actionPanel = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 48, Padding = new Padding(0, 8, 0, 8) };
        actionPanel.Controls.AddRange([btnAdd, btnEdit, btnDelete, btnClear]);

        _grid.Dock = DockStyle.Fill;
        _grid.BackgroundColor = Color.White;
        _grid.BorderStyle = BorderStyle.None;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        _grid.ReadOnly = true;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.MultiSelect = false;
        _grid.SelectionChanged += (_, _) => BindSelectedRow();

        card.Controls.Add(_grid);
        card.Controls.Add(actionPanel);
        card.Controls.Add(split);
        card.Controls.Add(title);
        Controls.Add(card);

        Load += (_, _) =>
        {
            LoadLookup();
            LoadProjects();
        };
    }

    private Control CreateProjectInfoPanel()
    {
        var panel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(0, 8, 8, 0) };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        AddField(panel, "รหัสโครงงาน", _txtProjectId);
        AddField(panel, "ชื่อโครงงาน (ไทย)", _txtNameTH);
        AddField(panel, "ชื่อโครงงาน (อังกฤษ)", _txtNameEN);
        AddField(panel, "ปีการศึกษา", _txtAcademicYear);
        AddField(panel, "อาจารย์ที่ปรึกษา", _cboTeacher);
        return panel;
    }

    private Control CreateRelationPanel()
    {
        var panel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

        panel.Controls.Add(CreateListGroup("หมวดหมู่โครงงาน", _clbCategories), 0, 0);
        panel.Controls.Add(CreateListGroup("ผู้จัดทำโครงงาน", _clbCreators), 1, 0);
        return panel;
    }

    private static GroupBox CreateListGroup(string title, Control content)
    {
        var group = new GroupBox { Text = title, Dock = DockStyle.Fill, Padding = new Padding(8) };
        group.Controls.Add(content);
        return group;
    }

    private static void AddField(TableLayoutPanel panel, string label, Control control)
    {
        var row = panel.RowCount++;
        panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panel.Controls.Add(new Label { Text = label, AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 8, 8, 8) }, 0, row);
        control.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        control.Margin = new Padding(0, 4, 0, 4);
        panel.Controls.Add(control, 1, row);
    }

    private void LoadLookup()
    {
        _cboTeacher.DataSource = Db.Query("SELECT TeacherID, FirstName + ' ' + LastName AS TeacherName FROM Teachers ORDER BY TeacherID");
        _cboTeacher.DisplayMember = "TeacherName";
        _cboTeacher.ValueMember = "TeacherID";

        _clbCategories.DataSource = Db.Query("SELECT CategoryID, CategoryName FROM Categories ORDER BY CategoryID");
        _clbCategories.DisplayMember = "CategoryName";
        _clbCategories.ValueMember = "CategoryID";

        _clbCreators.DataSource = Db.Query("SELECT CreatorID, FirstName + ' ' + LastName AS CreatorName FROM Creators ORDER BY CreatorID");
        _clbCreators.DisplayMember = "CreatorName";
        _clbCreators.ValueMember = "CreatorID";
    }

    private void LoadProjects()
    {
        _grid.DataSource = Db.Query(@"SELECT p.ProjectID, p.ProjectNameTH, p.ProjectNameEN, p.AcademicYear,
                                            p.TeacherID, t.FirstName + ' ' + t.LastName AS Advisor
                                     FROM Projects p
                                     INNER JOIN Teachers t ON t.TeacherID = p.TeacherID
                                     ORDER BY p.ProjectID");
    }

    private void AddProject()
    {
        if (!ValidateInput()) return;

        Db.Execute("INSERT INTO Projects(ProjectID, ProjectNameTH, ProjectNameEN, AcademicYear, TeacherID) VALUES(@id,@th,@en,@year,@teacher)",
            new SqlParameter("@id", _txtProjectId.Text.Trim()),
            new SqlParameter("@th", _txtNameTH.Text.Trim()),
            new SqlParameter("@en", string.IsNullOrWhiteSpace(_txtNameEN.Text) ? DBNull.Value : _txtNameEN.Text.Trim()),
            new SqlParameter("@year", int.Parse(_txtAcademicYear.Text.Trim())),
            new SqlParameter("@teacher", _cboTeacher.SelectedValue));

        SaveProjectRelations(_txtProjectId.Text.Trim());
        LoadProjects();
        ClearInputs();
    }

    private void UpdateProject()
    {
        if (!ValidateInput()) return;

        var id = _txtProjectId.Text.Trim();
        Db.Execute("UPDATE Projects SET ProjectNameTH=@th, ProjectNameEN=@en, AcademicYear=@year, TeacherID=@teacher WHERE ProjectID=@id",
            new SqlParameter("@id", id),
            new SqlParameter("@th", _txtNameTH.Text.Trim()),
            new SqlParameter("@en", string.IsNullOrWhiteSpace(_txtNameEN.Text) ? DBNull.Value : _txtNameEN.Text.Trim()),
            new SqlParameter("@year", int.Parse(_txtAcademicYear.Text.Trim())),
            new SqlParameter("@teacher", _cboTeacher.SelectedValue));

        SaveProjectRelations(id);
        LoadProjects();
    }

    private void DeleteProject()
    {
        var id = _txtProjectId.Text.Trim();
        if (string.IsNullOrWhiteSpace(id)) return;

        var confirm = MessageBox.Show("ยืนยันการลบข้อมูลโครงงาน?", "ยืนยัน", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (confirm != DialogResult.Yes) return;

        Db.Execute("DELETE FROM Project_Categories WHERE ProjectID=@id", new SqlParameter("@id", id));
        Db.Execute("DELETE FROM Project_Creators WHERE ProjectID=@id", new SqlParameter("@id", id));
        Db.Execute("DELETE FROM Projects WHERE ProjectID=@id", new SqlParameter("@id", id));
        LoadProjects();
        ClearInputs();
    }

    private bool ValidateInput()
    {
        if (string.IsNullOrWhiteSpace(_txtProjectId.Text) || string.IsNullOrWhiteSpace(_txtNameTH.Text) ||
            string.IsNullOrWhiteSpace(_txtAcademicYear.Text) || _cboTeacher.SelectedValue is null)
        {
            MessageBox.Show("กรอกข้อมูลโครงงานให้ครบ", "ข้อมูลไม่ครบ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        if (!int.TryParse(_txtAcademicYear.Text.Trim(), out _))
        {
            MessageBox.Show("ปีการศึกษาต้องเป็นตัวเลข", "ข้อมูลไม่ถูกต้อง", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        return true;
    }

    private void SaveProjectRelations(string projectId)
    {
        Db.Execute("DELETE FROM Project_Categories WHERE ProjectID=@id", new SqlParameter("@id", projectId));
        Db.Execute("DELETE FROM Project_Creators WHERE ProjectID=@id", new SqlParameter("@id", projectId));

        foreach (DataRowView item in _clbCategories.CheckedItems)
        {
            Db.Execute("INSERT INTO Project_Categories(ProjectID, CategoryID) VALUES(@pid,@cid)",
                new SqlParameter("@pid", projectId), new SqlParameter("@cid", item["CategoryID"]));
        }

        foreach (DataRowView item in _clbCreators.CheckedItems)
        {
            Db.Execute("INSERT INTO Project_Creators(ProjectID, CreatorID) VALUES(@pid,@cid)",
                new SqlParameter("@pid", projectId), new SqlParameter("@cid", item["CreatorID"]));
        }
    }

    private void BindSelectedRow()
    {
        if (_grid.CurrentRow?.DataBoundItem is not DataRowView row) return;
        var id = row["ProjectID"].ToString() ?? string.Empty;
        _txtProjectId.Text = id;
        _txtNameTH.Text = row["ProjectNameTH"].ToString() ?? string.Empty;
        _txtNameEN.Text = row["ProjectNameEN"].ToString() ?? string.Empty;
        _txtAcademicYear.Text = row["AcademicYear"].ToString() ?? string.Empty;
        _cboTeacher.SelectedValue = row["TeacherID"];

        for (var i = 0; i < _clbCategories.Items.Count; i++)
        {
            var item = (DataRowView)_clbCategories.Items[i];
            var count = Convert.ToInt32(Db.Scalar("SELECT COUNT(1) FROM Project_Categories WHERE ProjectID=@pid AND CategoryID=@cid",
                new SqlParameter("@pid", id), new SqlParameter("@cid", item["CategoryID"])));
            _clbCategories.SetItemChecked(i, count > 0);
        }

        for (var i = 0; i < _clbCreators.Items.Count; i++)
        {
            var item = (DataRowView)_clbCreators.Items[i];
            var count = Convert.ToInt32(Db.Scalar("SELECT COUNT(1) FROM Project_Creators WHERE ProjectID=@pid AND CreatorID=@cid",
                new SqlParameter("@pid", id), new SqlParameter("@cid", item["CreatorID"])));
            _clbCreators.SetItemChecked(i, count > 0);
        }
    }

    private void ClearInputs()
    {
        _txtProjectId.Clear();
        _txtNameTH.Clear();
        _txtNameEN.Clear();
        _txtAcademicYear.Clear();
        if (_cboTeacher.Items.Count > 0) _cboTeacher.SelectedIndex = 0;
        for (var i = 0; i < _clbCategories.Items.Count; i++) _clbCategories.SetItemChecked(i, false);
        for (var i = 0; i < _clbCreators.Items.Count; i++) _clbCreators.SetItemChecked(i, false);
    }

    private static Button CreateButton(string text, Color color)
    {
        return new Button { Text = text, Width = 110, Height = 34, FlatStyle = FlatStyle.Flat, BackColor = color, ForeColor = Color.White, Margin = new Padding(0, 0, 8, 0) };
    }
}
