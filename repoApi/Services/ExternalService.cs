using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using repoApi.Models;

namespace repoApi.Services
{
    public class ExternalService
    {
        private static readonly HttpClient client = new HttpClient();

        public async Task<User> GetUserFromExternalApi()
        {
            var response = await client.GetAsync("https://api.github.com/search/repositories?q=created:%3e2024-07-15&sort=stars&order=desc");
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            var user = JsonConvert.DeserializeObject<User>(json);

            return user;
        }
    }
}
