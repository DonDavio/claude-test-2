namespace IBTradingApp.Models;

public class Position
{
    public string Symbol { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public double AverageCost { get; set; }
    public double CurrentPrice { get; set; }
    public double MarketValue { get; set; }
    public double UnrealizedPnL { get; set; }
    public double RealizedPnL { get; set; }
}
