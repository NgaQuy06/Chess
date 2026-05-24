using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;

namespace Server
{
    [Route("api/dang-nhap")] // api/dang-nhap
    [ApiController]
    public class DangNhap : ControllerBase
    {
        [HttpPost("dangnhap")] // /api/l/dangnhap
        public async Task<IActionResult> Dang_Nhap([FromBody] LoginRequest req)
        {
            try
            {
                
            }
            catch (Exception e)
            {
                return BadRequest(new { message = e.Message });
            }
        }
    }
}
