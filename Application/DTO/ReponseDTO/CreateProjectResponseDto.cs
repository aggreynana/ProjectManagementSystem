namespace Project_Management_System.Application.DTO.ResponseDTO;

public sealed class CreateProjectresponseDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
}