using System.Net.Http;
using System.Net.Http.Json;
using MiniDashboard.Core.Models;

namespace MiniDashboard.App.Services;

public interface IBookApiService
{
    Task<IEnumerable<BookDto>> GetAllBooksAsync();
    Task<IEnumerable<BookDto>> SearchBooksAsync(string query);
    Task<BookDto> CreateBookAsync(BookDto book);
    Task UpdateBookAsync(BookDto book);
    Task DeleteBookAsync(int id);
}

public class BookApiService : IBookApiService
{
    private readonly HttpClient _httpClient;

    public BookApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<IEnumerable<BookDto>> GetAllBooksAsync() 
        => await _httpClient.GetFromJsonAsync<IEnumerable<BookDto>>("api/books") ?? Array.Empty<BookDto>();

    public async Task<IEnumerable<BookDto>> SearchBooksAsync(string query) 
        => await _httpClient.GetFromJsonAsync<IEnumerable<BookDto>>($"api/books/search?query={Uri.EscapeDataString(query)}") ?? Array.Empty<BookDto>();

    public async Task<BookDto> CreateBookAsync(BookDto book)
    {
        var response = await _httpClient.PostAsJsonAsync("api/books", book);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<BookDto>() ?? book;
    }

    public async Task UpdateBookAsync(BookDto book)
    {
        var response = await _httpClient.PutAsJsonAsync($"api/books/{book.Id}", book);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteBookAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"api/books/{id}");
        response.EnsureSuccessStatusCode();
    }
}
