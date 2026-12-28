using ECommerceApi.DTOs.UserDto;
namespace ECommerceApi.Services.Interfaces.User
{
    public interface IAuthService
    {
        Task<AuthResponseDto?> RegistrarAsync(RegistrarUserDto dto);
        Task<AuthResponseDto?> LoginAsync(LoginDto dto);
    }
}
