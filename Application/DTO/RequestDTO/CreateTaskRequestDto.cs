namespace Project_Management_System.Application.DTO.RequestDTO;

public sealed class CreateTaskRequestDto
{
    public string Title { get; set; } = null!;
    public Guid ProjectId { get; set; }
}