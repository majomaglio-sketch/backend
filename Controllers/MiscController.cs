using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Cors;
using Newtonsoft.Json;
using System.Linq;
using CryptSharp;
using System.Threading.Tasks;

namespace RetroDevsAPI.Controllers{
    
    [EnableCors("*")]
    [Route("[controller]")]
    [ApiController]
    public class MiscController : ControllerBase{

        [HttpGet("getFigure")]
        public string auth(string username) {
            Data.Classes.Account account = Data.Lists.accounts.Find(x => x.username == username);
            if(account != null) return account.figure;
            else return "hr-841-31.hd-190-28.ch-255-73.lg-281-62.sh-290-62";
        }
    }
}