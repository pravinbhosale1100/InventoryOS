using InventoryOS.Application.Common;
using InventoryOS.Application.Inventory.Interfaces;
using InventoryOS.Application.Products.Interfaces;
using InventoryOS.Application.Suppliers.Interfaces;
using InventoryOS.Domain.Entity;
using InventoryOS.Domain.Enums;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryOS.Application.Inventory.Command.StockIn
{

    public class StockInCommandHandler
    {
        private readonly IProductRepository _productRepository;
        private readonly ISupplierRepository _supplierRepository;
        private readonly IInventoryTransactionRepository _inventoryTransactionRepository;
        private readonly IUnitOfWork _unitOfWork;

        public StockInCommandHandler(IProductRepository productRepository, ISupplierRepository supplierRepository, IInventoryTransactionRepository inventoryTransactionRepository, IUnitOfWork unitOfWork)
        {
            _inventoryTransactionRepository = inventoryTransactionRepository;
            _productRepository = productRepository;
            _supplierRepository = supplierRepository;
            _unitOfWork = unitOfWork;
        }
        public async Task<Guid> Handle(StockInCommand command, CancellationToken token)
        {
            var product = await _productRepository.GetByIdAsync(command.ProductId, token);
            if (product == null) { throw new InvalidOperationException($"Product with ID {command.ProductId} not found."); }
            var supplier = await _supplierRepository.GetByIdAsync(command.SupplierId, token);
            if (supplier == null)
            {
                throw new InvalidOperationException($"Supplier with ID {command.SupplierId} not found.");
            }
            await _unitOfWork.BeginTransactionAsync(token);
            try
            {
                var stockBefore = product.CurrentStock;
                product.IncreaseStock(command.Quantity);

                var inventoryTransaction =
                    new InventoryTransaction(
                        product.Id,
                        supplier.Id,
                        InventoryTransactionType.StockIn,
                        command.Quantity,
                        command.PurchasePrice,
                        command.InvoiceNumber,
                        stockBefore,
                        command.Remarks,
                        command.CreatedByUserId);
                await _productRepository.UpdateAsync(product, token);
                await _inventoryTransactionRepository.AddAsync(inventoryTransaction, token);
                await _unitOfWork.SaveChangesAsync(token);
                await _unitOfWork.CommitTransactionAsync(token);
                return inventoryTransaction.Id;
            }
            catch (Exception)
            {
                await _unitOfWork.RollbackAsync(token);
                throw;
            }
        }
    }
}
