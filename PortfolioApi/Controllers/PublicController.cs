using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioApi.Data;

namespace PortfolioApi.Controllers;

[ApiController]
[Route("public")]
public class PublicController : ControllerBase
{
    private readonly AppDbContext _db;
    public PublicController(AppDbContext db) => _db = db;

    [HttpGet("portfolio/{username}.json")]
    public async Task<IActionResult> PortfolioJson(string username)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == username);
        if (user is null) return NotFound();

        var profile = await _db.PortfolioProfiles.FirstOrDefaultAsync(p => p.UserId == user.Id);
        if (profile is null) return NotFound();

        return Content(profile.PortfolioJson, "application/json");
    }
}
