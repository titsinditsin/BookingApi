using BookingApi.Data;
using BookingApi.Dtos;
using BookingApi.Exceptions;
using BookingApi.Models;
using Microsoft.EntityFrameworkCore;
using Npgsql;
namespace BookingApi.Services
{
    public class AuthService : IAuthService
    {
        private readonly BookingDbContext _context;
        private readonly ITokenService _tokenService;

        public AuthService(BookingDbContext context, ITokenService tokenService)
        {
            _context = context;
            _tokenService = tokenService;
        }

        public async Task<UserDto> RegisterAsync(RegisterDto regData)
        {
            string normalizedName = regData.Name.Trim();
            if (normalizedName.Length > 40 || normalizedName.Length < 3)
                throw new BadRequestException("Name must be between 3 and 40 characters");
            string normalizedEmail = regData.Email.Trim().ToLowerInvariant();
            if (await _context.Users.AnyAsync(e => e.Email == normalizedEmail))
            {
                throw new EmailInUseException();
            }
            
            var user = new User
            {
                Email = normalizedEmail,
                PasswordHash = BCrypt.Net.BCrypt.EnhancedHashPassword(regData.Password),
                Name = normalizedName,
                Role = UserRole.Client
            };
            _context.Users.Add(user);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (
                                                ex.InnerException is PostgresException pgEx &&
                                                pgEx.SqlState == PostgresErrorCodes.UniqueViolation &&
                                                pgEx.ConstraintName == "IX_Users_Email")
            {
                throw new EmailInUseException();
            }
            return new UserDto
            {
                Email = user.Email,
                Id = user.Id,
                Name = normalizedName,
                Role = user.Role
            };
        }

        public async Task<LoginResultDto> LoginAsync(LoginDto dto)
        {
            var email = dto.Email.Trim().ToLowerInvariant();
            User? userLogin = await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Email == email);
            if (userLogin == null || !BCrypt.Net.BCrypt.EnhancedVerify(dto.Password, userLogin.PasswordHash))
            {
                throw new UnauthorizedException("Incorrect email address or password");
            }

            UserDto userDtoReturn = new UserDto
            {
                Id = userLogin.Id,
                Email = userLogin.Email,
                Name = userLogin.Name,
                Role = userLogin.Role
            };
            string userToken = _tokenService.GenerateToken(userLogin);
            return new LoginResultDto
            {
                User = userDtoReturn,
                Token = userToken
            };
            
        }
    }
}