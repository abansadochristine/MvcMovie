using Microsoft.AspNetCore.Mvc.Rendering;

namespace MvcMovie.ViewModels;

public class MovieGenreViewModel
{
    public List<MovieViewModel>? Movies { get; set; }
    public SelectList? Genres { get; set; }
    public string? MovieGenre { get; set; }
    public string? SearchString { get; set; }
    public DateOnly? SearchDate { get; set; }
    public int CurrentPage { get; set; }

    public int TotalPages { get; set; }

    public int PageSize { get; set; }

    public int TotalCount { get; set; }
}