using CORE.Domain;
using CORE.Models;
using CORE.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using Users.APP.Domain;

namespace Users.APP.Features.Roles
{
    public class RoleAddRequest : Record, IRequest<CommandResponse>
    {
        [Required(ErrorMessage = "{0} is required!")]
        [StringLength(25, ErrorMessage = "{0} must be maximum {1} characters!")]
        public string Name { get; set; }
    }

    public class RoleAddHandler : DbService<Role>, IRequestHandler<RoleAddRequest, CommandResponse>
    {
        public RoleAddHandler(DbContext db) : base(db)
        {
        }

        public async Task<CommandResponse> Handle(RoleAddRequest request, CancellationToken cancellationToken)
        {
            if (await DbQuery().AnyAsync(r => r.Name == request.Name.Trim(), cancellationToken))
                return Error("Role with the same name exists!");
            var entity = new Role
            {
                Name = request.Name.Trim()
            };
            await DbAddAsync(entity, cancellationToken);
            return Success(entity.Id, "Role created successfully.");
        }
    }
}
