using CORE.Domain;
using CORE.Models;
using CORE.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using Users.APP.Domain;

namespace Users.APP.Features.Users
{
    public class UserAddRequest : Record, IRequest<CommandResponse>
    {
        [Required(ErrorMessage = "{0} is required!")]
        [StringLength(30, MinimumLength = 3, ErrorMessage = "{0} must be minimum {2} maximum {1} characters!")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "{0} is required!")]
        [StringLength(15, MinimumLength = 3, ErrorMessage = "{0} must be minimum {2} maximum {1} characters!")]
        public string Password { get; set; }

        [StringLength(50, ErrorMessage = "{0} must be maximum {1} characters!")]
        public string FirstName { get; set; }

        [StringLength(50, ErrorMessage = "{0} must be maximum {1} characters!")]
        public string LastName { get; set; }

        public Genders Gender { get; set; }

        public DateTime? BirthDate { get; set; }

        [Required(ErrorMessage = "{0} is required!")]
        [Range(0, 5, ErrorMessage = "{0} must be between {1} and {2}!")]
        public double? Score { get; set; }

        // For users-status one to many relationship.
        [Required(ErrorMessage = "{0} is required!")]
        public int? StatusId { get; set; }

        // For users-roles many to many relationship.
        [Required(ErrorMessage = "At least one role is required!")]
        [MinLength(1, ErrorMessage = "At least one role is required!")]
        public List<int> RoleIds { get; set; }
    }

    public class UserAddHandler : DbService<User>, IRequestHandler<UserAddRequest, CommandResponse>
    {
        // The DbContext field in the DbService base class is private, therefore we keep
        // the injected DbContext also in this handler's own field to be able to query
        // the related Statuses and Roles tables.
        private readonly DbContext _db;

        public UserAddHandler(DbContext db) : base(db)
        {
            _db = db;
        }

        public async Task<CommandResponse> Handle(UserAddRequest request, CancellationToken cancellationToken)
        {
            if (await DbQuery().AnyAsync(u => u.UserName == request.UserName.Trim(), cancellationToken))
                return Error("User with the same user name exists!");

            // If the status or one of the roles doesn't exist, return an error response
            // instead of getting a foreign key exception while saving.
            if (!await _db.Set<Status>().AnyAsync(s => s.Id == request.StatusId, cancellationToken))
                return Error("Status not found!");
            var roleIds = request.RoleIds.Distinct().ToList();
            if (await _db.Set<Role>().CountAsync(r => roleIds.Contains(r.Id), cancellationToken) != roleIds.Count)
                return Error("Role not found!");

            var entity = new User
            {
                UserName = request.UserName.Trim(),
                Password = request.Password.Trim(),
                FirstName = request.FirstName?.Trim(),
                LastName = request.LastName?.Trim(),
                Gender = request.Gender,
                BirthDate = request.BirthDate,
                RegistrationDate = DateTime.Now,
                Score = request.Score.Value,
                StatusId = request.StatusId.Value,
                RoleIds = roleIds
            };
            await DbAddAsync(entity, cancellationToken);
            return Success(entity.Id, "User created successfully.");
        }
    }
}
