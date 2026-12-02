using Application.DTOs.Genres;
using Application.Responses;
using Domain.Filters;

namespace Application.Interfeces;

public interface IGenreService
{
    Task<ApiResponse<bool>> AddGenreAsync(CreateGenreDto dto);
    Task<ApiResponse<bool>> UpdateGenreAsync(UpdateGenreDto dto);
    Task<ApiResponse<bool>> DeleteGenreAsync(int id);
    Task<ApiResponse<GetGenreDto>> GetGenreAsync(int id);
    Task<PagedResponse<List<GetGenreDto>>> GetGenresAsync(GenreFilter? filter);
    Task<ApiResponse<int>> GetGenresAmountAsync(GenreFilter filter);
}