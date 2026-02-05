using Moq;
using MiniDashboard.Core.Models;
using MiniDashboard.App.Services;
using MiniDashboard.App.ViewModels;
using Xunit;

namespace MiniDashboard.Tests;

public class MainViewModelTests
{
    private readonly Mock<IBookApiService> _mockApi;
    private readonly Mock<IServiceProvider> _mockServiceProvider;
    private readonly MainViewModel _viewModel;

    public MainViewModelTests()
    {
        _mockApi = new Mock<IBookApiService>();
        _mockServiceProvider = new Mock<IServiceProvider>();
        _viewModel = new MainViewModel(_mockApi.Object, _mockServiceProvider.Object);
    }

    [Fact]
    public async Task LoadBooksCommand_UpdatesBooksCollection()
    {
        var books = new List<BookDto> { new BookDto { Id = 1, Title = "App Book", Author = "Author", ISBN = "ISBN", Year = 2023 } };
        _mockApi.Setup(a => a.GetAllBooksAsync()).ReturnsAsync(books);

        _viewModel.LoadBooksCommand.Execute(null);
        
        // Wait for async command (simplified for test)
        await Task.Delay(100);

        Assert.Single(_viewModel.Books);
        Assert.Equal("App Book", _viewModel.Books[0].Title);
    }
}
