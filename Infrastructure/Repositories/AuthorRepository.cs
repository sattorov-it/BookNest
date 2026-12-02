using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class AuthorRepository(ApplicationDbContext appDbContext) : IAuthorRepository
{
    private readonly ApplicationDbContext _context = appDbContext;

    public async Task<bool> AddAuthorAsync(Author author)
    {
        _context.Authors.Add(author);
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<bool> DeleteAuthorAsync(int id)
    {
        var author = await _context.Authors.FirstOrDefaultAsync(x => x.Id == id);
        if (author != null)
        {
            _context.Authors.Remove(author);
        }
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<bool> UpdateAuthorAsync(Author author)
    {
        var a = await _context.Authors.FirstOrDefaultAsync(x => x.Id == author.Id);
        if (a != null)
        {
            a.Fullname = author.Fullname;
            a.Country = author.Country;
            a.BirthYear = author.BirthYear;
        }
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<Author> GetAuthorAsync(int id)
    {
        var author = await _context.Authors.FirstOrDefaultAsync(x => x.Id == id);
        return author ?? new();
    }

    public async Task<(List<Author> Authors, int TotalRecords)> GetAuthorsAsync(AuthorFilter filter)
    {
        var authors = _context.Authors.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Fullname))
        {
            authors = authors.Where(x => x.Fullname.ToLower().Contains(filter.Fullname.ToLower()));
        }

        if (!string.IsNullOrWhiteSpace(filter.Country))
        {
            authors = authors.Where(x => x.Country.ToLower().Contains(filter.Country.ToLower()));
        }

        var totalRecords = await authors.CountAsync();
        var offset = ((long)filter.Page - 1) * filter.PageSize;
        if (offset > int.MaxValue)
        {
            return (new List<Author>(), totalRecords);
        }

        var pageAuthors = await authors
            .OrderBy(x => x.Id)
            .Skip((int)offset)
            .Take(filter.PageSize)
            .ToListAsync();

        return (pageAuthors, totalRecords);
    }

    public async Task<int> GetAuthorsAmountAsync(AuthorFilter filter)
    {
        var authors = _context.Authors.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Fullname))
        {
            authors = authors.Where(x => x.Fullname.ToLower().Contains(filter.Fullname.ToLower()));
        }

        if (!string.IsNullOrWhiteSpace(filter.Country))
        {
            authors = authors.Where(x => x.Country.ToLower().Contains(filter.Country.ToLower()));
        }

        return await authors.CountAsync();
    }
}