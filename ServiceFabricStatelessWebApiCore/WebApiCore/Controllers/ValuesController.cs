using Microsoft.AspNetCore.Mvc;

namespace WebApiCore.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ValuesController : ControllerBase
{
    [HttpGet]
    public IEnumerable<string> Get() => ["value1", "value2"];

    [HttpGet("{id}")]
    public ActionResult<string> Get(int id) => "value";

    [HttpPost]
    public void Post([FromBody] string value)
    {
    }

    [HttpPut("{id}")]
    public void Put(int id, [FromBody] string value)
    {
    }

    [HttpDelete("{id}")]
    public void Delete(int id)
    {
    }
}
