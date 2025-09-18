using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace EventController.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class EventController : ControllerBase
    {
        public static List<Event> events = new List<Event> { new Event { Id = 10, Title = "HappyBirthday", End = new DateTime() , Start = new DateTime() } ,
        new Event { Id = 13, Title = "Bar-Mizva", End = new DateTime() , Start = new DateTime() }};


        // GET: api/<EventController>
        [HttpGet]
        public IEnumerable<Event> Get()
        {
            return events;
        }

        // GET api/<EventController>/5
        [HttpGet("{id}")]
        public Event Get(int id)
        {
            return events.Find(i => i.Id == id);
        }

        // POST api/<EventController>
        [HttpPost]
        public void Post([FromBody] Event value)
        {
            events.Add(value);
        }

        // PUT api/<EventController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] Event value)
        {
            var index=events.FindIndex(i => i.Id == id);
            events[index].Title = value.Title;
            events[index].End = value.End;
            events[index].Start = value.Start;
        }

        // DELETE api/<EventController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
            var ev=events.Find(i => i.Id == id);
            events.Remove(ev);
        }
    }
}
