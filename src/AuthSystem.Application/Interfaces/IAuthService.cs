using AuthSystem.Application.DTOs;
using AuthSystem.Domain.Entities;

namespace AuthSystem.Application.Interfaces;

public interface IAuthService
{
    Task<User> RegisterAsync(RegisterUserDto input);
    Task<AuthResponseDto?> LoginAsync(LoginUserDto input);
}
