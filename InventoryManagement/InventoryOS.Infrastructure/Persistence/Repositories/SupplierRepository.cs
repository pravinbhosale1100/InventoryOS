using InventoryOS.Application.Suppliers.Interfaces;
using InventoryOS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryOS.Infrastructure.Persistence.Repositories
{
    public class SupplierRepository : ISupplierRepository
    {
        private readonly InventoryDbContext _context;
        public SupplierRepository(InventoryDbContext context)
        {
            _context = context;
        }
        public async Task<Supplier?> GetByIdAsync(Guid supplierId, CancellationToken token)
        {
            return await _context.Suppliers.FirstOrDefaultAsync(s => s.Id == supplierId, token);
        }
    }
}
