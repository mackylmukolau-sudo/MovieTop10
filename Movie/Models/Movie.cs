using System.ComponentModel.DataAnnotations;

namespace Movies.Models
{
    public class FilmEntry
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Назва обов'язкова")]
        [StringLength(200, ErrorMessage = "Назва не може перевищувати 200 символів")]
        [Display(Name = "Назва")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Режисер обов'язковий")]
        [StringLength(150, ErrorMessage = "Ім'я режисера не може перевищувати 150 символів")]
        [Display(Name = "Режисер")]
        public string Director { get; set; } = string.Empty;

        [Required(ErrorMessage = "Жанр обов'язковий")]
        [StringLength(100, ErrorMessage = "Жанр не може перевищувати 100 символів")]
        [Display(Name = "Жанр")]
        public string Genre { get; set; } = string.Empty;

        [Required(ErrorMessage = "Рік випуску обов'язковий")]
        [Range(1888, 2100, ErrorMessage = "Рік повинен бути між 1888 та 2100")]
        [Display(Name = "Рік випуску")]
        public int ReleaseYear { get; set; }

        [Display(Name = "Постер (шлях до фото)")]
        [StringLength(500)]
        public string? PosterPath { get; set; }

        [Required(ErrorMessage = "Опис обов'язковий")]
        [StringLength(2000, ErrorMessage = "Опис не може перевищувати 2000 символів")]
        [Display(Name = "Опис")]
        public string Description { get; set; } = string.Empty;
    }
}
