using Moq;
using MiniDashboard.Infrastructure.Entities;
using MiniDashboard.Infrastructure.Repositories;
using MiniDashboard.Core.Services;
using MiniDashboard.Core.Mappings;
using AutoMapper;
using Xunit;

namespace MiniDashboard.Tests;

public class BookServiceTests
{
    private readonly Mock<IBookRepository> _mockRepo;
    private readonly IBookService _service;
    private readonly IMapper _mapper;

    public BookServiceTests()
    {
        var config = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());
        _mapper = config.CreateMapper();
        
        _mockRepo = new Mock<IBookRepository>();
        _service = new BookService(_mockRepo.Object, _mapper);
    }

    [Fact]
    public async Task GetAllBooksAsync_ReturnsAllBooks()
    {
        var books = new List<Book> { new Book { Id = 1, Title = "Title", Author = "Author", ISBN = "ISBN", Year = 2023 } };
        _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(books);

        var result = await _service.GetAllBooksAsync();

        Assert.Single(result);
        Assert.Equal("Title", result.First().Title);
        _mockRepo.Verify(r => r.GetAllAsync(), Times.Once);
    }
}
