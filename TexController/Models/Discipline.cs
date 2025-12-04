namespace TexController.Models;

public class Discipline
{
    public int Code { get; set; }
    public int Hours { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Executor_Dept { get; set; } = string.Empty;
}