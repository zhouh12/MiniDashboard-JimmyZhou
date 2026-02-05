using AutoMapper;
using MiniDashboard.Core.Models;
using MiniDashboard.Infrastructure.Entities;
using MiniDashboard.Infrastructure.Repositories;

namespace MiniDashboard.Core.Services;

public interface IBookService
{
    Task<IEnumerable<BookDto>> GetAllBooksAsync();
    Task<BookDto?> GetBookByIdAsync(int id);
    Task<IEnumerable<BookDto>> SearchBooksAsync(string query);
    Task<BookDto> CreateBookAsync(BookDto book);
    Task<bool> UpdateBookAsync(int id, BookDto book);
    Task<bool> DeleteBookAsync(int id);
}

public class BookService : IBookService
{
    private readonly IBookRepository _repository;
    private readonly IMapper _mapper;

    public BookService(IBookRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<BookDto>> GetAllBooksAsync()
    {
        var entities = await _repository.GetAllAsync();
        return _mapper.Map<IEnumerable<BookDto>>(entities);
    }

    public async Task<BookDto?> GetBookByIdAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id);
        return _mapper.Map<BookDto>(entity);
    }

    public async Task<IEnumerable<BookDto>> SearchBooksAsync(string query)
    {
        var entities = await _repository.SearchAsync(query);
        return _mapper.Map<IEnumerable<BookDto>>(entities);
    }

    public async Task<BookDto> CreateBookAsync(BookDto book)
    {
        var entity = _mapper.Map<Book>(book);
        var created = await _repository.AddAsync(entity);
        return _mapper.Map<BookDto>(created);
    }

    public async Task<bool> UpdateBookAsync(int id, BookDto book)
    {
        var entity = _mapper.Map<Book>(book) with { Id = id };
        return await _repository.UpdateAsync(entity);
    }

    public async Task<bool> DeleteBookAsync(int id)
    {
        return await _repository.DeleteAsync(id);
    }
}
