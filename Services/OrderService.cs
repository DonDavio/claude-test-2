using IBTradingApp.Models;
using System.Collections.Concurrent;

namespace IBTradingApp.Services;

public class OrderService
{
    private readonly IBClientService _ibClient;
    private readonly ILogger<OrderService> _logger;
    private readonly ConcurrentDictionary<int, Order> _orders = new();

    public event EventHandler<Order>? OrderStatusChanged;

    public OrderService(IBClientService ibClient, ILogger<OrderService> logger)
    {
        _ibClient = ibClient;
        _logger = logger;
    }

    public async Task<Order?> PlaceOrder(OrderRequest request)
    {
        if (!_ibClient.IsConnected)
        {
            _logger.LogWarning("Cannot place order: Not connected to IB");
            return null;
        }

        try
        {
            var orderId = _ibClient.GetNextOrderId();

            // In a real implementation, you would use:
            // var contract = new Contract
            // {
            //     Symbol = request.Symbol,
            //     SecType = "STK",
            //     Exchange = "SMART",
            //     Currency = "USD"
            // };
            //
            // var order = new IBApi.Order
            // {
            //     Action = request.Action,
            //     OrderType = request.OrderType,
            //     TotalQuantity = request.Quantity,
            //     LmtPrice = request.LimitPrice ?? 0,
            //     AuxPrice = request.StopPrice ?? 0
            // };
            //
            // _ibClient.ClientSocket.placeOrder(orderId, contract, order);

            var orderModel = new Order
            {
                OrderId = orderId,
                Symbol = request.Symbol,
                Action = request.Action,
                OrderType = request.OrderType,
                Quantity = request.Quantity,
                LimitPrice = request.LimitPrice,
                StopPrice = request.StopPrice,
                Status = "Submitted",
                CreatedAt = DateTime.Now
            };

            _orders[orderId] = orderModel;

            // Mock: Simulate order execution
            _ = SimulateOrderExecution(orderModel);

            _logger.LogInformation($"Order placed: {orderId} - {request.Action} {request.Quantity} {request.Symbol}");

            return orderModel;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error placing order");
            return null;
        }
    }

    public async Task<bool> CancelOrder(int orderId)
    {
        if (!_ibClient.IsConnected)
        {
            _logger.LogWarning("Cannot cancel order: Not connected to IB");
            return false;
        }

        try
        {
            // In a real implementation: _ibClient.ClientSocket.cancelOrder(orderId);

            if (_orders.TryGetValue(orderId, out var order))
            {
                order.Status = "Cancelled";
                OrderStatusChanged?.Invoke(this, order);
            }

            _logger.LogInformation($"Order cancelled: {orderId}");
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error cancelling order {orderId}");
            return false;
        }
    }

    public IEnumerable<Order> GetAllOrders()
    {
        return _orders.Values.OrderByDescending(o => o.CreatedAt);
    }

    public Order? GetOrder(int orderId)
    {
        return _orders.GetValueOrDefault(orderId);
    }

    // Mock implementation: Simulate order execution
    private async Task SimulateOrderExecution(Order order)
    {
        await Task.Delay(2000);

        if (order.Status == "Cancelled")
            return;

        order.Status = "Filled";
        order.FilledQuantity = order.Quantity;

        // Simulate fill price
        if (order.OrderType == "MKT")
        {
            order.FilledPrice = 100.0 + new Random().NextDouble() * 100;
        }
        else if (order.LimitPrice.HasValue)
        {
            order.FilledPrice = order.LimitPrice.Value;
        }

        OrderStatusChanged?.Invoke(this, order);
        _logger.LogInformation($"Order filled: {order.OrderId}");
    }
}
