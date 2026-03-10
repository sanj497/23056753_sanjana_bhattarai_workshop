using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Workshop2.Models;

namespace Workshop2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MyInfoController : ControllerBase
    {
        private readonly MyInfo _myInfo;

        public MyInfoController(IOptions<MyInfo> myInfoOptions)
        {
            _myInfo = myInfoOptions.Value; // Get the configured values
        }

        [HttpGet("get")]
        public IActionResult GetMyInfo()
        {
            return Ok(_myInfo);
        }
    }
}