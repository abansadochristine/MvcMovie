using System.ComponentModel.DataAnnotations;

namespace MvcMovie.Core.Enums;

public enum GenreEnum
{

    [Display(Name = "Action")]
    Action = 1,

    [Display(Name = "Comedy")]
    Comedy = 2,

    [Display(Name = "Romance")]
    Romance = 3
}
