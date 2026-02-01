namespace PortfolioApi.Models;

public class PortfolioProfile
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public User User { get; set; } = default!;

    // store parsed portfolio JSON (later generated from resume)
    public string PortfolioJson { get; set; } = "{}";
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
