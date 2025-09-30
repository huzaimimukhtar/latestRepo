using repoApi.Models;
using repoApi.Services;
using System;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Cors;

namespace repoAPi.Controllers
{
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    [RoutePrefix("api/git")]
    public class GitController : ApiController
    {
        private readonly GithubService githubService = new GithubService();

        

        [HttpGet]
        [Route("latest")]
        public async Task<IHttpActionResult> GetLatestGit(int days = 7,int page = 0)
        {
            var response = await githubService.GetLatestGitAsync(DateTime.UtcNow.AddDays(-days),page);
            return Ok(response);
        }
    }
}
