using System.Collections.Generic;

namespace RetroDevsAPI.Data.Classes{
    public class Article{
        public int id { get; set; }
        public string image { get; set; }
        public string title { get; set; }
        public string category { get; set; }
        public string description { get; set; }
        public string notice { get; set; }
        public int date { get; set; }
        public FriendlyAccount postedBy { get; set; }
        public List<ArticleComment> comments = new List<ArticleComment>();
    }
}