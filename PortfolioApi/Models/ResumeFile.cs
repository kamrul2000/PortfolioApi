namespace PortfolioApi.Models;

public class ResumeFile
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public User User { get; set; } = default!;

    public string OriginalFileName { get; set; } = default!;
    public string StoredPath { get; set; } = default!;
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
}
