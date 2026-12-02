using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class GenreRepository(ApplicationDbContext appDbContext) : IGenreRepository
{
    private readonly ApplicationDbContext _context = appDbContext;

    public async Task<bool> AddGenreAsync(Genre genre)
    {
        _context.Genres.Add(genre);
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<bool> DeleteGenreAsync(int id)
    {
        var genre = await _context.Genres.FirstOrDefaultAsync(x => x.Id == id);
        if (genre != null)
        {
            _context.Genres.Remove(genre);
        }
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<bool> UpdateGenreAsync(Genre genre)
    {
        var g = await _context.Genres.FirstOrDefaultAsync(x => x.Id == genre.Id);
        if (g != null)
        {
            g.Name = genre.Name;
        }
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<Genre> GetGenreAsync(int id)
    {
        var genre = await _context.Genres.FirstOrDefaultAsync(x => x.Id == id);
        return genre ?? new();
    }

    public async Task<(List<Genre> Genres, int TotalRecords)> GetGenresAsync(GenreFilter filter)
    {
        var genres = _context.Genres.AsNoTracking().AsQueryable();

        if (filter.HasBooks.HasValue)
        {
            genres = genres.Where(x => x.Books.Any() == filter.HasBooks.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.Name))
        {
            genres = genres.Where(x => x.Name.ToLower().Contains(filter.Name.ToLower()));
        }

        var totalRecords = await genres.CountAsync();
        var offset = ((long)filter.Page - 1) * filter.PageSize;
        if (offset > int.MaxValue)
        {
            return (new List<Genre>(), totalRecords);
        }

        var pageGenres = await genres
            .OrderBy(x => x.Id)
            .Skip((int)offset)
            .Take(filter.PageSize)
            .ToListAsync();

        return (pageGenres, totalRecords);
    }

    public async Task<int> GetGenresAmountAsync(GenreFilter filter)
    {
        var genres = _context.Genres.AsNoTracking().AsQueryable();

        if (filter.HasBooks.HasValue)
        {
            genres = genres.Where(x => x.Books.Any() == filter.HasBooks.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.Name))
        {
            genres = genres.Where(x => x.Name.ToLower().Contains(filter.Name.ToLower()));
        }

        return await genres.CountAsync();
    }
}