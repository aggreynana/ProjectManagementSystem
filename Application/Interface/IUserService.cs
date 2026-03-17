using Project_Management_System.Application.DTO.ResponseDto;
using Project_Management_System.Application.DTOs.Responses;

namespace Project_Management_System.Application.Interface;

public interface IUserService
{
    Task<UserDto> RegisterAsync(string userName, string email, string password);
    Task<AuthResponseDto> LoginAsync(string email, string password);
}