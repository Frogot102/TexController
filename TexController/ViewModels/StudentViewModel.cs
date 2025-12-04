using System.Collections.Generic;
using TexController.Models;
using TexController.Services;

namespace TexController.ViewModels;

public class StudentViewModel : ViewModelBase
{
    private readonly DatabaseService _db = new();
    public List<Student> Students { get; }

    public StudentViewModel()
    {
        Students = _db.GetStudents();
    }
}