using BookingApi.Dtos;
namespace BookingApi.Services
{
    public interface IScheduleService
    {
        public Task<List<ScheduleDto>> GetAsync(int? masterId);
        public Task<ScheduleDto> CreateAsync(int masterId, CreateScheduleDto scheduleDto);
        public Task<ScheduleDto> UpdateAsync(int id, int masterId, CreateScheduleDto scheduleDto);
        public Task DeleteAsync(int id, int masterId);
    }
}