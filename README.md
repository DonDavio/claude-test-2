# Interactive Brokers Trading Application

A full-featured trading application built with .NET and Blazor Server that integrates with the Interactive Brokers TWS API.

## Features

- **Real-time Market Data**: View live stock prices with automatic updates
- **Trading Interface**: Place market, limit, stop, and stop-limit orders
- **Watchlist Management**: Track multiple stocks with real-time price updates
- **Historical Charts**: View historical price data and OHLC information
- **Order Management**: Monitor and manage all your orders in one place
- **Dashboard**: Quick overview of your trading activity

## Prerequisites

- .NET 8.0 SDK or later
- Interactive Brokers TWS (Trader Workstation) or IB Gateway
- Interactive Brokers account (paper trading or live)

## Setup

### 1. Download Interactive Brokers API

1. Download the IB API from: https://interactivebrokers.github.io/
2. Extract the API files
3. Create a `lib` folder in the project root
4. Copy `CSharpAPI.dll` to the `lib` folder
5. Uncomment the reference in `IBTradingApp.csproj`:

```xml
<Reference Include="CSharpAPI">
  <HintPath>lib\CSharpAPI.dll</HintPath>
</Reference>
```

### 2. Configure TWS/Gateway

1. Start TWS or IB Gateway
2. Enable API connections:
   - Go to File > Global Configuration > API > Settings
   - Enable "Enable ActiveX and Socket Clients"
   - Set the Socket port (default: 7497 for TWS, 4001 for Gateway)
   - Add "127.0.0.1" to trusted IP addresses
   - Disable "Read-Only API" if you want to place orders

### 3. Update Configuration

Edit `appsettings.json` to match your TWS/Gateway settings:

```json
{
  "InteractiveBrokers": {
    "Host": "127.0.0.1",
    "Port": 7497,
    "ClientId": 1
  }
}
```

- Port 7497: TWS
- Port 4001: IB Gateway
- Port 7496: TWS Paper Trading
- Port 4002: IB Gateway Paper Trading

## Running the Application

1. Start TWS or IB Gateway
2. Run the application:

```bash
dotnet run
```

3. Open your browser to `https://localhost:5001` (or the URL shown in the console)
4. Click "Connect" in the top right corner to connect to IB

## Project Structure

```
IBTradingApp/
├── Models/              # Data models (Stock, Order, HistoricalBar, etc.)
├── Services/            # Business logic and IB API integration
│   ├── IBClientService.cs
│   ├── MarketDataService.cs
│   ├── OrderService.cs
│   └── HistoricalDataService.cs
├── Pages/               # Blazor pages
│   ├── Index.razor      # Dashboard
│   ├── Watchlist.razor  # Stock watchlist
│   ├── Trading.razor    # Order placement
│   ├── Charts.razor     # Historical charts
│   └── Orders.razor     # Order management
├── Shared/              # Shared components
│   ├── MainLayout.razor
│   ├── NavMenu.razor
│   └── ConnectionStatus.razor
└── wwwroot/            # Static files (CSS, JS)
```

## Implementation Notes

### Mock Mode

The current implementation includes **mock services** that simulate IB API responses. This allows you to:
- Test the UI without connecting to TWS
- Develop and debug without an IB account
- See how the app works before integrating the real API

To use the real IB API:
1. Download and reference `CSharpAPI.dll`
2. Update the service implementations to use actual IB API calls
3. Replace mock implementations in:
   - `IBClientService.cs` (connection handling)
   - `MarketDataService.cs` (market data subscriptions)
   - `OrderService.cs` (order placement)
   - `HistoricalDataService.cs` (historical data retrieval)

### Security Considerations

- **Never commit credentials**: Don't hardcode API keys or account info
- **Use HTTPS**: Always run over HTTPS in production
- **Validate inputs**: All user inputs are validated
- **Error handling**: Comprehensive error handling is included
- **Read-only mode**: Consider enabling read-only API for testing

### Chart Integration

The Charts page is set up for easy integration with charting libraries:
- **Chart.js**: Popular and lightweight
- **Radzen Charts**: Native Blazor components
- **Syncfusion**: Feature-rich commercial option
- **ApexCharts**: Modern and interactive

## API Documentation

Interactive Brokers API documentation:
- Official Docs: https://interactivebrokers.github.io/tws-api/
- C# Samples: https://interactivebrokers.github.io/tws-api/cs_sample.html

## Troubleshooting

### Connection Issues

1. Verify TWS/Gateway is running
2. Check the port number in `appsettings.json`
3. Ensure API is enabled in TWS configuration
4. Check firewall settings

### Order Placement Issues

1. Ensure you have sufficient buying power
2. Check if Read-Only API is disabled
3. Verify market hours (US markets: 9:30 AM - 4:00 PM ET)
4. Check order validations (min quantity, price increments)

### Market Data Issues

1. Verify you have market data subscriptions
2. Check if the exchange is open
3. Ensure symbol is valid and exists

## License

This is a demonstration application. Use at your own risk. Not financial advice.

## Disclaimer

This application is for educational purposes only. Trading stocks involves risk. Always test with paper trading before using real money. The developers are not responsible for any trading losses.
