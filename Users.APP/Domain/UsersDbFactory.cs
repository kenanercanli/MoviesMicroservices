using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Users.APP.Domain
{
    // Provides a factory for creating UsersDb instances at design time.
    // This is used by Entity Framework (EF) tools such as
    // migrations to construct the database context when the
    // application is not running.
    public class UsersDbFactory : IDesignTimeDbContextFactory<UsersDb>
    {
        // The connection string in the configuration file
        // (appsettings.json).
        const string CONNECTIONSTRING = "data source=UsersDB.db";

        public UsersDb CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<UsersDb>();
            optionsBuilder.UseSqlite(CONNECTIONSTRING);
            return new UsersDb(optionsBuilder.Options);
        }

        // Seeds the database tables with initial data.
        public void SeedDb()
        {
            var db = CreateDbContext(null);

            // Delete existing data:
            db.UserRoles.RemoveRange(db.UserRoles.ToList());
            db.Roles.RemoveRange(db.Roles.ToList());
            db.Users.RemoveRange(db.Users.ToList());
            db.Statuses.RemoveRange(db.Statuses.ToList());

            // Reset identity columns (for SQLite), IDs will start from 1:
            db.Database.ExecuteSqlRaw("UPDATE SQLITE_SEQUENCE " +
                "SET SEQ=0 WHERE NAME='UserRoles'");
            db.Database.ExecuteSqlRaw("UPDATE SQLITE_SEQUENCE " +
                "SET SEQ=0 WHERE NAME='Roles'");
            db.Database.ExecuteSqlRaw("UPDATE SQLITE_SEQUENCE " +
                "SET SEQ=0 WHERE NAME='Users'");
            db.Database.ExecuteSqlRaw("UPDATE SQLITE_SEQUENCE " +
                "SET SEQ=0 WHERE NAME='Statuses'");

            // Insert new data:
            // Roles and statuses are saved first because their IDs are used by the users.
            var adminRole = new Role { Name = "Admin" };
            db.Roles.Add(adminRole);
            db.SaveChanges(); // commit changes to the database
            var userRole = new Role { Name = "User" };
            db.Roles.Add(userRole);
            var activeStatus = new Status { Title = "Active" };
            db.Statuses.Add(activeStatus);
            db.SaveChanges(); // "Active" status gets the ID value 1
            db.Statuses.Add(new Status { Title = "Inactive" });
            db.SaveChanges();

            // Users:
            db.Users.Add(new User
            {
                UserName = "admin",
                Password = "admin",
                FirstName = "Movies",
                LastName = "Admin",
                Gender = Genders.Woman,
                RegistrationDate = new DateTime(2026, 12, 1, 10, 0, 0),
                Score = 5,
                StatusId = activeStatus.Id,
                RoleIds = new List<int> { adminRole.Id }
            });
            db.SaveChanges();
            db.Users.Add(new User
            {
                UserName = "user",
                Password = "user",
                FirstName = "Movies",
                LastName = "User",
                Gender = Genders.Man,
                RegistrationDate = new DateTime(2026, 12, 2, 14, 30, 0),
                Score = 3.5,
                StatusId = activeStatus.Id,
                RoleIds = new List<int> { userRole.Id }
            });
            db.SaveChanges();
        }
    }
}
