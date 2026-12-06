using System.ComponentModel.DataAnnotations;

namespace BookingApi.Dtos
{
    public class CreateServiceDto
    {
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = null!;
        [Range(1, 500)]
        public int DurationMin { get; set; }
        [Range(0, 9999999999999)]
        public decimal Price { get; set; }
    }
}