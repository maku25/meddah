using Core.Enums;

namespace Core.Entities;

public class PricingRule
{
    public Guid Id { get; set; }
    public GenerationStep Step { get; set; }
    public string ProviderKey { get; set; } = "";
    public string ModelKey { get; set; } = "";
    public string UnitType { get; set; } = "";
    public int UnitSize { get; set; } = 1;
    public decimal UnitPriceUsd { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}