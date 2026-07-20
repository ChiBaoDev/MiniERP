namespace MiniERP.Api.DTOs.SalesOrders;

public class SalesOrderQueryDto
{
    public string? Status { get; set; }

    public DateTime? FromDate { get; set; }

    public DateTime? ToDate { get; set; }

    public int Page { get; set; } = 1;

    public int Limit { get; set; } = 10;
}
