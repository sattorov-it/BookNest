namespace Domain.Filters;

public class GenreFilter
{
    public string? Name { get; set; }

    public bool? HasBooks { get; set; }

    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}