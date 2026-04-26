using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
namespace ProductAPI;

// annotation
[ApiController]
[Route("api/[controller]")]
public class ProductController : ControllerBase
{
    private readonly AppDbContext _context;

    private readonly IMemoryCache _cache;

    private readonly IWebHostEnvironment _env;

    public ProductController(AppDbContext context, IMemoryCache cache, IWebHostEnvironment env)
    {
        _context = context;
        _cache = cache;
        _env = env;
    }

    
}
