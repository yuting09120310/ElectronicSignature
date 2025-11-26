namespace ElectronicSignature.Models;

public class Department
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int? JurisdictionUnitId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    
    public virtual JurisdictionUnit? JurisdictionUnit { get; set; }
    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
