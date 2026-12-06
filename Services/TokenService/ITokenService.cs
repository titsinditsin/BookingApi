using BookingApi.Models;
namespace BookingApi.Services
{
    public interface ITokenService
    {
        public string GenerateToken(User user);
    }
}