using Domain.Filters;
using Domain.Models;

namespace Domain.Interfaces;

public interface IBookRepository
{
    Task<bool> AddBookAsync(Book book);
    Task<bool> UpdateBookAsync(Book book);
    Task<bool> DeleteBookAsync(int id);
    Task<Book> GetBookAsync(int id);
    Task<(List<Book> Books, int TotalRecords)> GetBooksAsync(BookFilter filter);
    Task<int> GetBookAmountAsync(BookFilter filter);
    Task<int> GetMinPublishedYearByAuthorAsync(int authorId);
    Task<int> GetMaxPublishedYearByAuthorAsync(int authorId);
    Task<int> GetMinPublishedYearByGenreAsync(int genreId);
    Task<int> GetMaxPublishedYearByGenreAsync(int genreId);
    Task<int> GetAmountByPublishedYearAsync(int year);
    Task<int> GetAmountByGenreAsync(int genreId);
}