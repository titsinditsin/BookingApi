namespace BookingApi.Dtos
{
    public class ScheduleDto
    {
        public int Id { get; set; }
        public int MasterId { get; set; }
        public DayOfWeek DayOfWeek { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
    }
}