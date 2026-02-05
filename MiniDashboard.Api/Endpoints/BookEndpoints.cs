using Microsoft.AspNetCore.Mvc;
using MiniDashboard.Core.Models;
using MiniDashboard.Core.Services;

namespace MiniDashboard.Api.Endpoints;

internal static class BookEndpoints
{
    public static WebApplication MapBookEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/books");

        group.MapGet("/", async (IBookService service) => 
            Results.Ok(await service.GetAllBooksAsync()));

        group.MapGet("/{id:int}", async (int id, IBookService service) =>
        {
            var book = await service.GetBookByIdAsync(id);
            return book is not null ? Results.Ok(book) : Results.NotFound();
        });

        group.MapGet("/search", async ([FromQuery] string query, IBookService service) => 
            Results.Ok(await service.SearchBooksAsync(query)));

        group.MapPost("/", async (BookDto book, IBookService service) =>
        {
            var created = await service.CreateBookAsync(book);
            return Results.Created($"/api/books/{created.Id}", created);
        });

        group.MapPut("/{id:int}", async (int id, BookDto book, IBookService service) =>
        {
            var success = await service.UpdateBookAsync(id, book);
            return success ? Results.NoContent() : Results.NotFound();
        });

        group.MapDelete("/{id:int}", async (int id, IBookService service) =>
        {
            var success = await service.DeleteBookAsync(id);
            return success ? Results.NoContent() : Results.NotFound();
        });

        return app;
    }
}
