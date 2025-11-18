namespace IBTradingApp.Models;

public class Order
{
    public int OrderId { get; set; }
    public string Symbol { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty; // BUY or SELL
    public string OrderType { get; set; } = "MKT"; // MKT, LMT, STP, etc.
    public int Quantity { get; set; }
    public double? LimitPrice { get; set; }
    public double? StopPrice { get; set; }
    public string Status { get; set; } = "Pending";
    public DateTime CreatedAt { get; set; }
    public double? FilledPrice { get; set; }
    public int FilledQuantity { get; set; }
}

public class OrderRequest
{
    public string Symbol { get; set; } = string.Empty;
    public string Action { get; set; } = "BUY";
    public string OrderType { get; set; } = "MKT";
    public int Quantity { get; set; } = 100;
    public double? LimitPrice { get; set; }
    public double? StopPrice { get; set; }
}
