using InventoryOS.Application.Common;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryOS.Infrastructure.Persistence.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly InventoryDbContext _context;
        private IDbContextTransaction? _transaction;
        public UnitOfWork(InventoryDbContext context)
        {
            _context = context;
        }
        public async Task BeginTransactionAsync(CancellationToken token)
        {
            await _context.Database.BeginTransactionAsync(token);
        }
        public async Task CommitTransactionAsync(CancellationToken token)
        {
            await _context.Database.CommitTransactionAsync(token);
        }
        public async Task RollbackAsync(CancellationToken token)
        {
            await _context.Database.RollbackTransactionAsync(token);
        }
        public async Task SaveChangesAsync(CancellationToken token)
        {
            await _context.SaveChangesAsync(token);
        }
        
    }
}
