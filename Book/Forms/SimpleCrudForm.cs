using System.Data;
using Book.Data;
using Microsoft.Data.SqlClient;

namespace Book.Forms;

public sealed class CrudField
{
    public required string Label { get; init; }
    public required string Column { get; init; }
    public bool Required { get; init; }
}

public class SimpleCrudForm : Form
{
    protected readonly DataGridView Grid;
    private readonly string _tableName;
    private readonly string _keyColumn;
    private readonly List<CrudField> _fields;
    private readonly Dictionary<string, TextBox> _inputs = new();

    public SimpleCrudForm(string title, string tableName, string keyColumn, params CrudField[] fields)
    {
        _tableName = tableName;
        _keyColumn = keyColumn;
        _fields = fields.ToList();

        BackColor = Color.FromArgb(243, 244, 246);
        Padding = new Padding(8);

        var card = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(16)
        };

        var lblTitle = new Label
        {
            Text = title,
            Font = new Font("Segoe UI", 13, FontStyle.Bold),
            Dock = DockStyle.Top,
            Height = 38,
            ForeColor = Color.FromArgb(31, 41, 55)
        };

        var inputPanel = BuildInputPanel();

        var btnAdd = CreateActionButton("เพิ่ม", Color.FromArgb(37, 99, 235));
        var btnEdit = CreateActionButton("แก้ไข", Color.FromArgb(5, 150, 105));
        var btnDelete = CreateActionButton("ลบ", Color.FromArgb(220, 38, 38));
        var btnClear = CreateActionButton("ล้างข้อมูล", Color.FromArgb(75, 85, 99));

        btnAdd.Click += (_, _) => AddRecord();
        btnEdit.Click += (_, _) => UpdateRecord();
        btnDelete.Click += (_, _) => DeleteRecord();
        btnClear.Click += (_, _) => ClearInputs();

        var actionPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 50,
            FlowDirection = FlowDirection.LeftToRight,
            Padding = new Padding(0, 8, 0, 8)
        };
        actionPanel.Controls.Add(btnAdd);
        actionPanel.Controls.Add(btnEdit);
        actionPanel.Controls.Add(btnDelete);
        actionPanel.Controls.Add(btnClear);

        Grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.None,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            RowTemplate = { Height = 30 }
        };
        Grid.SelectionChanged += (_, _) => BindSelectedRowToInput();

        card.Controls.Add(Grid);
        card.Controls.Add(actionPanel);
        card.Controls.Add(inputPanel);
        card.Controls.Add(lblTitle);

        Controls.Add(card);
        Load += (_, _) => LoadData();
    }

    private Control BuildInputPanel()
    {
        var inputPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            ColumnCount = 4,
            Padding = new Padding(0, 8, 0, 8)
        };
        inputPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
        inputPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        inputPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
        inputPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

        for (var i = 0; i < _fields.Count; i++)
        {
            var row = i / 2;
            var colBase = (i % 2) * 2;

            if (inputPanel.RowStyles.Count <= row)
            {
                inputPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            }

            var field = _fields[i];

            var lbl = new Label
            {
                Text = field.Required ? $"{field.Label} *" : field.Label,
                AutoSize = true,
                Anchor = AnchorStyles.Left,
                Margin = new Padding(0, 8, 8, 8)
            };

            var txt = new TextBox
            {
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                Margin = new Padding(0, 4, 18, 4)
            };

            _inputs[field.Column] = txt;
            inputPanel.Controls.Add(lbl, colBase, row);
            inputPanel.Controls.Add(txt, colBase + 1, row);
        }

        return inputPanel;
    }

    protected void LoadData()
    {
        try
        {
            Grid.DataSource = Db.Query($"SELECT * FROM {_tableName} ORDER BY {_keyColumn}");
        }
        catch (Exception ex)
        {
            MessageBox.Show($"ไม่สามารถโหลดข้อมูลได้: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void AddRecord()
    {
        if (!ValidateInputs())
        {
            return;
        }

        try
        {
            var columns = string.Join(", ", _fields.Select(f => f.Column));
            var values = string.Join(", ", _fields.Select(f => $"@{f.Column}"));
            var sql = $"INSERT INTO {_tableName} ({columns}) VALUES ({values})";

            Db.Execute(sql, BuildParameters().ToArray());
            LoadData();
            ClearInputs();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"เพิ่มข้อมูลไม่สำเร็จ: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void UpdateRecord()
    {
        if (!ValidateInputs())
        {
            return;
        }

        try
        {
            var setClause = string.Join(", ", _fields.Where(f => f.Column != _keyColumn).Select(f => $"{f.Column}=@{f.Column}"));
            var sql = $"UPDATE {_tableName} SET {setClause} WHERE {_keyColumn}=@{_keyColumn}";

            Db.Execute(sql, BuildParameters().ToArray());
            LoadData();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"แก้ไขข้อมูลไม่สำเร็จ: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void DeleteRecord()
    {
        var keyValue = _inputs[_keyColumn].Text.Trim();
        if (string.IsNullOrWhiteSpace(keyValue))
        {
            MessageBox.Show("กรุณาระบุรหัสหลักก่อนลบข้อมูล", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var confirm = MessageBox.Show("ยืนยันการลบข้อมูล?", "ยืนยัน", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (confirm != DialogResult.Yes)
        {
            return;
        }

        try
        {
            Db.Execute($"DELETE FROM {_tableName} WHERE {_keyColumn}=@key", new SqlParameter("@key", keyValue));
            LoadData();
            ClearInputs();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"ลบข้อมูลไม่สำเร็จ: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private bool ValidateInputs()
    {
        foreach (var field in _fields.Where(f => f.Required))
        {
            if (string.IsNullOrWhiteSpace(_inputs[field.Column].Text))
            {
                MessageBox.Show($"กรุณากรอก {field.Label}", "ข้อมูลไม่ครบ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _inputs[field.Column].Focus();
                return false;
            }
        }

        return true;
    }

    private List<SqlParameter> BuildParameters()
    {
        var parameters = new List<SqlParameter>();
        foreach (var field in _fields)
        {
            var value = _inputs[field.Column].Text.Trim();
            parameters.Add(new SqlParameter($"@{field.Column}", string.IsNullOrWhiteSpace(value) ? DBNull.Value : value));
        }

        return parameters;
    }

    private void BindSelectedRowToInput()
    {
        if (Grid.CurrentRow?.DataBoundItem is not DataRowView rowView)
        {
            return;
        }

        foreach (var field in _fields)
        {
            var value = rowView.Row[field.Column];
            _inputs[field.Column].Text = value == DBNull.Value ? string.Empty : value.ToString();
        }
    }

    protected void ClearInputs()
    {
        foreach (var input in _inputs.Values)
        {
            input.Clear();
        }
    }

    private static Button CreateActionButton(string text, Color color)
    {
        return new Button
        {
            Text = text,
            Width = 110,
            Height = 34,
            FlatStyle = FlatStyle.Flat,
            BackColor = color,
            ForeColor = Color.White,
            Margin = new Padding(0, 0, 8, 0)
        };
    }
}
