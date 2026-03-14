namespace Book.Forms;

public class MembersForm : SimpleCrudForm
{
    public MembersForm() : base(
        "จัดการข้อมูลสมาชิก",
        "Members",
        "MemberID",
        new CrudField { Label = "รหัสสมาชิก", Column = "MemberID", Required = true },
        new CrudField { Label = "คำนำหน้า", Column = "Title" },
        new CrudField { Label = "ชื่อ", Column = "FirstName", Required = true },
        new CrudField { Label = "นามสกุล", Column = "LastName", Required = true },
        new CrudField { Label = "สาขาวิชา", Column = "Major", Required = true },
        new CrudField { Label = "รูปแบบการเรียน", Column = "ProgramType", Required = true },
        new CrudField { Label = "วันที่สมัครสมาชิก (yyyy-MM-dd)", Column = "RegisterDate", Required = true })
    {
    }
}
