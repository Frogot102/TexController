using System.Collections.Generic;
using TexController.Models;
using TexController.Services;

namespace TexController.ViewModels;

public class ExamViewModel : ViewModelBase
{
    private readonly DatabaseService _dbService = new();
    private List<Exam> _exams = new();

    public List<Exam> Exams
    {
        get => _exams;
        set
        {
            _exams = value;
            OnPropertyChanged();
        }
    }

    public ExamViewModel()
    {
        LoadData();
    }

    private void LoadData()
    {
        Exams = _dbService.GetExams();
    }
}