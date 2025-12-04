using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace TexController.Views;

public partial class ExamView : UserControl
{
    public ExamView()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }
}