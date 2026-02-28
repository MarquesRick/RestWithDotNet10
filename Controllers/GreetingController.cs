using Microsoft.AspNetCore.Mvc;
using RestWithDotNet10.Model;

namespace RestWithDotNet10.Controllers;

[ApiController]
[Route("[controller]")]
public class GreetingController : ControllerBase
{
    
    private static long _counter = 0;
    private static readonly string _name = "Hello, {0}!";
    
    [HttpGet]
    public Greeting Get([FromQuery]string name = "world")
    {
        var id = Interlocked.Increment(ref _counter);
        var content =  string.Format("Hello, {0}!", name);
        return new Greeting(id, content);
    }
}