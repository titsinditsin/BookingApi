using BookingApi.Data;
using BookingApi.Dtos;
using BookingApi.Exceptions;
using BookingApi.Models;
using Microsoft.EntityFrameworkCore;


namespace BookingApi.Services
{
    public class ScheduleService : IScheduleService
    {
        private readonly BookingDbContext _context;
        public ScheduleService(BookingDbContext context)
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
        public async Task<List<ScheduleDto>> GetAsync(int? masterId)
        {
            IQueryable<Schedule> query = _context.Schedules.AsNoTracking();
            query = query.Where(s => s.Master.Role == UserRole.Master);

            if (masterId != null)
            {
                if (!await _context.Users.AnyAsync(u => u.Id == masterId.Value))
                    throw new NotFoundException();

                query = query.Where(s => s.MasterId == masterId.Value);
            }

            return await query
                .OrderBy(s => s.DayOfWeek)
                .ThenBy(s => s.StartTime)
                .Select(s => new ScheduleDto
                {
                    Id = s.Id,
                    MasterId = s.MasterId,
                    DayOfWeek = s.DayOfWeek,
                    StartTime = s.StartTime,
                    EndTime = s.EndTime
                })
                .ToListAsync();
        }
        public async Task<ScheduleDto> CreateAsync(int masterId, CreateScheduleDto scheduleDto)
        {
            await UserAccessAsync(masterId);

            if (scheduleDto.StartTime >= scheduleDto.EndTime)
                throw new BadRequestException("StartTime must be earlier than EndTime");
            if (!Enum.IsDefined(scheduleDto.DayOfWeek))
                throw new BadRequestException("Invalid day of week");
            
            if (await _context.Schedules.AnyAsync(s =>
                s.MasterId == masterId &&
                s.DayOfWeek == scheduleDto.DayOfWeek &&
                s.StartTime < scheduleDto.EndTime &&
                s.EndTime > scheduleDto.StartTime ))
            {
                throw new ConflictException("Schedule overlaps with an existing shift");
            }


            var schedule = new Schedule
            {
                MasterId = masterId,
                DayOfWeek = scheduleDto.DayOfWeek,
                StartTime = scheduleDto.StartTime,
                EndTime = scheduleDto.EndTime
            };
            _context.Schedules.Add(schedule);
            await _context.SaveChangesAsync();
            return new ScheduleDto
            {
                Id = schedule.Id,
                MasterId = masterId,
                DayOfWeek = schedule.DayOfWeek,
                StartTime = schedule.StartTime,
                EndTime = schedule.EndTime
            };
        }
        public async Task<ScheduleDto> UpdateAsync(int id, int masterId, CreateScheduleDto scheduleDto)
        {
            await UserAccessAsync(masterId);

            if (scheduleDto.StartTime >= scheduleDto.EndTime )
                throw new BadRequestException("StartTime must be earlier than EndTime");
            if (!Enum.IsDefined(scheduleDto.DayOfWeek))
                throw new BadRequestException("Invalid day of week");

            var schedule = await _context.Schedules.FirstOrDefaultAsync(s => s.Id == id);
            if (schedule == null)
                throw new NotFoundException();
            if (schedule.MasterId != masterId)
                throw new ForbiddenException();
            if (await _context.Schedules.AnyAsync(s =>
                s.MasterId == masterId &&
                s.DayOfWeek == scheduleDto.DayOfWeek &&
                s.StartTime < scheduleDto.EndTime &&
                s.EndTime > scheduleDto.StartTime &&
                s.Id != id))
            {
                throw new ConflictException("Schedule overlaps with an existing shift");
            }
            schedule.DayOfWeek = scheduleDto.DayOfWeek;
            schedule.StartTime = scheduleDto.StartTime;
            schedule.EndTime = scheduleDto.EndTime;

            await _context.SaveChangesAsync();
            return new ScheduleDto
            {
                Id = schedule.Id,
                MasterId = schedule.MasterId,
                DayOfWeek = schedule.DayOfWeek,
                StartTime = schedule.StartTime,
                EndTime = schedule.EndTime
            };
        }
        public async Task DeleteAsync(int id, int masterId)
        {
            await UserAccessAsync(masterId);

            var schedule = await _context.Schedules.FirstOrDefaultAsync(s => s.Id == id);
            if (schedule == null)
                throw new NotFoundException();
            if (schedule.MasterId != masterId)
                throw new ForbiddenException();
            _context.Schedules.Remove(schedule);
            await _context.SaveChangesAsync();
        }
    }
}