using CORE.Domain;
using System.ComponentModel.DataAnnotations;

namespace Users.APP.Domain
{
    // Role is a Record.
    public class Role : Record
    {
        [Required, StringLength(25)]
        public string Name { get; set; }

        // For users-roles many to many relationship.
        public List<UserRole> UserRoles { get; set; } = new(); // navigation property
    }
}
