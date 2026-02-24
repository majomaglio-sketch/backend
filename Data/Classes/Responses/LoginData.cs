using System.Collections.Generic;

namespace RetroDevsAPI.Data.Classes.Responses{
    public class LoginData{
        public string sso { get; set; }
        public Data.Classes.Account account { get; set; }
    }
}