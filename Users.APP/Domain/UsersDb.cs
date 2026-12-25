using Microsoft.EntityFrameworkCore;

namespace Users.APP.Domain
{
    // Inherits from the Entity Framework's DbContext class for
    // database configurations and operations.
    public class UsersDb : DbContext
    {
        public DbSet<User> Users { get; set; }

        public DbSet<Role> Roles { get; set; }

        public DbSet<UserRole> UserRoles { get; set; }

        public DbSet<Status> Statuses { get; set; }

        public UsersDb(DbContextOptions options) : base(options)
        {
        }
    }
}
