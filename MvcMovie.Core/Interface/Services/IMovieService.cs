using MvcMovie.Core.Entities;

namespace MvcMovie.Core.Interface.Services;

public interface IMovieService
{
    Task<List<Movie>> GetAllMoviesAsync();
    Task<bool> CreateMovieAsync(Movie entry);
    Task<Movie> GetMovieByIdAsync(int id);
    Task<bool> UpdateMovieAsync(Movie entry);
    Task<bool> DeleteMovieByAsync(int id);
}
