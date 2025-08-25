using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JwtAuthDemo.Controllers
{
    [ApiController]
    [Route("api")]
    public class TestController : ControllerBase
    {
        [HttpGet("admin/reports")]
        [Authorize(Roles = "Admin")]
        public IActionResult GetReports()
        {
            return Ok(new { message = "Laporan hanya bisa diakses Admin" });
        }

        [HttpGet("profile")]
        [Authorize]
        public IActionResult GetProfile()
        {
            return Ok(new { message = "Profil user terautentikasi", user = User.Identity?.Name });
        }
    }
}
