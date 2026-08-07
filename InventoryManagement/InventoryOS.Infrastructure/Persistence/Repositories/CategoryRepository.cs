
using InventoryOS.Application.Categories.Interfaces;
using InventoryOS.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InventoryOS.Infrastructure.Persistence.Repositories
{
    public class CategoryRepository : ICategoryInterface
    {
        private readonly InventoryDbContext _dbContext;
        public CategoryRepository(InventoryDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task AddAsync(Category category, CancellationToken cancellationToken)
        {
            await _dbContext.Categories
                .AddAsync(category, cancellationToken);
        }

        public async Task<bool> ExistsBynameAsync(string name, CancellationToken cancellationToken)
        {
            return await _dbContext.Categories
                .AnyAsync(c => c.Name == name, cancellationToken);
        }

        public Task<List<Category>> GetAllAsync(CancellationToken cancellationToken)
        {
            return _dbContext.Categories
                .OrderBy(c => c.Name)
                .ToListAsync(cancellationToken);
        }

        public Task<Category?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            return _dbContext.Categories
                .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        }

        public async Task SaveChangesAsync(CancellationToken cancellationToken)
        {
           await  _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
