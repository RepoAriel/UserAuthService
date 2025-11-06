using System;
using UserService.UserService.Domain.Models;

namespace UserService.UserService.Application.Interfaces;

public interface IUserrepository
{
    Task<User?> GetByIdAsync(Guid id);
    Task<User?> GetByEmailAsync(string email);
    Task<List<User>> GetUsersAsync();
    Task AddAsync(User user);
    Task UpdateAsync(User user);    
    Task DeleteAsync(Guid id);
}
