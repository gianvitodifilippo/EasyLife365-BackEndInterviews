using Interviews.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Interviews.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MyController(MyService service) : ControllerBase
{
    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        string tenantId = User.FindFirstValue("tenant_id")!;

        string someString = await service.GetSomeStringAsync(Constants.AppId, tenantId, HttpContext.RequestAborted);
    
        return Ok(someString);
    }
}
