using repoApi.Helpers;
using repoApi.Helpers;
using System.Web.Http;

namespace repoApi.Controllers
{
    [RoutePrefix("api/token")]
    public class TokenController : ApiController
    {
        [HttpGet]
        [Route("generate")]
        public IHttpActionResult Generate()
        {
            var token = TokenHelper.GenerateToken();
            return Ok(new { token });
        }
    }
}
