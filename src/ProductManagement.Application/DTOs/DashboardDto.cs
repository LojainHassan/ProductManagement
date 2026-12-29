namespace ProductManagement.Application.DTOs;

public class DashboardDto
{
    public int ProductCount { get; set; }
    public int CategoryCount { get; set; }
    public int LowStockCount { get; set; }
    public IReadOnlyList<ProductDto> RecentProducts { get; set; } = [];
}
