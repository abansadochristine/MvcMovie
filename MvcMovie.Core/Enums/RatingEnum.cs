using System.ComponentModel.DataAnnotations;

namespace MvcMovie.Core.Enums;

public enum RatingEnum
{ 
    [Display(Name = "G")]
    G = 1,

    [Display(Name = "PG")]
    PG = 2,
        
    [Display(Name = "PG-13")]
    PG13 = 3,

    [Display(Name = "R")]
    R = 4,

    [Display(Name = "NC-17")]
    NC17 = 5
}
