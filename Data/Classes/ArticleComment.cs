using System.Collections.Generic;
using System;

namespace RetroDevsAPI.Data.Classes{
    public class ArticleComment{
        public int id { get; set; }
        public FriendlyAccount user { get; set; }
        public string comment { get; set; }
        public DateTime date { get; set; }
    }
}