using System;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace DeprecatedApiDemo.Controllers
{
    [ApiController]
    [ApiVersion("1.0", Deprecated = true)]
    [Route("api/v{version:apiVersion}/legacy")]
    [Obsolete("LegacyController is deprecated. Use api/v2/new instead.")]
    public class LegacyController : ControllerBase
    {
        // Warning example: this is deprecated but still callable via HTTP
        [HttpGet("values")]
        [Obsolete("GetValues is deprecated, use GET /api/v2/new/values instead.")]
        public ActionResult<IEnumerable<string>> GetValues()
        {
            return new string[] { "legacy-value-1", "legacy-value-2" };
        }

        // If you set the second parameter to true, it causes a compile-time error when referenced in code.
        // Note: this doesn't prevent HTTP clients from calling the endpoint at runtime.
        [HttpGet("will-throw-compile-warning-if-called-in-code")]
        [Obsolete("This method will be an error if referenced from C# code", true)]
        public ActionResult<string> Danger()
        {
            return "You can still call via HTTP; Obsolete(true) only triggers compile errors when C# code references it.";
        }
    }
}
