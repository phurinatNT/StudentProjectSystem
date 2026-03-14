using Book.Data;
using Microsoft.Data.SqlClient;

namespace Book.Forms;

public class SearchForm : Form
{
    private readonly TextBox _txtProjectName = new();
    private readonly ComboBox _cboCategory = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox _cboTeacher = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox _txtMemberId = new();
    private readonly DataGridView _grid = new();

    public SearchForm()
    {
        BackColor = Color.FromArgb(243, 244, 246);

        var card = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(16) };
        var title = new Label
        {
            Text = "ค้นหาข้อมูลโครงงานและรายการยืม",
            Dock = DockStyle.Top,
            Height = 36,
            Font = new Font("Segoe UI", 13, FontStyle.Bold),
            ForeColor = Color.FromArgb(31, 41, 55)
        };

        var searchArea = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 4, Padding = new Padding(0, 8, 0, 8) };
        searchArea.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 220));
        searchArea.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70));
        searchArea.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140));
        searchArea.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));

        AddSearchRow(searchArea, 0, "ค้นหาตามชื่อโครงงาน", _txtProjectName, "ค้นหา", (_, _) => SearchByProjectName());
        AddSearchRow(searchArea, 1, "ค้นหาตามหมวดหมู่", _cboCategory, "ค้นหา", (_, _) => SearchByCategory());
        AddSearchRow(searchArea, 2, "ค้นหาตามอาจารย์ที่ปรึกษา", _cboTeacher, "ค้นหา", (_, _) => SearchByTeacher());
        AddSearchRow(searchArea, 3, "ค้นหาการยืมตามรหัสสมาชิก", _txtMemberId, "ค้นหาการยืม", (_, _) => SearchBorrowByMember());

        _grid.Dock = DockStyle.Fill;
        _grid.BackgroundColor = Color.White;
        _grid.BorderStyle = BorderStyle.None;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        _grid.ReadOnly = true;

        card.Controls.Add(_grid);
        card.Controls.Add(searchArea);
        card.Controls.Add(title);
        Controls.Add(card);

        Load += (_, _) => LoadLookup();
    }

    private void LoadLookup()
    {
        _cboCategory.DataSource = Db.Query("SELECT CategoryID, CategoryName FROM Categories ORDER BY CategoryName");
        _cboCategory.DisplayMember = "CategoryName";
        _cboCategory.ValueMember = "CategoryID";

        _cboTeacher.DataSource = Db.Query("SELECT TeacherID, FirstName + ' ' + LastName AS TeacherName FROM Teachers ORDER BY TeacherName");
        _cboTeacher.DisplayMember = "TeacherName";
        _cboTeacher.ValueMember = "TeacherID";
    }

    private void SearchByProjectName()
    {
        _grid.DataSource = Db.Query(@"SELECT ProjectID, ProjectNameTH, ProjectNameEN, AcademicYear
                                     FROM Projects
                                     WHERE ProjectNameTH LIKE @name OR ProjectNameEN LIKE @name
                                     ORDER BY ProjectID",
            new SqlParameter("@name", $"%{_txtProjectName.Text.Trim()}%"));
    }

    private void SearchByCategory()
    {
        if (_cboCategory.SelectedValue is null) return;
        _grid.DataSource = Db.Query(@"SELECT p.ProjectID, p.ProjectNameTH, p.ProjectNameEN, c.CategoryName
                                     FROM Projects p
                                     INNER JOIN Project_Categories pc ON pc.ProjectID = p.ProjectID
                                     INNER JOIN Categories c ON c.CategoryID = pc.CategoryID
                                     WHERE c.CategoryID = @cid
                                     ORDER BY p.ProjectID",
            new SqlParameter("@cid", _cboCategory.SelectedValue));
    }

    private void SearchByTeacher()
    {
        if (_cboTeacher.SelectedValue is null) return;
        _grid.DataSource = Db.Query(@"SELECT p.ProjectID, p.ProjectNameTH, p.ProjectNameEN,
                                            t.FirstName + ' ' + t.LastName AS Advisor
                                     FROM Projects p
                                     INNER JOIN Teachers t ON t.TeacherID = p.TeacherID
                                     WHERE p.TeacherID = @tid
                                     ORDER BY p.ProjectID",
            new SqlParameter("@tid", _cboTeacher.SelectedValue));
    }

    private void SearchBorrowByMember()
    {
        _grid.DataSource = Db.Query(@"SELECT b.BorrowID, b.MemberID, b.BorrowDate, b.DueDate,
                                            d.ProjectID, d.SeqNo, d.ReturnDate, d.DaysBorrowed, d.OverdueDays, d.FineAmount
                                     FROM Borrows b
                                     INNER JOIN BorrowDetails d ON d.BorrowID = b.BorrowID
                                     WHERE b.MemberID = @mid
                                     ORDER BY b.BorrowDate DESC, d.SeqNo",
            new SqlParameter("@mid", _txtMemberId.Text.Trim()));
    }

    private static void AddSearchRow(TableLayoutPanel panel, int row, string labelText, Control editor, string buttonText, EventHandler onClick)
    {
        panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panel.Controls.Add(new Label { Text = labelText, AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 8, 8, 8) }, 0, row);

        editor.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        editor.Margin = new Padding(0, 4, 12, 4);
        panel.Controls.Add(editor, 1, row);

        var button = new Button
        {
            Text = buttonText,
            Width = 130,
            Height = 34,
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(37, 99, 235),
            ForeColor = Color.White,
            Margin = new Padding(0, 2, 0, 2)
        };
        button.Click += onClick;
        panel.Controls.Add(button, 2, row);
    }
}
