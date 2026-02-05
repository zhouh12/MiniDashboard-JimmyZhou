using System.Windows.Input;
using MiniDashboard.Core.Models;

namespace MiniDashboard.App.ViewModels;

public class BookEditViewModel : ViewModelBase
{
    private string _title = string.Empty;
    private string _author = string.Empty;
    private string _isbn = string.Empty;
    private int _year = DateTime.Now.Year;
    private string? _windowTitle;

    public BookEditViewModel()
    {
        SaveCommand = new RelayCommand(_ => Save(), _ => CanSave());
        CancelCommand = new RelayCommand(_ => Cancel());
    }

    public string Title
    {
        get => _title;
        set => SetProperty(ref _title, value);
    }

    public string Author
    {
        get => _author;
        set => SetProperty(ref _author, value);
    }

    public string ISBN
    {
        get => _isbn;
        set => SetProperty(ref _isbn, value);
    }

    public int Year
    {
        get => _year;
        set => SetProperty(ref _year, value);
    }

    public string? WindowTitle
    {
        get => _windowTitle;
        set => SetProperty(ref _windowTitle, value);
    }

    public ICommand SaveCommand { get; }
    public ICommand CancelCommand { get; }

    public Action<bool>? RequestClose { get; set; }

    public void LoadBook(BookDto? book)
    {
        if (book == null)
        {
            WindowTitle = "Add New Book";
            Title = string.Empty;
            Author = string.Empty;
            ISBN = string.Empty;
            Year = DateTime.Now.Year;
        }
        else
        {
            WindowTitle = "Edit Book Details";
            Title = book.Title;
            Author = book.Author;
            ISBN = book.ISBN;
            Year = book.Year;
        }
    }

    public BookDto GetBook(int id = 0)
    {
        return new BookDto
        {
            Id = id,
            Title = Title,
            Author = Author,
            ISBN = ISBN,
            Year = Year
        };
    }

    private bool CanSave()
    {
        return !string.IsNullOrWhiteSpace(Title) && 
               !string.IsNullOrWhiteSpace(Author) && 
               !string.IsNullOrWhiteSpace(ISBN);
    }

    private void Save()
    {
        RequestClose?.Invoke(true);
    }

    private void Cancel()
    {
        RequestClose?.Invoke(false);
    }
}
