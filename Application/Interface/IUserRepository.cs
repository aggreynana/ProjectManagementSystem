using Project_Management_System.Domain.Entities;

namespace Project_Management_System.Application.Interface;

    public interface IUserRepository
    {
        Task<User?> GetUserByEmailAsync(string email);
        Task<User?> GetUserByIdAsync(Guid userId);
        Task AddUserAsync(User user);
        Task SaveChangesAsync();
    }
