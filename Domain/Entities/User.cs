namespace Project_Management_System.Domain.Entities;

public class User
{
    public Guid Id { get; set; } //public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string UserName {get; set;} = null!; // Use string.Empty as the initial value for string properties
    public string Email {get; set;} = null!;
    public string PasswordHash { get; set; } = null!;
    public ICollection<Project> Projects { get; set; } = [];
}
