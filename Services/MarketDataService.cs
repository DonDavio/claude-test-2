using IBTradingApp.Models;
using System.Collections.Concurrent;

namespace IBTradingApp.Services;

public class MarketDataService
{
    private readonly IBClientService _ibClient;
    private readonly ILogger<MarketDataService> _logger;
    private readonly ConcurrentDictionary<string, Stock> _stockData = new();
    private readonly ConcurrentDictionary<string, int> _symbolToRequestId = new();
    private readonly Random _random = new();

    public event EventHandler<Stock>? StockPriceUpdated;

    public MarketDataService(IBClientService ibClient, ILogger<MarketDataService> logger)
    {
        _ibClient = ibClient;
        _logger = logger;
    }

    public async Task<Stock?> SubscribeToMarketData(string symbol)
    {
        if (!_ibClient.IsConnected)
        {
            _logger.LogWarning("Cannot subscribe to market data: Not connected to IB");
            return null;
        }

        if (_symbolToRequestId.ContainsKey(symbol))
        {
            _logger.LogInformation($"Already subscribed to {symbol}");
            return _stockData.GetValueOrDefault(symbol);
        }

        try
        {
            var requestId = _ibClient.GetNextRequestId();
            _symbolToRequestId[symbol] = requestId;

            // In a real implementation, you would use:
            // var contract = new Contract
            // {
            //     Symbol = symbol,
            //     SecType = "STK",
            //     Exchange = "SMART",
            //     Currency = "USD"
            // };
            // _ibClient.ClientSocket.reqMktData(requestId, contract, "", false, false, null);

            var stock = new Stock
            {
                Symbol = symbol,
                ContractId = requestId,
                LastUpdate = DateTime.Now
            };

            _stockData[symbol] = stock;

            // Mock: Start simulating price updates
            _ = SimulatePriceUpdates(symbol);

            _logger.LogInformation($"Subscribed to market data for {symbol}");
            return stock;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error subscribing to market data for {symbol}");
            return null;
        }
    }

    public void UnsubscribeFromMarketData(string symbol)
    {
        if (_symbolToRequestId.TryRemove(symbol, out var requestId))
        {
            // In a real implementation: _ibClient.ClientSocket.cancelMktData(requestId);
            _stockData.TryRemove(symbol, out _);
            _logger.LogInformation($"Unsubscribed from market data for {symbol}");
        }
    }

    public Stock? GetStockData(string symbol)
    {
        return _stockData.GetValueOrDefault(symbol);
    }

    public IEnumerable<Stock> GetAllStocks()
    {
        return _stockData.Values;
    }

    // Mock implementation: Simulate real-time price updates
    private async Task SimulatePriceUpdates(string symbol)
    {
        // Initialize with base prices
        var basePrice = symbol switch
        {
            "AAPL" => 180.0,
            "MSFT" => 380.0,
            "GOOGL" => 140.0,
            "AMZN" => 150.0,
            "TSLA" => 250.0,
            _ => 100.0
        };

        while (_symbolToRequestId.ContainsKey(symbol))
        {
            try
            {
                await Task.Delay(1000);

                if (!_stockData.TryGetValue(symbol, out var stock))
                    break;

                // Simulate price movement
                var change = (_random.NextDouble() - 0.5) * 2;
                var previousPrice = stock.LastPrice == 0 ? basePrice : stock.LastPrice;
                var newPrice = previousPrice + change;

                stock.LastPrice = Math.Round(newPrice, 2);
                stock.Bid = Math.Round(newPrice - 0.05, 2);
                stock.Ask = Math.Round(newPrice + 0.05, 2);
                stock.Volume += _random.Next(100, 1000);
                stock.Change = Math.Round(newPrice - basePrice, 2);
                stock.ChangePercent = Math.Round((stock.Change / basePrice) * 100, 2);
                stock.LastUpdate = DateTime.Now;

                StockPriceUpdated?.Invoke(this, stock);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating price for {symbol}");
                break;
            }
        }
    }
}
