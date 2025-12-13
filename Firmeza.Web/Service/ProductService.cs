using Firmeza.Web.Models;

namespace Firmeza.Web.Service;

public class ProductService : IProductService
{
    private readonly IProductRepository _repo;
    private const int PageSize = 10; // 🔷 ESPACIO GENÉRICO

    public ProductService(IProductRepository repo)
    {
        _repo = repo;
    }

    public async Task<List<Product>> GetAllAsync()
        => await _repo.GetAllAsync();

    public async Task<List<Product>> GetPagedAsync(int page)
    {
        // 🔷 ESPACIO GENÉRICO: validación de página
        if (page < 1)
            page = 1;

        int skip = (page - 1) * PageSize;

        return await _repo.GetPagedAsync(skip, PageSize);
    }

    public async Task<Product?> GetByIdAsync(Guid id)
        => await _repo.GetByIdAsync(id);

    public async Task CreateAsync(Product product)
    {
        // 🔷 ESPACIO GENÉRICO: reglas de negocio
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
}
