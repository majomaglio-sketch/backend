using System.Collections.Generic;

namespace RetroDevsAPI.Data{
    public class Globals{
        public static bool debugMode = true;
    }

    public class Lists{
        public static List<Classes.Account> accounts = new List<Classes.Account>();
        public static List<Classes.Client> clients = new List<Classes.Client>();
        public static List<Classes.TopUser> topLastAccounts = new List<Classes.TopUser>();
        public static List<Classes.TopUser> topCredits = new List<Classes.TopUser>();
        public static List<Classes.TopUser> topDiamonds = new List<Classes.TopUser>();
        public static List<Classes.TopUser> topDuckets = new List<Classes.TopUser>();
        public static List<Classes.Article> articles =  new List<Classes.Article>();
        public static List<Classes.Tweet> tweets = new List<Classes.Tweet>();
        public static List<Classes.Rank> ranks = new List<Classes.Rank>();
        public static List<Classes.Photo> photos = new List<Classes.Photo>();
    }

    public class MySqlHandler{
        public static string GetConnectionString(){
            string host = "127.0.0.1";
            string uid = "root";
            string password = "asdasd123";
            string db = "db";
            string ssl = "none";

            return "SERVER=" + host + "; DATABASE=" + db + "; UID=" + uid + "; PASSWORD=" + password + "; SSLMODE=" + ssl + ";";
        }
    }
}