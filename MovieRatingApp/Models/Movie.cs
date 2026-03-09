using System.ComponentModel.DataAnnotations;

namespace MovieRatingApp.Models
{
    public class Movie
    {
        public int MovieId { get; set; }

        [Display(Name = "Movie Name")]
        [Required, StringLength(10, MinimumLength = 2)]
        public string Title { get; set; }

        [Range(1990, 2026)]
        public int ReleaseYear { get; set; }

        [Range(0, 10, ErrorMessage = "Out of range")]
        public double Rating { get; set; }
    }
}
