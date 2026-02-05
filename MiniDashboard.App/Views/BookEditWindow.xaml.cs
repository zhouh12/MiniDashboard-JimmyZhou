using System.Windows;
using MiniDashboard.App.ViewModels;

namespace MiniDashboard.App.Views;

public partial class BookEditWindow : Window
{
    private readonly BookEditViewModel _viewModel;

    public BookEditWindow(BookEditViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        DataContext = _viewModel;

        _viewModel.RequestClose = (result) => 
        {
            DialogResult = result;
            Close();
        };
    }
}
