using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace TexController.Views;

public partial class DisciplineView : UserControl
{
    public DisciplineView()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }
}