using Mrkt.Domain.Enums;

namespace Mrkt.Contracts.Models.Property;

public record CreatePropertyRequest(
    string Title,
    string Description,
    decimal Price,
    string Location,
    string? State,
    string? City,
    PropertyType PropertyType,
    int Bedrooms,
    int Bathrooms,
    double? SizeInSqm,
    List<string>? ImageUrls
);

public record PropertySummary(
    Guid Id,
    string Title,
    decimal Price,
    string Location,
    PropertyType PropertyType,
    ListingStatus ListingStatus,
    int Bedrooms,
    int Bathrooms,
    string? PrimaryImageUrl,
    string AgentName,
    DateTime CreatedAt
);

public record PropertyDetail(
    Guid Id,
    string Title,
    string Description,
    decimal Price,
    string Location,
    string? State,
    string? City,
    PropertyType PropertyType,
    ListingStatus ListingStatus,
    int Bedrooms,
    int Bathrooms,
    double? SizeInSqm,
    List<string> ImageUrls,
    string AgentName,
    string AgentEmail,
    DateTime CreatedAt
);
