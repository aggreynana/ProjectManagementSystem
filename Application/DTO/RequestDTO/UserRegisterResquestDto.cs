namespace Project_Management_System.Application.DTO.RequestDTO;

public sealed class UserRegisterRequestDto
{
    public string UserName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Password { get; set; } = null!;
}