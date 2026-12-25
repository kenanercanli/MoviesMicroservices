using CORE.Domain;

namespace Users.APP.Domain
{
    // Relational entity for the users-roles many to many relationship.
    public class UserRole : Record
    {
        public int UserId { get; set; } // foreign key to the User entity

        public User User { get; set; } // navigation property

        public int RoleId { get; set; } // foreign key to the Role entity

        public Role Role { get; set; } // navigation property
    }
}
