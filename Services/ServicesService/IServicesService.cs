using BookingApi.Dtos;
namespace BookingApi.Services
{
    public interface IServicesService
    {
        public Task<List<ServiceDto>> GetAllAsync();
        public Task<ServiceDto> GetByIdAsync(int id);
        public Task<ServiceDto> CreateAsync(int masterid, CreateServiceDto dto);
        public Task<ServiceDto> UpdateAsync(int id, int masterId, CreateServiceDto dto);
        public Task DeleteAsync(int id, int masterId);
    }
}