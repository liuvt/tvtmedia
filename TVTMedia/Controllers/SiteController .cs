
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text;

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


// Các đường dẫn có thể đánh dấu google bot không được truy cập hoặc được truy cập
[AllowAnonymous]
[Route("robots.txt")]
[ApiController]
public class RobotsController : ControllerBase
{
    private readonly ILogger<RobotsController> logger;
    public RobotsController(ILogger<RobotsController> _logger)
    {
        this.logger = _logger;
    }

    [HttpGet]
    [ResponseCache(Duration = 86400)]
    public IActionResult Index()
    {
        var baseUrl = $"{Request.Scheme}://{Request.Host}";
        var sb = new StringBuilder();

        sb.AppendLine("User-agent: *");
        sb.AppendLine("Allow: /");
        sb.AppendLine();

        sb.AppendLine("# Không cho phép bot truy cập các vùng nội bộ");
        sb.AppendLine("Disallow: /admin/");
        sb.AppendLine("Disallow: /api/");
        sb.AppendLine("Disallow: /_framework/");
        sb.AppendLine("Disallow: /swagger/");       // nếu có swagger
        sb.AppendLine();

        sb.AppendLine("# Khai báo sitemap chính cho website");
        sb.AppendLine($"Sitemap: {baseUrl}/sitemap.xml");

        return Content(sb.ToString(), "text/plain", Encoding.UTF8);
    }
}