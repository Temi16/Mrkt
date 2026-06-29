using Mrkt.Domain.Enums;

namespace Mrkt.Domain.Entities;

public class Property
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid AgentId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Location { get; set; } = string.Empty;
    public string? State { get; set; }
    public string? City { get; set; }
    public PropertyType PropertyType { get; set; }
    public ListingStatus ListingStatus { get; set; } = ListingStatus.Draft;
    public int Bedrooms { get; set; }
    public int Bathrooms { get; set; }
    public double? SizeInSqm { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public User Agent { get; set; } = null!;
    public ICollection<PropertyImage> Images { get; set; } = [];
    public ICollection<Payment> Payments { get; set; } = [];
}
