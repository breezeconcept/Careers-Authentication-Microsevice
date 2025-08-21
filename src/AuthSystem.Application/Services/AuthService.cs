// using AuthSystem.Application.DTOs;
// using AuthSystem.Application.Interfaces;
// using AuthSystem.Domain.Entities;
// using AuthSystem.Domain.Interfaces;


// namespace AuthSystem.Application.Services
// {
//     public class AuthService : IAuthService
//     {
//         private readonly IUserRepository _userRepository;
//         private readonly IUnitOfWork _unitOfWork;

//         public AuthService(IUserRepository userRepository, IUnitOfWork unitOfWork)
//         {
//             _userRepository = userRepository;
//             _unitOfWork = unitOfWork;
//         }

//         public async Task<User> RegisterAsync(RegisterUserDto input)
//         {
//             // Check if email is already registered
//             var exists = await _userRepository.EmailExistsAsync(input.Email);
//             if (exists)
//                 throw new InvalidOperationException("Email already registered");

//             // Hash password securely with BCrypt
//             var hashedPassword = BCrypt.Net.BCrypt.HashPassword(input.Password);

//             // Create user entity (use domain constructor)
//             var user = new User(input.Email, hashedPassword, input.PhoneNumber);

//             await _userRepository.AddAsync(user);
//             await _unitOfWork.SaveChangesAsync();

//             return user;
//         }

//         public async Task<User?> LoginAsync(LoginUserDto input)
//         {
//             var user = await _userRepository.GetByEmailAsync(input.Email);
//             if (user == null)
//                 return null;

//             // Verify password 
//             var isValid = BCrypt.Net.BCrypt.Verify(input.Password, user.PasswordHash);
//             if (!isValid)
//                 return null;

//             // Update last login timestamp
//             user.UpdateLastLogin();
//             await _unitOfWork.SaveChangesAsync();

//             return user;
//         }
//     }
// }



using AuthSystem.Application.DTOs;
using AuthSystem.Application.Interfaces;
using AuthSystem.Application.Security;
using AuthSystem.Domain.Entities;
using AuthSystem.Domain.Interfaces;

namespace AuthSystem.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IJwtTokenGenerator _jwt;

    public AuthService(
        IUserRepository userRepository,
        IUnitOfWork unitOfWork,
        IJwtTokenGenerator jwt)
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
        _jwt = jwt;
    }

    public async Task<User> RegisterAsync(RegisterUserDto input)
    {
        var exists = await _userRepository.EmailExistsAsync(input.Email);
        if (exists)
            throw new InvalidOperationException("Email already registered");

        var hashedPassword = BCrypt.Net.BCrypt.HashPassword(input.Password);
        var user = new User(input.Email, hashedPassword, input.PhoneNumber);

        await _userRepository.AddAsync(user);
        await _unitOfWork.SaveChangesAsync();

        return user;
    }

    public async Task<AuthResponseDto?> LoginAsync(LoginUserDto input)
    {
        var user = await _userRepository.GetByEmailAsync(input.Email);
        if (user is null)
            return null;

        if (!BCrypt.Net.BCrypt.Verify(input.Password, user.PasswordHash))
            return null;

        user.UpdateLastLogin();
        await _unitOfWork.SaveChangesAsync();

        var (token, expires) = _jwt.Generate(user);
        return new AuthResponseDto { Token = token, ExpiresAtUtc = expires };
    }
}
