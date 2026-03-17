namespace Project_Management_System.Application.DTO.RequestDTO;

public sealed class UserLoginRequestDto
{
    public string Email { get; set; } = null!;
    public string Password { get; set; } = null!;   
}