namespace Project_Management_System.Domain.Entities;

public class TaskItem
{
    public Guid Id { get; set; }
    public string Title { get; set; } = null!;
    public Guid ProjectId { get; set; }
    public bool IsCompleted { get; set; }
    public Project Project { get; set; } = null!;
    
}