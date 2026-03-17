using Microsoft.AspNetCore.Identity;
using Project_Management_System.Application.DTO.RequestDTO;
using Project_Management_System.Application.DTO.ResponseDto;
using Project_Management_System.Application.DTOs.Responses;
using Project_Management_System.Application.Interface;
using Project_Management_System.Domain.Entities;

namespace Project_Management_System.Application.Service;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtTokenService _jwtTokenService; 
    private readonly IConfiguration _config;
    private readonly IPasswordHasher<User> _hasher;

    public UserService(IUserRepository userRepository, IJwtTokenService jwtTokenService, IConfiguration config, IPasswordHasher<User> hasher)
    {
        _userRepository = userRepository;
        _jwtTokenService = jwtTokenService;
        _config = config;
        _hasher = hasher;
    }
    

    public async Task<UserDto> RegisterAsync(string userName, string email, string password)
    {
        var existingUser = await _userRepository.GetUserByEmailAsync(email);
        if (existingUser != null)
            throw new ArgumentException("this email is already in use");
        

        var user = new User
        {
            Id = Guid.NewGuid(),
            UserName = userName,
            Email = email
        };

        user.PasswordHash = _hasher.HashPassword(user, password);

        await _userRepository.AddUserAsync(user);
        await _userRepository.SaveChangesAsync();

        return new UserDto
        {
            Id = user.Id,
            UserName = user.UserName,
            Email = user.Email
        };
    }



    public async Task<AuthResponseDto> LoginAsync(string email, string password)
    {
        var userEmail = await _userRepository.GetUserByEmailAsync(email) ?? throw new UnauthorizedAccessException("this credential is invalid");

        var result = _hasher.VerifyHashedPassword(userEmail, userEmail.PasswordHash, password);

        if (result is PasswordVerificationResult.Failed)
            throw new ArgumentException("this credential is invalid");


        var token = _jwtTokenService.GenerateJwtToken(userEmail.Id, userEmail.Email);

        return new AuthResponseDto
        {
            Token = token
        };


        // return _jwtTokenService.GenerateJwtToken(user.Id, user.Email);

    }
}