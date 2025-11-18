namespace IBTradingApp.Models;

public class Stock
{
    public int ContractId { get; set; }
    public string Symbol { get; set; } = string.Empty;
    public string SecurityType { get; set; } = "STK";
    public string Exchange { get; set; } = "SMART";
    public string Currency { get; set; } = "USD";
    public double LastPrice { get; set; }
    public double Bid { get; set; }
    public double Ask { get; set; }
    public long Volume { get; set; }
    public double Change { get; set; }
    public double ChangePercent { get; set; }
    public DateTime LastUpdate { get; set; }
}
