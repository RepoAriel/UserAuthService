using System;
using UserService.UserService.Domain.Models;

namespace UserService.UserService.Application.Interfaces;

public interface IUserService
{
    Task<User?> GetById(int id);
    Task<User?> GetByEmail(string email);
    Task<List<User>> GetAll();
    Task<User> AddUser(User user);
    Task<User> UpdateUser(User user);
    Task DeleteUser(int id);    
}
