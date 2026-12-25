using CORE.Domain;
using CORE.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Users.APP.Domain;

namespace Users.APP.Features.Roles
{
    public class RoleQueryRequest : Record, IRequest<IQueryable<RoleQueryResponse>>
    {
    }

    public class RoleQueryResponse : Record
    {
        public string Name { get; set; }

        // Count of the users of the role.
        public int UserCountR { get; set; }

        // Concatenated user names of the users of the role.
        public string UserNamesR { get; set; }
    }

    public class RoleQueryHandler : DbService<Role>, IRequestHandler<RoleQueryRequest, IQueryable<RoleQueryResponse>>
    {
        public RoleQueryHandler(DbContext db) : base(db)
        {
        }

        protected override IQueryable<Role> DbQuery()
        {
            return base.DbQuery().Include(r => r.UserRoles).ThenInclude(ur => ur.User)
                .OrderBy(r => r.Name);
        }

        public Task<IQueryable<RoleQueryResponse>> Handle(RoleQueryRequest request, CancellationToken cancellationToken)
        {
            var query = DbQuery().Select(r => new RoleQueryResponse
            {
                Id = r.Id,
                Name = r.Name,

                UserCountR = r.UserRoles.Count,
                UserNamesR = string.Join(", ", r.UserRoles.Select(ur => ur.User.UserName))
            });
            return Task.FromResult(query);
        }
    }
}
