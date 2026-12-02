using Domain.Filters;
using Domain.Models;

namespace Domain.Interfaces;

public interface IAuthorRepository
{
    Task<bool> AddAuthorAsync(Author author);
    Task<bool> UpdateAuthorAsync(Author author);
    Task<bool> DeleteAuthorAsync(int id);
    Task<Author> GetAuthorAsync(int id);
    Task<(List<Author> Authors, int TotalRecords)> GetAuthorsAsync(AuthorFilter filter);
    Task<int> GetAuthorsAmountAsync(AuthorFilter filter);
}