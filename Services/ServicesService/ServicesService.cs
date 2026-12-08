using BookingApi.Data;
using BookingApi.Dtos;
using BookingApi.Exceptions;
using BookingApi.Models;
using Microsoft.EntityFrameworkCore;
namespace BookingApi.Services
{
    public class ServicesService : IServicesService
    {
        private readonly BookingDbContext _context;
        public ServicesService(BookingDbContext context)
        {
            _context = context;
        }
        private async Task UserAccessAsync(int masterId)
        {

            UserRole? role = await _context.Users
            .Where(u => u.Id == masterId)
            .Select(u => (UserRole?)u.Role)
            .FirstOrDefaultAsync();

            if (role == null)
                throw new UnauthorizedException("Invalid credentials");
            if (role != UserRole.Master)
                throw new ForbiddenException();
        }
        public async Task<List<ServiceDto>> GetAllAsync()
        {
            return await _context.Services
                .AsNoTracking()
                .Select(s => new ServiceDto 
                {
                    Id = s.Id,
                    MasterId = s.MasterId,
                    Title = s.Title,
                    DurationMin = s.DurationMin,
                    Price = s.Price
                })
                .ToListAsync();
        }
        public async Task<ServiceDto> GetByIdAsync(int id)
        {
            var ser = await _context.Services.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id);
            if (ser == null)
                throw new NotFoundException();
            else
            {
                return new ServiceDto {
                    Id = id,
                    MasterId = ser.MasterId,
                    Title = ser.Title,
                    DurationMin = ser.DurationMin,
                    Price = ser.Price
                };
            }
        }
        public async Task<ServiceDto> CreateAsync(int masterId, CreateServiceDto dto)
        {
            await UserAccessAsync(masterId);

            decimal roundedPrice = decimal.Round(dto.Price, 2);
            if (roundedPrice != dto.Price)
                throw new BadRequestException("Price must have at most 2 decimal places");
            var service = new Service
                {
                    MasterId = masterId,
                    Title = dto.Title.Trim(),
                    DurationMin = dto.DurationMin,
                    Price = roundedPrice
            };
            
            _context.Services.Add(service);
            await _context.SaveChangesAsync();

            return new ServiceDto
            {
                Id = service.Id,
                MasterId = masterId,
                Title = service.Title,
                DurationMin = service.DurationMin,
                Price = service.Price
            };
        }
        public async Task<ServiceDto> UpdateAsync(int id, int masterId, CreateServiceDto dto)
        {
            await UserAccessAsync(masterId);

            decimal roundedPrice = decimal.Round(dto.Price, 2);
            if (roundedPrice != dto.Price)
                throw new BadRequestException("Price must have at most 2 decimal places");

            var service = await _context.Services.FirstOrDefaultAsync(s => s.Id == id);
            if (service == null)
                throw new NotFoundException();
            if (service.MasterId != masterId)
                throw new ForbiddenException();
            
            service.Title = dto.Title.Trim();
            service.DurationMin = dto.DurationMin;
            service.Price = roundedPrice;

            await _context.SaveChangesAsync();
            return new ServiceDto
            {
                Id = service.Id,
                MasterId = service.MasterId,
                Title = service.Title,
                DurationMin = service.DurationMin,
                Price = roundedPrice
            };
        }
        public async Task DeleteAsync(int id, int masterId)
        {
            await UserAccessAsync(masterId);
            var service = await _context.Services.FindAsync(id);
            if (service == null) 
                throw new NotFoundException();
            if (service.MasterId != masterId)
                throw new ForbiddenException();
            _context.Services.Remove(service);
            await _context.SaveChangesAsync();
        }
    }   
}