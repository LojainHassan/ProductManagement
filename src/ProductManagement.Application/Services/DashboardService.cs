using AutoMapper;
using ProductManagement.Application.DTOs;
using ProductManagement.Application.Interfaces;
using ProductManagement.Domain.Interfaces;

namespace ProductManagement.Application.Services;

public class DashboardService : IDashboardService
{
    private const int LowStockThreshold = 10;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public DashboardService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<DashboardDto> GetAsync(CancellationToken cancellationToken = default)
    {
        var products = await _unitOfWork.Products.ListWithCategoryAsync(cancellationToken);

        return new DashboardDto
        {
            ProductCount = await _unitOfWork.Products.CountAsync(cancellationToken),
            CategoryCount = await _unitOfWork.Categories.CountAsync(cancellationToken),
            LowStockCount = await _unitOfWork.Products.CountLowStockAsync(LowStockThreshold, cancellationToken),
            RecentProducts = _mapper.Map<List<ProductDto>>(products
                .OrderByDescending(p => p.CreatedAtUtc)
                .Take(5)
                .ToList())
        };
    }
}
