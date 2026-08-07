using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryOS.Domain.Enums
{
    public enum InventoryTransactionType
    {
        StockIn = 1,
        StockOut = 2,
        Adjustment = 3,
    }
}
