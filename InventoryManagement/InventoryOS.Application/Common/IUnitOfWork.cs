using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryOS.Application.Common
{
    public interface IUnitOfWork
    {
        Task BeginTransactionAsync(CancellationToken token);
        Task CommitTransactionAsync(CancellationToken token);
        Task RollbackAsync(CancellationToken token);
        Task SaveChangesAsync(CancellationToken token);
    }
}
