using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using MiniDashboard.Core.Models;
using MiniDashboard.App.Services;
using Microsoft.Extensions.DependencyInjection;

namespace MiniDashboard.App.ViewModels;

public class MainViewModel : ViewModelBase
{
    private readonly IBookApiService _apiService;
    private readonly IServiceProvider _serviceProvider;
    private ObservableCollection<BookDto> _books = new();
    private string _searchText = string.Empty;
    private bool _isLoading;
    private string? _errorMessage;
    private BookDto? _selectedBook;

    public MainViewModel(IBookApiService apiService, IServiceProvider serviceProvider)
    {
        _apiService = apiService;
        _serviceProvider = serviceProvider;
        LoadBooksCommand = new AsyncRelayCommand(LoadBooksAsync);
        SearchCommand = new AsyncRelayCommand(SearchBooksAsync);
        AddBookCommand = new RelayCommand(_ => AddBook());
        EditBookCommand = new RelayCommand(_ => EditBook(), _ => SelectedBook != null);
        DeleteBookCommand = new AsyncRelayCommand(DeleteBookAsync, () => SelectedBook != null);
    }

    public ObservableCollection<BookDto> Books
    {
        get => _books;
        set => SetProperty(ref _books, value);
    }

    public string SearchText
    {
        get => _searchText;
        set => SetProperty(ref _searchText, value);
    }

    public bool IsLoading
    {
        get => _isLoading;
        set => SetProperty(ref _isLoading, value);
    }

    public string? ErrorMessage
    {
        get => _errorMessage;
        set => SetProperty(ref _errorMessage, value);
    }

    public BookDto? SelectedBook
    {
        get => _selectedBook;
        set => SetProperty(ref _selectedBook, value);
    }

    public ICommand LoadBooksCommand { get; }
    public ICommand SearchCommand { get; }
    public ICommand AddBookCommand { get; }
    public ICommand EditBookCommand { get; }
    public ICommand DeleteBookCommand { get; }

    private async Task LoadBooksAsync()
    {
        ErrorMessage = null;
        IsLoading = true;
        try
        {
            var books = await _apiService.GetAllBooksAsync();
            Books = new ObservableCollection<BookDto>(books);
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Failed to load books: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task SearchBooksAsync()
    {
        if (string.IsNullOrWhiteSpace(SearchText))
        {
            await LoadBooksAsync();
            return;
        }

        ErrorMessage = null;
        IsLoading = true;
        try
        {
            var books = await _apiService.SearchBooksAsync(SearchText);
            Books = new ObservableCollection<BookDto>(books);
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Search failed: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async void AddBook()
    {
        var editWindow = _serviceProvider.GetRequiredService<MiniDashboard.App.Views.BookEditWindow>();
        var editViewModel = (BookEditViewModel)editWindow.DataContext;
        editViewModel.LoadBook(null);

        if (editWindow.ShowDialog() == true)
        {
            IsLoading = true;
            try
            {
                var newBook = editViewModel.GetBook();
                var created = await _apiService.CreateBookAsync(newBook);
                Books.Add(created);
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Failed to add book: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }
    }

    private async void EditBook()
    {
        if (SelectedBook == null) return;

        var editWindow = _serviceProvider.GetRequiredService<MiniDashboard.App.Views.BookEditWindow>();
        var editViewModel = (BookEditViewModel)editWindow.DataContext;
        editViewModel.LoadBook(SelectedBook);

        if (editWindow.ShowDialog() == true)
        {
            IsLoading = true;
            try
            {
                var updatedBook = editViewModel.GetBook(SelectedBook.Id);
                await _apiService.UpdateBookAsync(updatedBook);
                
                var index = Books.IndexOf(SelectedBook);
                Books[index] = updatedBook;
                SelectedBook = updatedBook;
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Failed to update book: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }
    }

    private async Task DeleteBookAsync()
    {
        if (SelectedBook == null) return;
        
        var result = MessageBox.Show($"Are you sure you want to delete '{SelectedBook.Title}'?", "Confirm Delete", MessageBoxButton.YesNo);
        if (result != MessageBoxResult.Yes) return;

        IsLoading = true;
        try
        {
            await _apiService.DeleteBookAsync(SelectedBook.Id);
            Books.Remove(SelectedBook);
            SelectedBook = null;
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Delete failed: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }
}
