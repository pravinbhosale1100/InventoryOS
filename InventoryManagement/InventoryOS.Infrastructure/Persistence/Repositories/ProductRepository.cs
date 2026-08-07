using InventoryOS.Application.Products.Interfaces;
using InventoryOS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace InventoryOS.Infrastructure.Persistence.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly InventoryDbContext _context;
        public ProductRepository(InventoryDbContext context)
        {
            _context = context;
        }
        public async Task<Product?> GetByIdAsync(Guid productId, CancellationToken token)
        {
            return await _context.Products.FirstOrDefaultAsync(x => x.Id == productId, token);

        }

        public  Task UpdateAsync(Product product, CancellationToken token)
        {
            _context.Products.Update(product);

            return Task.CompletedTask;
        }
    }
}
