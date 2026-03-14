namespace Book.Forms;

public class TeachersForm : SimpleCrudForm
{
    public TeachersForm() : base(
        "จัดการข้อมูลอาจารย์",
        "Teachers",
        "TeacherID",
        new CrudField { Label = "รหัสอาจารย์", Column = "TeacherID", Required = true },
        new CrudField { Label = "ตำแหน่งวิชาการ", Column = "AcademicTitle" },
        new CrudField { Label = "ชื่อ", Column = "FirstName", Required = true },
        new CrudField { Label = "นามสกุล", Column = "LastName", Required = true })
    {
    }
}
