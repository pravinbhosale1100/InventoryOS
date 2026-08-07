namespace InventoryOS.Domain.Entities
{
    public class Product
    {
        public Guid Id { get; private set; }

        public string Name { get; private set; }

        public string SKU { get; private set; }

        public string? Description { get; private set; }

        public Guid CategoryId { get; private set; }

        public Guid? SupplierId { get; private set; }

        public string UnitOfMeasure { get; private set; }

        public decimal CurrentStock { get; private set; }

        public decimal MinimumStock { get; private set; }

        public decimal SellingPrice { get; private set; }

        public decimal PurchasePrice { get; private set; }

        public bool IsActive { get; private set; }

        public DateTime CreatedAt { get; private set; }

        public DateTime UpdatedAt { get; private set; }

        // Required by EF Core
        private Product()
        {
        }
        public Product(
            Guid id,
            string name,
            string sku,
            string? description,
            Guid categoryId,
            Guid? supplierId,
            string unitOfMeasure,
            decimal minimumStock,
            decimal sellingPrice,
            decimal purchasePrice)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Product name is required.");

            if (string.IsNullOrWhiteSpace(sku))
                throw new ArgumentException("SKU is required.");

            if (categoryId == Guid.Empty)
                throw new ArgumentException("Category is required.");

            if (string.IsNullOrWhiteSpace(unitOfMeasure))
                throw new ArgumentException("Unit of measure is required.");

            if (minimumStock < 0)
                throw new ArgumentException("Minimum stock cannot be negative.");

            if (sellingPrice < 0)
                throw new ArgumentException("Selling price cannot be negative.");

            if (purchasePrice < 0)
                throw new ArgumentException("Purchase price cannot be negative.");

            Id = id;
            Name = name.Trim();
            SKU = sku.Trim().ToUpper();
            Description = description?.Trim();
            CategoryId = categoryId;
            SupplierId = supplierId;
            UnitOfMeasure = unitOfMeasure.Trim();

            CurrentStock = 0;
            MinimumStock = minimumStock;
            SellingPrice = sellingPrice;
            PurchasePrice = purchasePrice;

            IsActive = true;

            CreatedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
        }

        public Product(
            string name,
            string sku,
            string? description,
            Guid categoryId,
            Guid? supplierId,
            string unitOfMeasure,
            decimal minimumStock,
            decimal sellingPrice,
            decimal purchasePrice)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Product name is required.");

            if (string.IsNullOrWhiteSpace(sku))
                throw new ArgumentException("SKU is required.");

            if (categoryId == Guid.Empty)
                throw new ArgumentException("Category is required.");

            if (string.IsNullOrWhiteSpace(unitOfMeasure))
                throw new ArgumentException("Unit of measure is required.");

            if (minimumStock < 0)
                throw new ArgumentException("Minimum stock cannot be negative.");

            if (sellingPrice < 0)
                throw new ArgumentException("Selling price cannot be negative.");

            if (purchasePrice < 0)
                throw new ArgumentException("Purchase price cannot be negative.");

            Id = Guid.NewGuid();
            Name = name.Trim();
            SKU = sku.Trim().ToUpper();
            Description = description?.Trim();
            CategoryId = categoryId;
            SupplierId = supplierId;
            UnitOfMeasure = unitOfMeasure.Trim();

            CurrentStock = 0;
            MinimumStock = minimumStock;
            SellingPrice = sellingPrice;
            PurchasePrice = purchasePrice;

            IsActive = true;

            CreatedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
        }

        public void UpdateDetails(
            string name,
            string? description,
            Guid categoryId,
            Guid? supplierId,
            string unitOfMeasure)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Product name is required.");

            if (categoryId == Guid.Empty)
                throw new ArgumentException("Category is required.");

            if (string.IsNullOrWhiteSpace(unitOfMeasure))
                throw new ArgumentException("Unit of measure is required.");

            Name = name.Trim();
            Description = description?.Trim();
            CategoryId = categoryId;
            SupplierId = supplierId;
            UnitOfMeasure = unitOfMeasure.Trim();

            UpdatedAt = DateTime.UtcNow;
        }

        public void ChangeSellingPrice(decimal sellingPrice)
        {
            if (sellingPrice < 0)
                throw new ArgumentException("Selling price cannot be negative.");

            SellingPrice = sellingPrice;
            UpdatedAt = DateTime.UtcNow;
        }

        public void ChangePurchasePrice(decimal purchasePrice)
        {
            if (purchasePrice < 0)
                throw new ArgumentException("Purchase price cannot be negative.");

            PurchasePrice = purchasePrice;
            UpdatedAt = DateTime.UtcNow;
        }

        public void SetMinimumStock(decimal minimumStock)
        {
            if (minimumStock < 0)
                throw new ArgumentException("Minimum stock cannot be negative.");

            MinimumStock = minimumStock;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Activate()
        {
            if (IsActive)
                return;

            IsActive = true;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Deactivate()
        {
            if (!IsActive)
                return;

            IsActive = false;
            UpdatedAt = DateTime.UtcNow;
        }

        public void IncreaseStock(decimal quantity)
        {
            if (!IsActive)
                throw new InvalidOperationException("Inactive products cannot receive stock.");

            if (quantity <= 0)
                throw new ArgumentException("Quantity must be greater than zero.");

            CurrentStock += quantity;
            UpdatedAt = DateTime.UtcNow;
        }

        public void DecreaseStock(decimal quantity)
        {
            if (!IsActive)
                throw new InvalidOperationException("Inactive products cannot issue stock.");

            if (quantity <= 0)
                throw new ArgumentException("Quantity must be greater than zero.");

            if (quantity > CurrentStock)
                throw new InvalidOperationException("Insufficient stock.");

            CurrentStock -= quantity;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}