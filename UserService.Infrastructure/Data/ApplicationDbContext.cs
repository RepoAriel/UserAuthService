using System;
using Microsoft.EntityFrameworkCore;
using UserService.UserService.Domain.Models;

namespace UserService.UserService.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
}
