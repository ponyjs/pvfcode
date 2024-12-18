using Microsoft.AspNetCore.Mvc;
using PvfCodeApi.Services;

namespace PvfCodeApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ApiControllerBase
    {
        private IWebHostEnvironment _hostEnvironment;

        public UserController(IWebHostEnvironment hostEnvironment)
        {
            _hostEnvironment = hostEnvironment;
        }

        [HttpGet(nameof(Avatar))]
        public async Task<IActionResult> Avatar(int id)
        {
            var bytes = await new ServiceAccount(null).GetAvatar(id);
            if (bytes == null)
            {
                string fileName = Path.Combine(_hostEnvironment.WebRootPath, "DefaultAvatar.png");
                if (System.IO.File.Exists(fileName))
                {
                    bytes = System.IO.File.ReadAllBytes(fileName);
                }
            }

            return File(bytes, "image/jpeg");
        }
    }
}