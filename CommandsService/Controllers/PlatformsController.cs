using System.Text;

using Microsoft.AspNetCore.Mvc;

namespace CommandsService.Controllers
{
    [Route("api/c/[controller]")]
    [ApiController]
    public class PlatformsController: ControllerBase
    {        
        public PlatformsController()
        {
               
        }

        [HttpPost]
        public ActionResult TestInboundConnection() 
        {
            using var stream = Request.Body;
            var reader = new StreamReader(stream, Encoding.UTF8);

            var body = reader.ReadToEndAsync().Result;

            Console.WriteLine("--> Inbound POST # Command Service");
            Console.WriteLine(body);

            return Ok("Inbound Test of from Platforms Controller");
        }
    }
}
