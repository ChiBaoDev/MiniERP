namespace MiniERP.Api.DTOs.Auth;

public class ProfileResponseDto
{
    public int Id { get; set; }

    public string Email { get; set; } = string.Empty;

    public string? FullName { get; set; }

    public DateTime? CreatedAt { get; set; }

    public List<string> Roles { get; set; } = new();
}
