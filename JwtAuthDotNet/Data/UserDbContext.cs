using JwtAuthDotNet.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace JwtAuthDotNet.Data
{
    public class UserDbContext(DbContextOptions<UserDbContext> options) : DbContext(options)
    {
        public DbSet<User> Users => Set<User>();
    }
}
