using Avalonia.Controls;
using TexController.ViewModels;

namespace TexController.Helpers;

public static class NavigationService
{
    public static void NavigateTo(Window window, ViewModelBase viewModel)
    {
        if (window.Content is Grid grid && grid.Children[0] is ContentControl cc)
        {
            cc.Content = viewModel;
        }
    }
}