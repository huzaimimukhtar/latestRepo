using Newtonsoft.Json;
using repoApi.Models;
using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace repoApi.Services
{
    
    public class GithubService
    {
        private readonly HttpClient client;

        public GithubService()
        {
            // ensure TLS 1.2
            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;

            client = new HttpClient();
            client.DefaultRequestHeaders.UserAgent.ParseAdd("repoApiApp");
            client.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/vnd.github.v3+json"));
            client.Timeout = TimeSpan.FromSeconds(30); // optional, prevents hanging
        }
        public async Task<GithubSearchResponse> GetLatestGitAsync(DateTime fromDate,int pageNo = 0)
        {
            string dateStr = fromDate.ToString("yyyy-MM-dd");
            
            try
            {
                string url;
                if (pageNo > 0)
                {
                    url = $"https://api.github.com/search/repositories?q=created:>{dateStr}&sort=stars&order=desc&page={pageNo}"; 
                }
                else
                {
                    url = $"https://api.github.com/search/repositories?q=created:>{dateStr}&sort=stars&order=desc";
                }

                var response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                var searchResult = JsonConvert.DeserializeObject<GithubSearchResponse>(json);

                // Return unique usernames of repository owners
                /*return searchResult.items
                                   .Select(r => r.owner.login)
                                   .Distinct()
                                   .ToList();*/
                int per_page = 30;
                int totalResult = searchResult.total_count;
                int totalPage = (int)Math.Ceiling((double)totalResult / per_page);

                searchResult.per_page = per_page;
                searchResult.total_page = totalPage;
                searchResult.current_page = pageNo + 1;

                return searchResult;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
                return null;
            }
            
        }
    }
       
}