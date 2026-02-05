using MiniDashboard.Infrastructure.Entities;

namespace MiniDashboard.Infrastructure.Repositories;

public interface IBookRepository
{
    Task<IEnumerable<Book>> GetAllAsync();
    Task<Book?> GetByIdAsync(int id);
    Task<IEnumerable<Book>> SearchAsync(string query);
    Task<Book> AddAsync(Book entity);
    Task<bool> UpdateAsync(Book entity);
    Task<bool> DeleteAsync(int id);
}

public class BookRepository : IBookRepository
{
    private static readonly List<Book> _books = new()
    {
        new Book
        {
            Id = 1,
            Title = "C# in Depth",
            Author = "Jon Skeet",
            ISBN = "9781617294532",
            Year = 2019
        },
        new Book
        {
            Id = 2,
            Title = "Clean Code",
            Author = "Robert C. Martin",
            ISBN = "9780132350884",
            Year = 2008
        }
    };

    public async Task<IEnumerable<Book>> GetAllAsync() => await Task.FromResult(_books);

    public async Task<Book?> GetByIdAsync(int id) => await Task.FromResult(_books.FirstOrDefault(b => b.Id == id));

    public async Task<IEnumerable<Book>> SearchAsync(string query)
    {
        var result = _books.Where(b => b.Title.Contains(query, StringComparison.OrdinalIgnoreCase) || 
                                     b.Author.Contains(query, StringComparison.OrdinalIgnoreCase));
        return await Task.FromResult(result);
    }

    public async Task<Book> AddAsync(Book entity)
    {
        var nextId = _books.Any() ? _books.Max(b => b.Id) + 1 : 1;
        var newEntity = entity with { Id = nextId };
        _books.Add(newEntity);
        return await Task.FromResult(newEntity);
    }

    public async Task<bool> UpdateAsync(Book entity)
    {
        var index = _books.FindIndex(b => b.Id == entity.Id);
        if (index == -1) return false;
        _books[index] = entity;
        return await Task.FromResult(true);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = _books.FirstOrDefault(b => b.Id == id);
        if (entity == null) return false;
        _books.Remove(entity);
        return await Task.FromResult(true);
    }
}
