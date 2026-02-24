using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Linq;

namespace RetroDevsAPI.Controllers{
    
    [Route("[controller]")]
    [ApiController]
    public class ArticlesController : ControllerBase{

        [HttpGet("lasts")]
        public string lastNews() { return JsonConvert.SerializeObject(Data.Lists.articles.Skip(Math.Max(0, Data.Lists.articles.Count() - 5)).OrderByDescending(x => x.id)); }

        [HttpGet("all")]
        public string allNews() { return JsonConvert.SerializeObject(Data.Lists.articles.OrderByDescending(x => x.id)); }

        [HttpGet("article")]
        public string articleInfo(int id) { 
            Data.Classes.Article article = Data.Lists.articles.Find(x => x.id == id);
            if(article != null) return JsonConvert.SerializeObject(article);
            else return JsonConvert.SerializeObject(new Data.Classes.Responses.General(){type = "newsResponse", response = "not found"});   
        }
    }
}