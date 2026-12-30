using Core.Enums;

namespace Core.Entities;

public class AppSettings
{
    public Guid Id { get; set; }
    public ExecutionMode GlobalMode { get; set; } = ExecutionMode.Simulation;
    public decimal MonthlyBudgetCapUsd { get; set; } = 20m;
    public bool BlockOnBudgetExceeded { get; set; } = true;
    public int MaxAutoRetries { get; set; } = 1;
    public string UiLocale { get; set; } = "fr";
    public decimal UsdToEurRate { get; set; } = 0.90m;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}