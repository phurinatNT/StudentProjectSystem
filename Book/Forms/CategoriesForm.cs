namespace Book.Forms;

public class CategoriesForm : SimpleCrudForm
{
    public CategoriesForm() : base(
        "จัดการข้อมูลหมวดหมู่",
        "Categories",
        "CategoryID",
        new CrudField { Label = "รหัสหมวดหมู่", Column = "CategoryID", Required = true },
        new CrudField { Label = "ชื่อหมวดหมู่", Column = "CategoryName", Required = true },
        new CrudField { Label = "รายละเอียด", Column = "Description" })
    {
    }
}
