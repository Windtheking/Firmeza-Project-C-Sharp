using Firmeza.Web.Models;

namespace Firmeza.Web.Service.Interfaces;

public interface IProductService
{
    Task<List<Product>> GetAllAsync();
    Task<PagedResult<Product>> GetPagedAsync(int page, string? searchTerm = null); // UPDATED
    Task<Product?> GetByIdAsync(Guid id);
    Task CreateAsync(Product product);
    Task UpdateAsync(Product product);
    Task DeleteAsync(Guid id);
}