using Application.DTOs.Genres;
using Application.Interfeces;
using Application.Responses;
using Domain.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class GenreController(IGenreService genreService) : ControllerBase
{
    private IGenreService service = genreService;

    [HttpGet]
    public async Task<PagedResponse<List<GetGenreDto>>> GetGenresAsync([FromQuery] GenreFilter filter)
    {
        return await service.GetGenresAsync(filter);
    }

    [HttpGet("{id:int}")]
    public async Task<ApiResponse<GetGenreDto>> GetGenreAsync(int id)
    {
        return await service.GetGenreAsync(id);
    }

    [HttpPost]
    public async Task<ApiResponse<bool>> AddGenreAsync(CreateGenreDto dto)
    {
        return await service.AddGenreAsync(dto);
    }

    [HttpPut]
    public async Task<ApiResponse<bool>> UpdateGenreAsync(UpdateGenreDto dto)
    {
        return await service.UpdateGenreAsync(dto);
    }

    [HttpDelete]
    public async Task<ApiResponse<bool>> DeleteGenreAsync(int id)
    {
        return await service.DeleteGenreAsync(id);
    }

    [HttpGet("amount")]
    public async Task<ApiResponse<int>> GetGenresAmountAsync([FromQuery] GenreFilter filter)
    {
        return await service.GetGenresAmountAsync(filter);
    }
}