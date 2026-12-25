using MediatR;
using Microsoft.AspNetCore.Mvc;
using Users.APP.Features.Authentication;

namespace Users.API.Controllers
{
    [Route("api/[controller]")] // Sets the base route for
                                // this controller to "api/tokens"
                                // (controller name is replaced at
                                // runtime).
    [ApiController] // Indicates that this class is an API controller
                    // and enables automatic model validation and
                    // binding.
    public class TokensController : ControllerBase
    {
        private readonly ILogger<TokensController> _logger;
        private readonly IMediator _mediator;
        // instance of type implementing IMediator will be injected
        // to this variable in the constructor
        private readonly IConfiguration _configuration;
        // instance of type implementing IConfiguration will be
        // injected to this variable in the constructor

        public TokensController(ILogger<TokensController> logger,
            IMediator mediator, IConfiguration configuration)
        {
            _logger = logger;
            _mediator = mediator;
            _configuration = configuration;
        }

        [HttpPost] // Specifies that this action responds to
                   // HTTP POST requests.
        [Route("~/api/[action]")] // Overrides the controller's base route.
                                  // The route becomes "api/Token"
                                  // (action name is replaced at runtime).
        public async Task<IActionResult> Token(TokenRequest request)
        {
            request.SecurityKey = _configuration["SecurityKey"];
            // get the SecurityKey section value from the previously added
            // section in Program.cs
            request.Audience = _configuration["Audience"];
            // get the Audience section value from appsettings.json
            request.Issuer = _configuration["Issuer"];
            // get the Issuer section value from appsettings.json
            if (ModelState.IsValid)
            {
                var response = await _mediator.Send(request);
                if (response is not null)
                    return Ok(response);
                return NotFound(_configuration["TokenMessage:NotFound"]);
                // return the NotFound section value of the TokenMessage section
                // from appsettings.json as a HTTP 404 NotFound response
            }
            return BadRequest(_configuration["TokenMessage:BadRequest"]);
            // return the BadRequest section value of the TokenMessage section
            // from appsettings.json as a HTTP 400 BadRequest response
        }

        [HttpPost] // Specifies that this action responds to
                   // HTTP POST requests.
        [Route("~/api/[action]")] // Overrides the controller's base route.
                                  // The route becomes "api/RefreshToken"
                                  // (action name is replaced at runtime).
        public async Task<IActionResult> RefreshToken(RefreshTokenRequest request)
        {
            request.SecurityKey = _configuration["SecurityKey"];
            // get the SecurityKey section value from the previously added
            // section in Program.cs
            request.Audience = _configuration["Audience"];
            // get the Audience section value from appsettings.json
            request.Issuer = _configuration["Issuer"];
            // get the Issuer section value from appsettings.json
            try
            {
                if (ModelState.IsValid)
                {
                    var response = await _mediator.Send(request);
                    if (response is not null)
                        return Ok(response);
                    return NotFound(_configuration["TokenMessage:NotFound"]);
                    // return the NotFound section value of the TokenMessage section
                    // from appsettings.json as a HTTP 404 NotFound response
                }
            }
            catch (Exception exception)
            {
                // An exception is thrown while getting the claims if the sent JWT
                // is not a valid JWT signed with our security key.
                _logger.LogError("RefreshToken Exception: " + exception.Message);
            }
            return BadRequest(_configuration["TokenMessage:BadRequest"]);
            // return the BadRequest section value of the TokenMessage section
            // from appsettings.json as a HTTP 400 BadRequest response
        }
    }
}
