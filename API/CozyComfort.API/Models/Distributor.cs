namespace CozyComfort.API.Models;

/// <summary>
/// Represents a distributor who acts as an intermediary between
/// the manufacturer and sellers in the supply chain.
/// </summary>
public class Distributor
{
    public int DistributorId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ContactPerson { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Region { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public ICollection<DistributorStock> DistributorStocks { get; set; } = new List<DistributorStock>();
    public ICollection<Seller> Sellers { get; set; } = new List<Seller>();
}
