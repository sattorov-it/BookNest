namespace Domain.Filters;

public class BookFilter
{
    public string? Title { get; set; }

    public int? AuthorId { get; set; }

    public int? GenreId { get; set; }

    public int? MinYear { get; set; }

    public int? MaxYear { get; set; }

    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}