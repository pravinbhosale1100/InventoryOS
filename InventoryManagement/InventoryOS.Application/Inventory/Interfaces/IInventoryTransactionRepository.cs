using InventoryOS.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryOS.Application.Inventory.Interfaces
{
    public interface IInventoryTransactionRepository
    {
        Task AddAsync(InventoryTransaction transaction, CancellationToken token);
    }
}
