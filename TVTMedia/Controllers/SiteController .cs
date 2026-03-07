
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TVTMedia.Controllers;

// file quản cáo ads.txt cho Google: google.com, pub-4772558027240339, DIRECT, f08c47fec0942fa0
[AllowAnonymous]
[Route("ads.txt")]
[ApiController]
public class AdsController : ControllerBase
{
    [HttpGet]
    [ResponseCache(Duration = 86400)]
    public IActionResult Index()
    {
        const string content = "google.com, pub-4772558027240339, DIRECT, f08c47fec0942fa0";
        return Content(content, "text/plain; charset=utf-8");
    }
}
