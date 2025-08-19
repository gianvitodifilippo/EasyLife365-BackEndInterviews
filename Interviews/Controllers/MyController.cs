using Interviews.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Interviews.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MyController(MyService service, ILogger<MyController> logger) : ControllerBase
{
    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        string tenantId = User.FindFirstValue("tenant_id")!;
        string userId = User.FindFirstValue("user_id")!;

        logger.LogInformation($"User {userId} logged in.");

        string someString = await service.GetSomeStringAsync(Constants.AppId, tenantId, HttpContext.RequestAborted);
    
        return Ok(someString);
    }
}
