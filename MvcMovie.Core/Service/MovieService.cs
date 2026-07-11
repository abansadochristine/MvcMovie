using MvcMovie.Core.Entities;
using MvcMovie.Core.Interface.Repositories;
using MvcMovie.Core.Interface.Services;


namespace MvcMovie.Core.Service
{
    public class MovieService : IMovieService
    {
        private readonly IMovieRepository _movieRepository;

        public MovieService(IMovieRepository movieRepository)
        {
            _movieRepository = movieRepository;
        }

        public async Task<List<Movie>> GetAllMoviesAsync()
        {
            return await _movieRepository.GetAllMoviesAsync();
        }

        public async Task<bool> CreateMovieAsync(Movie entry)
        {
            return await _movieRepository.CreateMovieAsync(entry);
        }

        public async Task<Movie> GetMovieByIdAsync(int id)
        {
            return await _movieRepository.GetMovieByIdAsync(id);
        }

        public async Task<bool> UpdateMovieAsync(Movie entry)
        {
            return await _movieRepository.UpdateMovieAsync(entry);
        }

        public async Task<bool> DeleteMovieByAsync(int id)
        {
            return await _movieRepository.DeleteMovieByAsync(id);
        }

    }
}
