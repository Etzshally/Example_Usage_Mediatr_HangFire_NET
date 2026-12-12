using Microsoft.AspNetCore.Mvc;

namespace MH.Controllers;

[ApiController]
[Route("")]
public class HelloController : ControllerBase
{

    [HttpGet(Name = "Hello")]
    public string Get()
    {
        return "Welcome to API";
    }
}
