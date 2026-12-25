using CORE.Domain;
using CORE.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Users.APP.Domain;

namespace Users.APP.Features.Statuses
{
    public class StatusQueryRequest : Record, IRequest<IQueryable<StatusQueryResponse>>
    {
    }

    public class StatusQueryResponse : Record
    {
        public string Title { get; set; }

        // Count of the users of the status.
        public int UserCountR { get; set; }

        // Concatenated user names of the users of the status.
        public string UserNamesR { get; set; }
    }

    public class StatusQueryHandler : DbService<Status>, IRequestHandler<StatusQueryRequest, IQueryable<StatusQueryResponse>>
    {
        public StatusQueryHandler(DbContext db) : base(db)
        {
        }

        protected override IQueryable<Status> DbQuery()
        {
            return base.DbQuery().Include(s => s.Users)
                .OrderBy(s => s.Title);
        }

        public Task<IQueryable<StatusQueryResponse>> Handle(StatusQueryRequest request, CancellationToken cancellationToken)
        {
            var query = DbQuery().Select(s => new StatusQueryResponse
            {
                Id = s.Id,
                Title = s.Title,

                UserCountR = s.Users.Count,
                UserNamesR = string.Join(", ", s.Users.Select(u => u.UserName))
            });
            return Task.FromResult(query);
        }
    }
}
