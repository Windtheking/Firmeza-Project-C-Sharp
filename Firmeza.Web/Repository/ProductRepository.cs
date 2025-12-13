using Firmeza.Web.Data;
using Firmeza.Web.Models;
using Firmeza.Web.Service;
using Microsoft.EntityFrameworkCore;

namespace Firmeza.Web.Repository;

public class ProductRepository : IProductRepository
{
    private readonly ApplicationDbContext _context;

    public ProductRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Product>> GetAllAsync()
        => await _context.Products.ToListAsync();

    public async Task<Product?> GetByIdAsync(Guid id)
        => await _context.Products.FirstOrDefaultAsync(p => p.Id == id);

    public async Task AddAsync(Product product)
    {
        _context.Add(product);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Product product)
    {
        _context.Update(product);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Product product)
    {
        _context.Products.Remove(product);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> ExistsAsync(Guid id)
        => await _context.Products.AnyAsync(p => p.Id == id);

    public async Task<List<Product>> GetPagedAsync(int skip, int take)
    {
        return await _context.Products
            .OrderBy(p => p.Name) // 🔷 ESPACIO GENÉRICO
            .Skip(skip)
            .Take(take)
            .ToListAsync();
    }

}