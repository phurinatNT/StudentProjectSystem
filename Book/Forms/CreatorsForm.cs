namespace Book.Forms;

public class CreatorsForm : SimpleCrudForm
{
    public CreatorsForm() : base(
        "จัดการผู้จัดทำโครงงาน",
        "Creators",
        "CreatorID",
        new CrudField { Label = "รหัสนักศึกษา", Column = "CreatorID", Required = true },
        new CrudField { Label = "คำนำหน้า", Column = "Title" },
        new CrudField { Label = "ชื่อ", Column = "FirstName", Required = true },
        new CrudField { Label = "นามสกุล", Column = "LastName", Required = true },
        new CrudField { Label = "สาขาวิชา", Column = "Major", Required = true })
    {
    }
}
