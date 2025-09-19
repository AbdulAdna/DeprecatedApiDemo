using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace DeprecatedApiDemo.Controllers
{
    [ApiController]
    [ApiVersion("2.0")]
    [Route("api/v{version:apiVersion}/new")]
    public class NewController : ControllerBase
    {
        [HttpGet("values")]
        public ActionResult<IEnumerable<string>> GetValues()
        {
            return new string[] { "new-value-1", "new-value-2" };
        }
    }
}
