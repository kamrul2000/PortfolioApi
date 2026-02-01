using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioApi.Data;
using PortfolioApi.Models;

namespace PortfolioApi.Controllers;

[ApiController]
[Route("api/resume")]
public class ResumeController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IWebHostEnvironment _env;

    public ResumeController(AppDbContext db, IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
    }

    [HttpPost("upload")]
    [Authorize]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(10_000_000)]
    public async Task<IActionResult> Upload([FromForm] IFormFile file)

    {
        if (file is null || file.Length == 0) return BadRequest(new { message = "No file" });

        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var username = User.FindFirstValue(ClaimTypes.Name)!;

        var storageRoot = Path.Combine(_env.ContentRootPath, "Storage", "resumes", userId.ToString());
        Directory.CreateDirectory(storageRoot);

        var safeName = Path.GetFileName(file.FileName);
        var storedPath = Path.Combine(storageRoot, $"{DateTime.UtcNow:yyyyMMddHHmmss}_{safeName}");

        await using (var stream = System.IO.File.Create(storedPath))
        {
            await file.CopyToAsync(stream);
        }

        _db.ResumeFiles.Add(new ResumeFile
        {
            UserId = userId,
            OriginalFileName = safeName,
            StoredPath = storedPath
        });

        // For now: create a dummy portfolio json (later we parse resume)
        var profile = await _db.PortfolioProfiles.FirstAsync(p => p.UserId == userId);
        profile.PortfolioJson = $@"
{{
  ""name"": ""{username}"",
  ""title"": ""Software Developer"",
  ""summary"": ""This is auto-generated on localhost. Next step: parse resume into real data."",
  ""contact"": {{ ""email"": """", ""phone"": """", ""location"": """" }},
  ""skills"": [""Angular"", "".NET"", ""SQL""],
  ""projects"": [],
  ""experience"": [],
  ""education"": []
}}";

        profile.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        return Ok(new { message = "Uploaded", fileName = safeName });
    }
}
