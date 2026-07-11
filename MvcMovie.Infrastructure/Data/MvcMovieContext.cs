using Microsoft.EntityFrameworkCore;
using MvcMovie.Core.Entities;

namespace MvcMovie.Infrastructure.Data;

public class MvcMovieContext : DbContext
{
    public MvcMovieContext(DbContextOptions<MvcMovieContext> options)
        : base(options)
    {
    }

    public DbSet<Movie> Movie { get; set; } = default!;
}
