using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace repoApi.Models
{
    public class GithubModels
    {

    }

    public class GithubSearchResponse
    {
        public int total_count { get; set; }
        public bool incomplete_results { get; set; }
        public int total_page { get; set; }
        public int per_page { get; set; }
        public int current_page { get; set; }
        public List<Repository> items { get; set; }
    }

    public class Repository
    {
        public int id { get; set; }
        public string name { get; set; }
        public string full_name { get; set; }
        public string description { get; set; }
        public string html_url { get; set; }
        public int stargazers_count { get; set; }
        public Owner owner { get; set; }
    }

    public class Owner
    {
        public string login { get; set; }
        public string avatar_url { get; set; }
    }
}