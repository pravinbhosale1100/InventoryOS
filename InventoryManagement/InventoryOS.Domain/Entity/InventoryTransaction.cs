using InventoryOS.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryOS.Domain.Entity
{
    public class InventoryTransaction
    {
        public Guid Id { get; private set; }
        public Guid ProductId { get; private set; }
        public Guid SupplierId { get; private set; }
        public InventoryTransactionType TransactionType { get; private set; }
        public decimal Quantity { get; private set; }
        public decimal PurchasePrice { get; private set; }
        public string InvoiceNumber { get; private set; } = string.Empty;
        public decimal StockBefore { get; private set; }
        public decimal StockAfter { get; private set; }
        public string? Remarks { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public Guid CreatedByUserId { get; private set; }

        private InventoryTransaction()
        {
            // Required by EF Core
        }
        public InventoryTransaction(
            Guid productId,
            Guid supplierId,
            InventoryTransactionType transactionType, 
            decimal quantity,
            decimal purchasePrice,
            string invoiceNumber,
            decimal stockBefore,
            string? remarks,
            Guid createdByUserId)

        {
            if(productId == Guid.Empty)
                throw new ArgumentException("ProductId is required.");
            if(supplierId == Guid.Empty)
                throw new ArgumentException("SupplierId is required.");
            if(createdByUserId == Guid.Empty)
                throw new ArgumentException("CreatedByUserId is required.");
            if (quantity <= 0)
                throw new ArgumentException("Quantity must be greater than zero.");
            if(purchasePrice < 0)
                throw new ArgumentException("PurchasePrice cannot be negative.");
            if(string.IsNullOrWhiteSpace(invoiceNumber))
                throw new ArgumentNullException("InvoiceNumber is required.");

            Id = Guid.NewGuid();
            ProductId = productId;
            SupplierId = supplierId;
            TransactionType = transactionType;
            Quantity = quantity;
            PurchasePrice = purchasePrice;
            InvoiceNumber = invoiceNumber.Trim();
            StockBefore = stockBefore;
            StockAfter = CalculatoStockAfter(stockBefore, transactionType, quantity);
            Remarks = remarks?.Trim();
            CreatedAt = DateTime.UtcNow;
            CreatedByUserId = createdByUserId;
        }
        private static decimal CalculatoStockAfter(decimal stockBefore, InventoryTransactionType transactionType, decimal quantity)
        {
            return transactionType switch
            {
                InventoryTransactionType.StockIn => stockBefore + quantity,
                InventoryTransactionType.StockOut => stockBefore - quantity,
                InventoryTransactionType.Adjustment => stockBefore + quantity, // Assuming adjustment can be positive or negative
                _ => throw new ArgumentOutOfRangeException(nameof(transactionType), "Invalid transaction type."),
            };
        }
    }
}
