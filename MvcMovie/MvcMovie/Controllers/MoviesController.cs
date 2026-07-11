using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MvcMovie.Core.Entities;
using MvcMovie.Core.Enums;
using MvcMovie.Core.Interface.Services;
using MvcMovie.Mappings;
using MvcMovie.ViewModels;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Reflection;

public class MoviesController : Controller
{
    private readonly IMovieService _movieService;

    public MoviesController(IMovieService movieService)
    {
        _movieService = movieService;
    }

    // GET: Movies
    public async Task<IActionResult> Index(string movieGenre, string searchString, DateOnly searchDate, int page = 1)
    {
        const int pageSize = 10;

        List<Movie> movies = await _movieService.GetAllMoviesAsync();

        SelectList genres = new SelectList(Enum.GetValues<GenreEnum>()
         .Select(g => new
         {
             Value = (int)g,
             Text = g.GetType()
                     .GetMember(g.ToString())
                     .First()
                     .GetCustomAttribute<DisplayAttribute>()?
                     .GetName() ?? g.ToString()
         }), "Value", "Text");


        if (!string.IsNullOrEmpty(searchString))
        {
            movies = movies.Where(s => s.Title!.ToUpper().Contains(searchString.ToUpper())).ToList();
        }

        if (searchDate != default)
        {
            movies = movies.Where(x => DateOnly.FromDateTime(x.ReleaseDate) == searchDate).ToList();
        }

        if (!string.IsNullOrEmpty(movieGenre))
        {
            movies = movies.Where(x => x.GenreId.ToString() == movieGenre).ToList();
        }

        var totalCount = movies.Count;

        var pagedMovies = movies
            .OrderBy(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(MovieMappings.ToViewModel)
            .ToList();

        var movieGenreVM = new MovieGenreViewModel
        {
            Genres = genres,
            Movies = pagedMovies,
            CurrentPage = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
        };
        

        return View(movieGenreVM);
    }

    // GET: MOVIES/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: MOVIES/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Title,ReleaseDate,GenreId,Price,RatingId")] MovieViewModel movie)
    {
        if (!ModelState.IsValid)
        {
            return View(movie);
        }

        try
        {
            var entry = MovieMappings.ToModel(movie);

            var isCreated = await _movieService.CreateMovieAsync(entry);

            if (!isCreated)
            {
                return View("Error", new ErrorViewModel
                {
                    RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
                });
            }

            return RedirectToAction(nameof(Index));
        }
        catch (Exception)
        {
            return View("Error", new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }

    // GET: Movies/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var movie = await _movieService.GetMovieByIdAsync(id.Value);

        if (movie.Id == 0)
        {
            return NotFound();
        }

        var model = MovieMappings.ToViewModel(movie);

        return View(model);
    }

    // POST: Movies/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Title,ReleaseDate,GenreId,Price,RatingId")] MovieViewModel movie)
    {
        if (id != movie.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(movie);
        }

        try
        {
            var entry = MovieMappings.ToModel(movie);

            var isUpdated = await _movieService.UpdateMovieAsync(entry);

            if (!isUpdated)
            {
                return View("Error", new ErrorViewModel
                {
                    RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
                });
            }
            return RedirectToAction(nameof(Index));
        }
        catch (Exception)
        {
            return View("Error", new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }
        try
        {
            var movie = await _movieService.GetMovieByIdAsync(id.Value);
            if (movie == null)
            {
                return NotFound();
            }

            var model = MovieMappings.ToViewModel(movie);

            return View(model);
        }
        catch (Exception)
        {
            return View("Error", new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }

    // GET: MOVIES/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var movie = await _movieService.GetMovieByIdAsync(id.Value);

        if (movie == null)
        {
            return NotFound();
        }

        var model = MovieMappings.ToViewModel(movie);

        return View(model);
    }

    // POST: Movies/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {

        var isDeleted = await _movieService.DeleteMovieByAsync(id);

        if (!isDeleted)
        {
            return View("Error", new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }

        return RedirectToAction(nameof(Index));
    }

}
