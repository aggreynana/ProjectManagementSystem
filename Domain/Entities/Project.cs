namespace Project_Management_System.Domain.Entities;

public class Project
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public Guid OwnerUserId { get; set; }
    public User Owner { get; set; } = null!;
    public ICollection<TaskItem> Task { get; set; } = [];
}