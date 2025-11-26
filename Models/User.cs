namespace ElectronicSignature.Models;

public class User
{
    public int Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public int? DepartmentId { get; set; }
    public bool IsManager { get; set; }
    public string Role { get; set; } = "User";
    public string? Email { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    
    public virtual Department? Department { get; set; }
}
