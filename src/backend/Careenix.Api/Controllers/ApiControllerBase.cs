using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Careenix.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public abstract class ApiControllerBase : ControllerBase
{

}