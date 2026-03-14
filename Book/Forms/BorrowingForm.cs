using System.Data;
using Book.Data;
using Microsoft.Data.SqlClient;

namespace Book.Forms;

public class BorrowingForm : Form
{
    private readonly TextBox _txtBorrowId = new();
    private readonly ComboBox _cboMember = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly DateTimePicker _dtBorrowDate = new() { Format = DateTimePickerFormat.Short };
    private readonly DateTimePicker _dtDueDate = new() { Format = DateTimePickerFormat.Short, Enabled = false };
    private readonly DataGridView _gridDetail = new();

    public BorrowingForm()
    {
        BackColor = Color.FromArgb(243, 244, 246);

        var card = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(16) };
        var title = new Label
        {
            Text = "จัดการยืม-คืนโครงงาน",
            Dock = DockStyle.Top,
            Height = 36,
            Font = new Font("Segoe UI", 13, FontStyle.Bold),
            ForeColor = Color.FromArgb(31, 41, 55)
        };

        var infoPanel = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 4, Padding = new Padding(0, 8, 0, 4) };
        infoPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
        infoPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        infoPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
        infoPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        infoPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        infoPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        AddField(infoPanel, 0, 0, "รหัสการยืม", _txtBorrowId);
        AddField(infoPanel, 0, 2, "สมาชิกผู้ยืม", _cboMember);
        AddField(infoPanel, 1, 0, "วันที่ยืม", _dtBorrowDate);
        AddField(infoPanel, 1, 2, "กำหนดส่งคืน", _dtDueDate);

        var hint = new Label
        {
            Dock = DockStyle.Top,
            Height = 26,
            ForeColor = Color.FromArgb(180, 83, 9),
            Text = "เงื่อนไข: ยืมได้สูงสุด 3 เล่ม / กำหนดส่งคืนภายใน 5 วัน / ค่าปรับวันละ 3 บาท",
            Padding = new Padding(0, 4, 0, 0)
        };

        var btnAdd = CreateButton("เพิ่ม", Color.FromArgb(37, 99, 235));
        var btnEdit = CreateButton("แก้ไข", Color.FromArgb(5, 150, 105));
        var btnDelete = CreateButton("ลบ", Color.FromArgb(220, 38, 38));
        var btnLoad = CreateButton("โหลดข้อมูล", Color.FromArgb(75, 85, 99));

        btnAdd.Click += (_, _) => AddBorrow();
        btnEdit.Click += (_, _) => UpdateBorrow();
        btnDelete.Click += (_, _) => DeleteBorrow();
        btnLoad.Click += (_, _) => LoadBorrowDetail(_txtBorrowId.Text.Trim());
        _dtBorrowDate.ValueChanged += (_, _) => _dtDueDate.Value = _dtBorrowDate.Value.AddDays(5);

        var actionPanel = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 48, Padding = new Padding(0, 8, 0, 8) };
        actionPanel.Controls.AddRange([btnAdd, btnEdit, btnDelete, btnLoad]);

        _gridDetail.Dock = DockStyle.Fill;
        _gridDetail.BackgroundColor = Color.White;
        _gridDetail.BorderStyle = BorderStyle.None;
        _gridDetail.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _gridDetail.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        _gridDetail.AllowUserToAddRows = true;
        _gridDetail.Columns.Add("SeqNo", "ลำดับรายการ");
        _gridDetail.Columns.Add("ProjectID", "รหัสโครงงาน");
        _gridDetail.Columns.Add("ReturnDate", "วันที่ส่งคืน (yyyy-MM-dd)");

        card.Controls.Add(_gridDetail);
        card.Controls.Add(actionPanel);
        card.Controls.Add(hint);
        card.Controls.Add(infoPanel);
        card.Controls.Add(title);
        Controls.Add(card);

        Load += (_, _) =>
        {
            LoadMembers();
            _dtDueDate.Value = _dtBorrowDate.Value.AddDays(5);
        };
    }

    private void LoadMembers()
    {
        _cboMember.DataSource = Db.Query("SELECT MemberID, FirstName + ' ' + LastName AS MemberName FROM Members ORDER BY MemberID");
        _cboMember.DisplayMember = "MemberName";
        _cboMember.ValueMember = "MemberID";
    }

    private void AddBorrow()
    {
        if (!ValidateHeader()) return;

        var borrowId = _txtBorrowId.Text.Trim();
        Db.Execute("INSERT INTO Borrows(BorrowID, MemberID, BorrowDate, DueDate) VALUES(@id,@mid,@bdate,@ddate)",
            new SqlParameter("@id", borrowId),
            new SqlParameter("@mid", _cboMember.SelectedValue),
            new SqlParameter("@bdate", _dtBorrowDate.Value.Date),
            new SqlParameter("@ddate", _dtDueDate.Value.Date));

        SaveBorrowDetails(borrowId);
        MessageBox.Show("บันทึกข้อมูลการยืมเรียบร้อย", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void UpdateBorrow()
    {
        if (!ValidateHeader()) return;

        var borrowId = _txtBorrowId.Text.Trim();
        Db.Execute("UPDATE Borrows SET MemberID=@mid, BorrowDate=@bdate, DueDate=@ddate WHERE BorrowID=@id",
            new SqlParameter("@id", borrowId),
            new SqlParameter("@mid", _cboMember.SelectedValue),
            new SqlParameter("@bdate", _dtBorrowDate.Value.Date),
            new SqlParameter("@ddate", _dtDueDate.Value.Date));

        Db.Execute("DELETE FROM BorrowDetails WHERE BorrowID=@id", new SqlParameter("@id", borrowId));
        SaveBorrowDetails(borrowId);
        MessageBox.Show("แก้ไขข้อมูลการยืมเรียบร้อย", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void DeleteBorrow()
    {
        var borrowId = _txtBorrowId.Text.Trim();
        if (string.IsNullOrWhiteSpace(borrowId)) return;

        var confirm = MessageBox.Show("ยืนยันการลบรายการยืม?", "ยืนยัน", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (confirm != DialogResult.Yes) return;

        Db.Execute("DELETE FROM BorrowDetails WHERE BorrowID=@id", new SqlParameter("@id", borrowId));
        Db.Execute("DELETE FROM Borrows WHERE BorrowID=@id", new SqlParameter("@id", borrowId));
        _gridDetail.Rows.Clear();
        _txtBorrowId.Clear();
    }

    private bool ValidateHeader()
    {
        if (string.IsNullOrWhiteSpace(_txtBorrowId.Text) || _cboMember.SelectedValue is null)
        {
            MessageBox.Show("กรอกข้อมูลหัวรายการให้ครบ", "ข้อมูลไม่ครบ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        var realRows = _gridDetail.Rows.Cast<DataGridViewRow>().Count(r => !r.IsNewRow && !string.IsNullOrWhiteSpace(r.Cells["ProjectID"].Value?.ToString()));
        if (realRows == 0)
        {
            MessageBox.Show("กรุณาระบุรายการโครงงานอย่างน้อย 1 รายการ", "ข้อมูลไม่ครบ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        if (realRows > 3)
        {
            MessageBox.Show("ยืมได้ไม่เกิน 3 เล่มต่อครั้ง", "ผิดเงื่อนไข", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        return true;
    }

    private void SaveBorrowDetails(string borrowId)
    {
        foreach (DataGridViewRow row in _gridDetail.Rows)
        {
            if (row.IsNewRow) continue;
            var projectId = row.Cells["ProjectID"].Value?.ToString()?.Trim();
            if (string.IsNullOrWhiteSpace(projectId)) continue;

            var seqNo = int.TryParse(row.Cells["SeqNo"].Value?.ToString(), out var seq) ? seq : 1;
            var returnDateText = row.Cells["ReturnDate"].Value?.ToString();
            DateTime? returnDate = DateTime.TryParse(returnDateText, out var rt) ? rt.Date : null;

            int? daysBorrowed = null;
            int? overdueDays = null;
            decimal? fineAmount = null;

            if (returnDate.HasValue)
            {
                daysBorrowed = (returnDate.Value - _dtBorrowDate.Value.Date).Days;
                overdueDays = Math.Max(daysBorrowed.Value - 3, 0);
                fineAmount = overdueDays.Value * 3m;
            }

            Db.Execute(@"INSERT INTO BorrowDetails(BorrowID, ProjectID, SeqNo, ReturnDate, DaysBorrowed, OverdueDays, FineAmount)
                         VALUES(@bid,@pid,@seq,@rdate,@days,@over,@fine)",
                new SqlParameter("@bid", borrowId),
                new SqlParameter("@pid", projectId),
                new SqlParameter("@seq", seqNo),
                new SqlParameter("@rdate", returnDate.HasValue ? returnDate.Value : DBNull.Value),
                new SqlParameter("@days", daysBorrowed.HasValue ? daysBorrowed.Value : DBNull.Value),
                new SqlParameter("@over", overdueDays.HasValue ? overdueDays.Value : DBNull.Value),
                new SqlParameter("@fine", fineAmount.HasValue ? fineAmount.Value : DBNull.Value));
        }
    }

    private void LoadBorrowDetail(string borrowId)
    {
        if (string.IsNullOrWhiteSpace(borrowId)) return;

        var header = Db.Query("SELECT * FROM Borrows WHERE BorrowID=@id", new SqlParameter("@id", borrowId));
        if (header.Rows.Count == 0)
        {
            MessageBox.Show("ไม่พบรายการยืม", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var h = header.Rows[0];
        _cboMember.SelectedValue = h["MemberID"];
        _dtBorrowDate.Value = Convert.ToDateTime(h["BorrowDate"]);
        _dtDueDate.Value = Convert.ToDateTime(h["DueDate"]);

        var details = Db.Query("SELECT SeqNo, ProjectID, ReturnDate FROM BorrowDetails WHERE BorrowID=@id ORDER BY SeqNo", new SqlParameter("@id", borrowId));
        _gridDetail.Rows.Clear();
        foreach (DataRow d in details.Rows)
        {
            _gridDetail.Rows.Add(d["SeqNo"], d["ProjectID"], d["ReturnDate"] == DBNull.Value ? string.Empty : Convert.ToDateTime(d["ReturnDate"]).ToString("yyyy-MM-dd"));
        }
    }

    private static void AddField(TableLayoutPanel panel, int row, int column, string label, Control control)
    {
        panel.Controls.Add(new Label { Text = label, AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 8, 8, 8) }, column, row);
        control.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        control.Margin = new Padding(0, 4, 16, 4);
        panel.Controls.Add(control, column + 1, row);
    }

    private static Button CreateButton(string text, Color color)
    {
        return new Button { Text = text, Width = 110, Height = 34, FlatStyle = FlatStyle.Flat, BackColor = color, ForeColor = Color.White, Margin = new Padding(0, 0, 8, 0) };
    }
}
