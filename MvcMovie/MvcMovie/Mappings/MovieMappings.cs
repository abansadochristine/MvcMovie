using MvcMovie.Core.Entities;
using MvcMovie.ViewModels;

namespace MvcMovie.Mappings;

public static class MovieMappings
{
    public static MovieViewModel ToViewModel(Movie movie)
    {
        return new MovieViewModel
        {
            Id = movie.Id,
            Title = movie.Title,
            GenreId = movie.GenreId,
            ReleaseDate = movie.ReleaseDate,
            Price = movie.Price,
            RatingId = movie.RatingId
        };
    }

    public static Movie ToModel(MovieViewModel movie)
    {
        return new Movie
        {
            Id = movie.Id,
            Title = movie.Title,
            GenreId = movie.GenreId,
            ReleaseDate = movie.ReleaseDate,
            Price = movie.Price,
            RatingId = movie.RatingId
        };
    }
}
