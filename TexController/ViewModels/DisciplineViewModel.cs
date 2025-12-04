using System.Collections.Generic;
using TexController.Models;
using TexController.Services;

namespace TexController.ViewModels;

public class DisciplineViewModel : ViewModelBase
{
    private readonly DatabaseService _db = new();
    public List<Discipline> Disciplines { get; }

    public DisciplineViewModel()
    {
        Disciplines = _db.GetDisciplines();
    }
}