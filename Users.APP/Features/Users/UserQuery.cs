using CORE.Domain;
using CORE.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Users.APP.Domain;

namespace Users.APP.Features.Users
{
    public class UserQueryRequest : Record, IRequest<IQueryable<UserQueryResponse>>
    {
    }

    // Password and RefreshToken are not added to the response since they are secret.
    public class UserQueryResponse : Record
    {
        public string UserName { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public Genders Gender { get; set; }

        public DateTime? BirthDate { get; set; }

        public DateTime RegistrationDate { get; set; }

        public double Score { get; set; }

        public bool IsOnline { get; set; }

        public int StatusId { get; set; }

        public List<int> RoleIds { get; set; }

        // Custom or formatted properties:
        public string FullNameR { get; set; }

        public string GenderR { get; set; }

        public string BirthDateR { get; set; }

        public string RegistrationDateR { get; set; }

        public string ScoreR { get; set; }

        public string IsOnlineR { get; set; }

        public string StatusTitleR { get; set; }

        public string RoleNamesR { get; set; }
    }

    public class UserQueryHandler : DbService<User>, IRequestHandler<UserQueryRequest, IQueryable<UserQueryResponse>>
    {
        public UserQueryHandler(DbContext db) : base(db)
        {
        }

        // Include the Status, UserRole and Role entities to the query and order the query.
        protected override IQueryable<User> DbQuery()
        {
            return base.DbQuery().Include(u => u.Status)
                .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
                .OrderByDescending(u => u.Score)
                .ThenBy(u => u.UserName);
        }

        public Task<IQueryable<UserQueryResponse>> Handle(UserQueryRequest request, CancellationToken cancellationToken)
        {
            var query = DbQuery().Select(u => new UserQueryResponse
            {
                Id = u.Id,
                UserName = u.UserName,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Gender = u.Gender,
                BirthDate = u.BirthDate,
                RegistrationDate = u.RegistrationDate,
                Score = u.Score,
                IsOnline = u.IsOnline,
                StatusId = u.StatusId,
                RoleIds = u.UserRoles.Select(ur => ur.RoleId).ToList(),

                FullNameR = u.FirstName + " " + u.LastName,
                GenderR = u.Gender.ToString(),
                BirthDateR = u.BirthDate.HasValue ? u.BirthDate.Value.ToShortDateString() : string.Empty,
                RegistrationDateR = u.RegistrationDate.ToString("MM/dd/yyyy HH:mm:ss"),
                ScoreR = u.Score.ToString("N1"),
                IsOnlineR = u.IsOnline ? "Online" : "Offline",
                StatusTitleR = u.Status.Title,
                RoleNamesR = string.Join(", ", u.UserRoles.Select(ur => ur.Role.Name))
            });
            // u: User entity delegate, ur: UserRole entity delegate.
            return Task.FromResult(query);
        }
    }
}
