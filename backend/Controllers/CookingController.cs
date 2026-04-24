using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;

namespace  neneticket_backend.Controllers
{

  [Route("api/[controller]")]
  public class CookingController : ControllerBase
  {
    [HttpGet]
    public async Task<IActionResult> getTest()
    {
      return Ok(new
      {
        ten = "truong", 
        address = "Ha noi"
      });
    }
  }
  
}