namespace TechRepairSystem.Application.RepairOrders.Queries;

public class RepairOrderQuery
{
    public string? Search { get; set; }

    public string? Status { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public decimal? MinCost { get; set; }
    public decimal? MaxCost { get; set; }

    // Pagination
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
