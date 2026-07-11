using Microsoft.EntityFrameworkCore;
using MvcMovie.Core.Entities;
using MvcMovie.Core.Interface.Repositories;
using MvcMovie.Infrastructure.Data;


namespace MvcMovie.Infrastructure.Repositories;

public class MovieRepository : IMovieRepository
{
    private readonly IDbContextFactory<MvcMovieContext> _context;
    public MovieRepository(IDbContextFactory<MvcMovieContext> context)
    {
        _context = context;
    }

    public async Task<List<Movie>> GetAllMoviesAsync()
    {
        using var dbContext = _context.CreateDbContext();

        return await dbContext.Movie.ToListAsync();
    }

    public async Task<bool> CreateMovieAsync(Movie entry)
    {
        using var dbContext = _context.CreateDbContext();

        await dbContext.Movie.AddAsync(entry);

        return await dbContext.SaveChangesAsync() > 0;
    }

    public async Task<Movie> GetMovieByIdAsync(int id)
    {
        using var dbContext = _context.CreateDbContext();

        return await dbContext.Movie.FindAsync(id) ?? new Movie();
    }
    public async Task<bool> UpdateMovieAsync(Movie entry)
    {
        using var dbContext = _context.CreateDbContext();

        dbContext.Movie.Update(entry);

        return await dbContext.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteMovieByAsync(int id)
    {
        using var dbContext = _context.CreateDbContext();

        var movie = await dbContext.Movie.FindAsync(id);

        if (movie != null)
        {
            dbContext.Movie.Remove(movie);
        }

        return await dbContext.SaveChangesAsync() > 0;
    }

}
