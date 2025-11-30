using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ASPCOREWEBAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FruitsAPIController : ControllerBase
    {
        public List<string> Fruits = new List<string>()
        {
            "Apple",
            "banana",
            "Cherry"
        };

        //get all fruits
        [HttpGet]
        public List<string> GetFruits()
        {
            return Fruits;
        }

        //Get by Id
        [HttpGet("{id}")]
        public string GetFruits(int id)
        {
            return Fruits.ElementAt(id);
        }

    }
}
