using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryOS.Application.Inventory.Command.StockIn
{
    public class StockInCommand
    {
        public Guid ProductId { get; set; }
        public Guid SupplierId { get; set; }
        public decimal Quantity { get; set; }
        public decimal PurchasePrice { get; set; }
        public string InvoiceNumber { get; set; } = string.Empty;
        public string? Remarks { get; set; }
        public Guid CreatedByUserId { get; set; }

    }
}
