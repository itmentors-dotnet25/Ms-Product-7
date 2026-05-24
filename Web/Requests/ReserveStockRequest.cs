using Application.Features.Stock.ReserveStock;

namespace Web.Requests;

/// <summary>
/// HTTP-запрос на резервирование стока.
/// </summary>
public record ReserveStockRequest(
    Guid ProductId,
    int Quantity,
    string CorrelationId
)
{
    /// <summary>
    /// Маппинг HTTP DTO → Application Command.
    /// </summary>
    public ReserveStockCommand ToCommand() => new ReserveStockCommand(
        ProductId,
        Quantity,
        CorrelationId
    );
}
