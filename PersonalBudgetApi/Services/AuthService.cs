using PersonalBudgetApi.DTOs;
using PersonalBudgetApi.Helpers;
using PersonalBudgetApi.Interfaces;
using PersonalBudgetApi.Models;

namespace PersonalBudgetApi.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly JwtHelper _jwtHelper;

    public AuthService(IUserRepository userRepository, JwtHelper jwtHelper)
    {
        _userRepository = userRepository;
        _jwtHelper = jwtHelper;
    }

    public async Task<ApiResponse<AuthResponseDto>> RegisterAsync(RegisterRequestDto request)
    {
        if (await _userRepository.ExistsByEmailAsync(request.Email))
            return new ApiResponse<AuthResponseDto> { Success = false, Message = "Email already exists." };

        if (await _userRepository.ExistsByUserNameAsync(request.UserName))
            return new ApiResponse<AuthResponseDto> { Success = false, Message = "Username already exists." };

        if (request.Password.Length < 6)
            return new ApiResponse<AuthResponseDto> { Success = false, Message = "Password must be at least 6 characters." };

        var user = new User
        {
            Id = Guid.NewGuid(),
            UserName = request.UserName,
            FullName = request.FullName,
            Email = request.Email,
            PasswordHash = PasswordHelper.HashPassword(request.Password),
            PhoneNumber = request.PhoneNumber,
            IsActive = true
        };

        await _userRepository.AddAsync(user);
        var token = _jwtHelper.GenerateToken(user.Id, user.UserName, user.Email);

        return new ApiResponse<AuthResponseDto>
        {
            Success = true,
            Message = "Registration successful.",
            Data = new AuthResponseDto
            {
                Token = token,
                User = MapToDto(user)
            }
        };
    }

    public async Task<ApiResponse<AuthResponseDto>> LoginAsync(LoginRequestDto request)
    {
        var user = await _userRepository.GetByEmailAsync(request.Email);
        if (user == null || !PasswordHelper.VerifyPassword(request.Password, user.PasswordHash))
            return new ApiResponse<AuthResponseDto> { Success = false, Message = "Invalid email or password." };

        var token = _jwtHelper.GenerateToken(user.Id, user.UserName, user.Email);
        return new ApiResponse<AuthResponseDto>
        {
            Success = true,
            Message = "Login successful.",
            Data = new AuthResponseDto
            {
                Token = token,
                User = MapToDto(user)
            }
        };
    }

    public async Task<ApiResponse<UserDto>> GetProfileAsync(Guid userId)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
            return new ApiResponse<UserDto> { Success = false, Message = "User not found." };

        return new ApiResponse<UserDto> { Success = true, Message = "Profile retrieved.", Data = MapToDto(user) };
    }

    public async Task<ApiResponse<UserDto>> UpdateProfileAsync(Guid userId, UpdateProfileRequestDto request)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
            return new ApiResponse<UserDto> { Success = false, Message = "User not found." };

        user.FullName = request.FullName;
        user.PhoneNumber = request.PhoneNumber;
        user.UpdatedAt = DateTime.UtcNow;
        await _userRepository.UpdateAsync(user);

        return new ApiResponse<UserDto> { Success = true, Message = "Profile updated.", Data = MapToDto(user) };
    }

    public async Task<ApiResponse<object>> ChangePasswordAsync(Guid userId, ChangePasswordRequestDto request)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
            return new ApiResponse<object> { Success = false, Message = "User not found." };

        if (!PasswordHelper.VerifyPassword(request.CurrentPassword, user.PasswordHash))
            return new ApiResponse<object> { Success = false, Message = "Current password is incorrect." };

        if (request.NewPassword.Length < 6)
            return new ApiResponse<object> { Success = false, Message = "Password must be at least 6 characters." };

        user.PasswordHash = PasswordHelper.HashPassword(request.NewPassword);
        user.UpdatedAt = DateTime.UtcNow;
        await _userRepository.UpdateAsync(user);

        return new ApiResponse<object> { Success = true, Message = "Password changed successfully." };
    }

    private static UserDto MapToDto(User user) => new()
    {
        Id = user.Id,
        UserName = user.UserName,
        FullName = user.FullName,
        Email = user.Email,
        PhoneNumber = user.PhoneNumber,
        IsActive = user.IsActive,
        CreatedAt = user.CreatedAt,
        UpdatedAt = user.UpdatedAt
    };
}
