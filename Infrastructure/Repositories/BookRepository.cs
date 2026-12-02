using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class BookRepository(ApplicationDbContext appDbContext) : IBookRepository
{
    private readonly ApplicationDbContext _context = appDbContext;

    public async Task<bool> AddBookAsync(Book book)
    {
        _context.Books.Add(book);
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<bool> DeleteBookAsync(int id)
    {
        var book = await _context.Books.FirstOrDefaultAsync(x => x.Id == id);
        if (book != null)
        {
            _context.Books.Remove(book);
        }
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<bool> UpdateBookAsync(Book book)
    {
        var b = await _context.Books.FirstOrDefaultAsync(x => x.Id == book.Id);
        if (b != null)
        {
            b.Title = book.Title;
            b.PublishedYear = book.PublishedYear;
            b.TotalCopies = book.TotalCopies;
            b.AuthorId = book.AuthorId;
            b.GenreId = book.GenreId;
        }
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<Book> GetBookAsync(int id)
    {
        var book = await _context.Books.FirstOrDefaultAsync(x => x.Id == id);
        return book ?? new();
    }

    public async Task<(List<Book> Books, int TotalRecords)> GetBooksAsync(BookFilter filter)
    {
        var books = _context.Books.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Title))
        {
            books = books.Where(x => x.Title.ToLower().Contains(filter.Title.ToLower()));
        }

        if (filter.AuthorId.HasValue)
        {
            books = books.Where(x => x.AuthorId == filter.AuthorId);
        }

        if (filter.GenreId.HasValue)
        {
            books = books.Where(x => x.GenreId == filter.GenreId);
        }

        if (filter.MinYear.HasValue)
        {
            books = books.Where(x => x.PublishedYear >= filter.MinYear.Value);
        }

        if (filter.MaxYear.HasValue)
        {
            books = books.Where(x => x.PublishedYear <= filter.MaxYear.Value);
        }

        var totalRecords = await books.CountAsync();
        var offset = ((long)filter.Page - 1) * filter.PageSize;
        if (offset > int.MaxValue)
        {
            return (new List<Book>(), totalRecords);
        }

        var pageBooks = await books
            .OrderBy(x => x.Id)
            .Skip((int)offset)
            .Take(filter.PageSize)
            .ToListAsync();

        return (pageBooks, totalRecords);
    }

    public async Task<int> GetBookAmountAsync(BookFilter filter)
    {
        var books = _context.Books.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Title))
        {
            books = books.Where(x => x.Title.ToLower().Contains(filter.Title.ToLower()));
        }

        if (filter.AuthorId.HasValue)
        {
            books = books.Where(x => x.AuthorId == filter.AuthorId);
        }

        if (filter.GenreId.HasValue)
        {
            books = books.Where(x => x.GenreId == filter.GenreId);
        }

        if (filter.MinYear.HasValue)
        {
            books = books.Where(x => x.PublishedYear >= filter.MinYear.Value);
        }

        if (filter.MaxYear.HasValue)
        {
            books = books.Where(x => x.PublishedYear <= filter.MaxYear.Value);
        }

        return await books.CountAsync();
    }

    public async Task<int> GetMinPublishedYearByAuthorAsync(int authorId)
    {
        return await _context.Books.Where(x => x.AuthorId == authorId).MinAsync(x => (int?)x.PublishedYear) ?? 0;
    }

    public async Task<int> GetMaxPublishedYearByAuthorAsync(int authorId)
    {
        return await _context.Books.Where(x => x.AuthorId == authorId).MaxAsync(x => (int?)x.PublishedYear) ?? 0;
    }

    public async Task<int> GetMinPublishedYearByGenreAsync(int genreId)
    {
        return await _context.Books.Where(x => x.GenreId == genreId).MinAsync(x => (int?)x.PublishedYear) ?? 0;
    }

    public async Task<int> GetMaxPublishedYearByGenreAsync(int genreId)
    {
        return await _context.Books.Where(x => x.GenreId == genreId).MaxAsync(x => (int?)x.PublishedYear) ?? 0;
    }

    public async Task<int> GetAmountByPublishedYearAsync(int year)
    {
        return await _context.Books.CountAsync(x => x.PublishedYear == year);
    }

    public async Task<int> GetAmountByGenreAsync(int genreId)
    {
        return await _context.Books.CountAsync(x => x.GenreId == genreId);
    }
}