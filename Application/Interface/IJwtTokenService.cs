namespace Project_Management_System.Application.Interface;

public interface IJwtTokenService
{
    string GenerateJwtToken(Guid userId, string email);
}