using MvcMovie.Core.Enums;
using MvcMovie.Extensions;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MvcMovie.ViewModels;

public class MovieViewModel
{
    public int Id { get; set; }

    [StringLength(60, MinimumLength = 3)]
    [Required]
    public string? Title { get; set; }

    [Display(Name = "Release Date")]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
    public DateTime ReleaseDate { get; set; }

    [Required]
    [Display(Name = "Genre")]
    public int GenreId { get; set; }

    [Range(1, 100)]
    [DataType(DataType.Currency)]
    [Column(TypeName = "decimal(18, 2)")]
    public decimal Price { get; set; }

    [Required]
    [Display(Name = "Rating")]
    public int RatingId { get; set; }

    public string GenreName => ((GenreEnum)((GenreId != 0) ? GenreId : 0)).GetDisplayName();
    public string RatingName => ((RatingEnum)((RatingId != 0) ? RatingId : 0)).GetDisplayName();

}