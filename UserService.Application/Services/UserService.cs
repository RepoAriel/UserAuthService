using System;
using UserService.UserService.Application.Interfaces;

namespace UserService.UserService.Application.Services;

public class UserService
{
    private readonly IUserrepository userrepository;

    public UserService(IUserrepository userrepository)
    {
        this.userrepository = userrepository;
    }
}
