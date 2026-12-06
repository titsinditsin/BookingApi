using System.ComponentModel.DataAnnotations;

namespace BookingApi.Dtos
{
    public class ServiceDto
    {
        public int Id { get; set; }
        public int MasterId {get; set;}
        public string Title { get; set; } = null!;
        public int DurationMin { get; set; }
        public decimal Price { get; set; }
    }
}