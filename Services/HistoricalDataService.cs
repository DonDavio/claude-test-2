using IBTradingApp.Models;

namespace IBTradingApp.Services;

public class HistoricalDataService
{
    private readonly IBClientService _ibClient;
    private readonly ILogger<HistoricalDataService> _logger;
    private readonly Random _random = new();

    public HistoricalDataService(IBClientService ibClient, ILogger<HistoricalDataService> logger)
    {
        _ibClient = ibClient;
        _logger = logger;
    }

    public async Task<List<HistoricalBar>> GetHistoricalData(
        string symbol,
        string duration = "1 M",
        string barSize = "1 day",
        DateTime? endDateTime = null)
    {
        if (!_ibClient.IsConnected)
        {
            _logger.LogWarning("Cannot get historical data: Not connected to IB");
            return new List<HistoricalBar>();
        }

        try
        {
            var requestId = _ibClient.GetNextRequestId();

            // In a real implementation, you would use:
            // var contract = new Contract
            // {
            //     Symbol = symbol,
            //     SecType = "STK",
            //     Exchange = "SMART",
            //     Currency = "USD"
            // };
            //
            // var endDateTimeStr = (endDateTime ?? DateTime.Now).ToString("yyyyMMdd HH:mm:ss");
            // _ibClient.ClientSocket.reqHistoricalData(
            //     requestId, contract, endDateTimeStr, duration, barSize,
            //     "TRADES", 1, 1, false, null);

            // Mock: Generate historical data
            var bars = await GenerateMockHistoricalData(symbol, duration);

            _logger.LogInformation($"Retrieved {bars.Count} historical bars for {symbol}");
            return bars;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error getting historical data for {symbol}");
            return new List<HistoricalBar>();
        }
    }

    private async Task<List<HistoricalBar>> GenerateMockHistoricalData(string symbol, string duration)
    {
        await Task.Delay(500); // Simulate API call

        var bars = new List<HistoricalBar>();
        var days = duration switch
        {
            "1 M" => 30,
            "3 M" => 90,
            "6 M" => 180,
            "1 Y" => 365,
            _ => 30
        };

        var basePrice = symbol switch
        {
            "AAPL" => 180.0,
            "MSFT" => 380.0,
            "GOOGL" => 140.0,
            "AMZN" => 150.0,
            "TSLA" => 250.0,
            _ => 100.0
        };

        var currentPrice = basePrice;
        var startDate = DateTime.Now.AddDays(-days);

        for (int i = 0; i < days; i++)
        {
            var date = startDate.AddDays(i);

            // Skip weekends
            if (date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday)
                continue;

            var open = currentPrice;
            var change = (_random.NextDouble() - 0.48) * (basePrice * 0.02); // Slight upward bias
            var high = open + Math.Abs(_random.NextDouble() * (basePrice * 0.015));
            var low = open - Math.Abs(_random.NextDouble() * (basePrice * 0.015));
            var close = open + change;

            bars.Add(new HistoricalBar
            {
                Date = date.Date,
                Open = Math.Round(open, 2),
                High = Math.Round(high, 2),
                Low = Math.Round(low, 2),
                Close = Math.Round(close, 2),
                Volume = _random.Next(1000000, 10000000),
                WAP = Math.Round((high + low + close) / 3, 2),
                Count = _random.Next(1000, 5000)
            });

            currentPrice = close;
        }

        return bars;
    }
}
