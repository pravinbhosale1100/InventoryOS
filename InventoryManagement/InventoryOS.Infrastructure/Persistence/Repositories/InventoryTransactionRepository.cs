using InventoryOS.Application.Inventory.Interfaces;
using InventoryOS.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryOS.Infrastructure.Persistence.Repositories
{
    public class InventoryTransactionRepository : IInventoryTransactionRepository
    {
        private readonly InventoryDbContext _context;
        public InventoryTransactionRepository(InventoryDbContext dbContext)
        {
            
            _context = dbContext;
        }
        public async Task AddAsync(InventoryTransaction transaction, CancellationToken token)
        {
            await _context.InventoryTransactions.AddAsync(transaction, token);
        }
    }
}
