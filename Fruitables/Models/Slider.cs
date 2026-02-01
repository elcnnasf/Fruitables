using System.ComponentModel.DataAnnotations;

namespace Fruitables.Models
{
    public class Slider
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Başlıq daxil edin")]
        public string Title { get; set; }

        public string Description { get; set; }

        public string ImageUrl { get; set; } // required deyil
    }
}
