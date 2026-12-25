using CORE.Domain;
using System.ComponentModel.DataAnnotations;

namespace Users.APP.Domain
{
    // Status is a Record.
    public class Status : Record
    {
        [Required, StringLength(10)]
        public string Title { get; set; }

        // For users-status one to many relationship.
        public List<User> Users { get; set; } = new(); // navigation property
    }
}
