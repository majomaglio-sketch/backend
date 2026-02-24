using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Linq;

namespace RetroDevsAPI.Controllers{
    
    [Route("[controller]")]
    [ApiController]
    public class TopsController : ControllerBase{

        [HttpGet("lastRegisters")]
        public string lastRegisters() { return JsonConvert.SerializeObject(Data.Lists.topLastAccounts); }

        [HttpGet("credits")]
        public string credits() { return JsonConvert.SerializeObject(Data.Lists.topCredits); }

        [HttpGet("duckets")]
        public string duckets() { return JsonConvert.SerializeObject(Data.Lists.topDuckets); }

        [HttpGet("diamonds")]
        public string diamonds() { return JsonConvert.SerializeObject(Data.Lists.topDiamonds); }

        [HttpGet("all")]
        public string all() { 
            dynamic tops = new System.Dynamic.ExpandoObject();
            tops.lastRegisters = Data.Lists.topLastAccounts;
            tops.credits = Data.Lists.topCredits;
            tops.duckets = Data.Lists.topDuckets;
            tops.diamonds = Data.Lists.topDiamonds;

            return JsonConvert.SerializeObject(tops);
        }
    }
}