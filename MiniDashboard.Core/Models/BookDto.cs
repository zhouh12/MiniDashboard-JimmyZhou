namespace MiniDashboard.Core.Models;

public record BookDto
{
    public int Id { get; init; }
    public required string Title { get; init; }
    public required string Author { get; init; }
    public required string ISBN { get; init; }
    public int Year { get; init; }
};
