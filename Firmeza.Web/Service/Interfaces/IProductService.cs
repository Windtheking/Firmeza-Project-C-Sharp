using Firmeza.Web.Models;

namespace Firmeza.Web.Service;

public interface IProductService
{
        Task<List<Product>> GetAllAsync();
        Task<Product?> GetByIdAsync(Guid id);
        Task CreateAsync(Product product);
        Task UpdateAsync(Product product);
        Task DeleteAsync(Guid id);
        
        Task<List<Product>> GetPagedAsync(int page);
}