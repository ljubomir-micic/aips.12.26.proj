namespace Server.Controllers;

[ApiController]
[Route("[controller]")]
public class ReviewController : ControllerBase
{
    public ReviewDbContext Context { get; set; }

    public ReviewController(ReviewDbContext context)
    {
        Context = context;
    }
    
}
