using CORE.Domain;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Users.APP.Domain
{
    // User is a Record.
    public class User : Record
    {
        [Required, StringLength(30)]
        public string UserName { get; set; }

        [Required, StringLength(15)]
        public string Password { get; set; }

        [StringLength(50)]
        public string FirstName { get; set; }

        [StringLength(50)]
        public string LastName { get; set; }

        public Genders Gender { get; set; }

        public DateTime? BirthDate { get; set; }

        public DateTime RegistrationDate { get; set; }

        public double Score { get; set; }

        public bool IsOnline { get; set; }

        // For users-status one to many relationship.
        public int StatusId { get; set; } // foreign key to the Status entity

        public Status Status { get; set; } // navigation property

        // For users-roles many to many relationship.
        public List<UserRole> UserRoles { get; set; } = new(); // navigation property

        // This property helps to easily manage the UserRoles relational entities
        // by User entity's Role Id values. No column in the Users table is created.
        [NotMapped]
        public List<int> RoleIds
        {
            get => UserRoles.Select(ur => ur.RoleId).ToList();
            set => UserRoles = value.Select(rId => new UserRole
            {
                RoleId = rId
            }).ToList();
        }

        // Authentication: the last refresh token given to the user and its expiration.
        public string RefreshToken { get; set; }

        public DateTime? RefreshTokenExpiration { get; set; }
    }
}
