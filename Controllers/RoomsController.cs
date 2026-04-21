using Microsoft.AspNetCore.Mvc;

namespace PJATK_APBD_Cw5_s33103.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok();
    }
}