using System;

namespace TexController.Models;

public class Exam
{
    public DateTime Exam_Date { get; set; }
    public int Discipline_Code { get; set; }
    public int Student_Reg { get; set; }
    public int Examiner_Tab { get; set; }
    public string Classroom { get; set; } = string.Empty;
    public int Grade { get; set; }
}