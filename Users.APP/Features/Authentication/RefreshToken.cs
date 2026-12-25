using CORE.Authentication.Models;
using CORE.Authentication.Services;
using CORE.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Users.APP.Domain;

namespace Users.APP.Features.Authentication
{
    public class RefreshTokenRequest : JwtRefreshRequest,
        IRequest<JwtResponse>
    {
    }

    public class RefreshTokenHandler : DbService<User>,
        IRequestHandler<RefreshTokenRequest, JwtResponse>
    {
        // The JWT authentication service that will provide JWT
        // operations in the methods of this class.
        private readonly IJwtAuthService _jwtAuthService;

        public RefreshTokenHandler(DbContext db,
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

        public async Task<JwtResponse> Handle(RefreshTokenRequest request,
            CancellationToken cancellationToken)
        {
            // Extract the user's claims from request's expired JWT
            // and security key
            var claims = _jwtAuthService.GetClaims(request.Jwt,
                request.SecurityKey);

            // Extract the user ID from claims
            var userId = Convert.ToInt32(claims
                .SingleOrDefault(claim => claim.Type == "Id").Value);

            // Find the active user entity in the Users database table that
            // matches the ID and has a non expired refresh token
            var userEntity = await DbSingleAsync(user =>
                user.Id == userId &&
                user.RefreshToken == request.RefreshToken &&
                user.RefreshTokenExpiration >= DateTime.Now &&
                user.Status.Title == "Active", cancellationToken);

            // If user entity is not found, return null
            if (userEntity is null)
                return null;

            // Generate a new refresh token (for added security)
            userEntity.RefreshToken = _jwtAuthService.GetRefreshToken();

            // Optional: Enable sliding expiration for the refresh token
            // userEntity.RefreshTokenExpiration = DateTime.Now.AddDays(7);

            // Save the updated user entity state to the database
            await DbUpdateAsync(userEntity, cancellationToken);

            // Return a JWT response according to the expiration including
            // the new JWT and new refresh token
            var expiration = DateTime.Now.AddMinutes(5);
            return _jwtAuthService.GetJwtResponse(userEntity.Id,
                userEntity.UserName,
                userEntity.UserRoles.Select(ur => ur.Role.Name),
                expiration, request.SecurityKey, request.Issuer,
                request.Audience, userEntity.RefreshToken);
        }
    }
}
