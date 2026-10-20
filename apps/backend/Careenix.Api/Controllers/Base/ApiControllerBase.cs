using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Careenix.Api.Controllers.Base;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public abstract class ApiControllerBase : ControllerBase
{
    protected string? UserId => User.FindFirstValue(JwtRegisteredClaimNames.Sub);
}