using Firmeza.Web.Models;
using Firmeza.Web.Service.Interfaces;

namespace Firmeza.Web.Service;

public class ProductService : IProductService
{
    private readonly IProductRepository _repo;
    private const int PageSize = 10;

    public ProductService(IProductRepository repo)
    {
        _repo = repo;
    }

    public async Task<List<Product>> GetAllAsync()
        => await _repo.GetAllAsync();

    public async Task<PagedResult<Product>> GetPagedAsync(int page, string? searchTerm = null)
    {
        // Validate page number
        if (page < 1)
            page = 1;

        // Calculate skip
        int skip = (page - 1) * PageSize;

        // Get total count and items with search filter
        var totalCount = await _repo.GetTotalCountAsync(searchTerm);
        var items = await _repo.GetPagedAsync(skip, PageSize, searchTerm);

        return new PagedResult<Product>
        {
            Items = items,
            CurrentPage = page,
            PageSize = PageSize,
            TotalCount = totalCount,
            SearchTerm = searchTerm
        };
    }

    public async Task<Product?> GetByIdAsync(Guid id)
        => await _repo.GetByIdAsync(id);

    public async Task CreateAsync(Product product)
    {
        product.Id = Guid.NewGuid();
        await _repo.AddAsync(product);
    }

    public async Task UpdateAsync(Product product)
    {
        await _repo.UpdateAsync(product);
    }

    public async Task DeleteAsync(Guid id)
    {
        var product = await _repo.GetByIdAsync(id);
        if (product == null) return;

        await _repo.DeleteAsync(product);
    }
};