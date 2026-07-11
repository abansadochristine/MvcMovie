using Microsoft.EntityFrameworkCore;

using MvcMovie.Core.Entities;

namespace MvcMovie.Infrastructure.Data;

public class MovieSeeding
{
    private readonly MvcMovieContext _context;
    public MovieSeeding(MvcMovieContext context)
    {
        _context = context;
    }

    public async Task SeedMovies()
    {
        var random = new Random();

        if (!_context.Movie.Any())
        {
            var movies = new List<Movie>();

            for (int i = 1; i <= 1000; i++)
            {
                var movie = new Movie
                {
                    Title = $"Movie {i}",
                    GenreId = random.Next(1, 4),
                    ReleaseDate = DateTime.Now.AddDays(-random.Next(0, 3650)),
                    Price = (decimal)(random.NextDouble() * 20 + 5),
                    RatingId = random.Next(1, 6)
                };

                movies.Add(movie);
            }

            _context.Movie.AddRange(movies);
            await _context.SaveChangesAsync();
        }

        if (_context.Movie.All(m => m.RatingId == 0))
        {
            var movies = await _context.Movie.ToListAsync();

            foreach (var movie in movies)
            {
                movie.RatingId = random.Next(1, 6);
            }

            await _context.SaveChangesAsync();
        }
    }
}
