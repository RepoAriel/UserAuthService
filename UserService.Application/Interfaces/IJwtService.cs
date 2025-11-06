using System;
using UserService.UserService.Domain.Models;

namespace UserService.UserService.Application.Interfaces;

public interface IJwtService
{
    string GenerateToken(User user);
}
