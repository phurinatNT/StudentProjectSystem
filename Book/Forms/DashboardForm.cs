namespace Book.Forms;

public class DashboardForm : Form
{
    public DashboardForm()
    {
        BackColor = Color.FromArgb(243, 244, 246);

        var wrap = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 2,
            Padding = new Padding(8)
        };
        wrap.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        wrap.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        wrap.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        wrap.RowStyles.Add(new RowStyle(SizeType.Percent, 50));

        wrap.Controls.Add(CreateCard("📚 ข้อมูลโครงงาน", "จัดการหัวข้อโครงงาน, อาจารย์ที่ปรึกษา, หมวดหมู่, ผู้จัดทำ"), 0, 0);
        wrap.Controls.Add(CreateCard("👨‍🎓 ข้อมูลสมาชิก", "จัดการสมาชิกที่มีสิทธิ์ยืมโครงงาน"), 1, 0);
        wrap.Controls.Add(CreateCard("🔁 ระบบยืม-คืน", "บันทึกการยืม, กำหนดส่งคืน, ติดตามค่าปรับ"), 0, 1);
        wrap.Controls.Add(CreateCard("🔎 ระบบค้นหา", "ค้นหาตามชื่อโครงงาน, หมวดหมู่, อาจารย์ และรหัสสมาชิก"), 1, 1);

        Controls.Add(wrap);
    }

    private static Control CreateCard(string title, string detail)
    {
        var panel = new Panel
        {
            BackColor = Color.White,
            Dock = DockStyle.Fill,
            Margin = new Padding(10),
            Padding = new Padding(20)
        };

        var lblTitle = new Label
        {
            Text = title,
            Font = new Font("Segoe UI", 13, FontStyle.Bold),
            ForeColor = Color.FromArgb(31, 41, 55),
            Dock = DockStyle.Top,
            Height = 40
        };

        var lblDetail = new Label
        {
            Text = detail,
            Font = new Font("Segoe UI", 10),
            ForeColor = Color.FromArgb(75, 85, 99),
            Dock = DockStyle.Fill
        };

        panel.Controls.Add(lblDetail);
        panel.Controls.Add(lblTitle);
        return panel;
    }
}
