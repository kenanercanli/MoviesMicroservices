using CORE.Authentication.Models;
using CORE.Authentication.Services;
using CORE.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Users.APP.Domain;

namespace Users.APP.Features.Authentication
{
    public class TokenRequest : JwtRequest, IRequest<JwtResponse>
    {
        // Inherits user credentials (UserName and Password)
        // with SecurityKey, Issuer and Audience properties
        // from the JwtRequest base class.
    }

    public class TokenHandler : DbService<User>,
        IRequestHandler<TokenRequest, JwtResponse>
    {
        // The JWT authentication service that will provide JWT
        // operations in the methods of this class.
        private readonly IJwtAuthService _jwtAuthService;

        public TokenHandler(DbContext db,
            IJwtAuthService jwtAuthService) : base(db)
        {
            _jwtAuthService = jwtAuthService;
        }

        protected override IQueryable<User> DbQuery()
        {
            return base.DbQuery()
                .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role);
            // u: User entity delegate, ur: UserRole entity delegate
        }

        public async Task<JwtResponse> Handle(TokenRequest request,
            CancellationToken cancellationToken)
        {
            // Attempt to get the active user by user name and password
            var userEntity = await DbSingleAsync(
                u => u.UserName == request.UserName &&
                u.Password == request.Password &&
                u.Status.Title == "Active", cancellationToken);

            // If user entity is not found, return null
            if (userEntity is null)
                return null;

            // Generate refresh token and save it to the Users table
            // for the retrieved user entity with expiration date and time,
            // Also update the user entity's online status
            userEntity.RefreshToken = _jwtAuthService.GetRefreshToken();
            userEntity.RefreshTokenExpiration = DateTime.Now.AddDays(7);
            userEntity.IsOnline = true;
            // the refresh token will expire after 7 days from
            // DateTime.Now's execution value
            await DbUpdateAsync(userEntity, cancellationToken);

            // Return a JWT response according to the expiration
            // including the JWT and refresh token
            var expiration = DateTime.Now.AddMinutes(5);
            // the JWT will expire after 5 minutes from DateTime.Now's
            // execution value
            return _jwtAuthService.GetJwtResponse(userEntity.Id,
                userEntity.UserName,
                userEntity.UserRoles.Select(ur => ur.Role.Name),
                expiration, request.SecurityKey, request.Issuer,
                request.Audience, userEntity.RefreshToken);
        }
    }
}
