using Application.DTOs.Authors;
using Application.Responses;
using Domain.Filters;

namespace Application.Interfaces;

public interface IAuthorService
{
    Task<ApiResponse<bool>> AddAuthorAsync(CreateAuthorDto dto);
    Task<ApiResponse<bool>> UpdateAuthorAsync(UpdateAuthorDto dto);
    Task<ApiResponse<bool>> DeleteAuthorAsync(int id);
    Task<ApiResponse<GetAuthorDto>> GetAuthorAsync(int id);
    Task<PagedResponse<List<GetAuthorDto>>> GetAuthorsAsync(AuthorFilter? filter);
    Task<ApiResponse<int>> GetAuthorsAmountAsync(AuthorFilter filter);
}