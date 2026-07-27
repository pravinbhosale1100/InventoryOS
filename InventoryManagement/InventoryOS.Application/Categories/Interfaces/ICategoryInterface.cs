using InventoryOS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryOS.Application.Categories.Interfaces
{
    public interface ICategoryInterface
    {
        Task<bool> ExistsBynameAsync(string name, CancellationToken cancellationToken);
        Task<bool> AddAsync(Category category, CancellationToken cancellationToken);
        Task<Category?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
        Task<List<Category>> GetAllAsync(CancellationToken cancellationToken);
        Task SaveChangesAsync(CancellationToken cancellationToken);
    }
}
