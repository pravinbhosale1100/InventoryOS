using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryOS.Application.Inventory.Command.StockIn
{
    public class StockInCommandValidator : AbstractValidator<StockInCommand>
    {
        public StockInCommandValidator()
        {
            RuleFor(x => x.ProductId)
                .NotEmpty()
                .WithMessage("ProductId is required.");
            RuleFor(x => x.SupplierId)
                .NotEmpty()
                .WithMessage("SupplierId is required.");
            RuleFor(x => x.Quantity)
                .Cascade(CascadeMode.Stop)
                .GreaterThan(0)
                .WithMessage("Quantity must be greater than zero.");
            RuleFor(x => x.PurchasePrice)
                .Cascade(CascadeMode.Stop)
                .GreaterThanOrEqualTo(0)
                .WithMessage("PurchasePrice cannot be negative.");
            RuleFor(x => x.InvoiceNumber)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("InvoiceNumber is required.")
                .MaximumLength(50)
                .WithMessage("InvoiceNumber cannot exceed 50 characters.");
            RuleFor(x => x.Remarks)
                .MaximumLength(500)
                .WithMessage("Remarks cannot exceed 500 characters.");
            RuleFor(RuleFor => RuleFor.CreatedByUserId)
                .NotEmpty()
                .WithMessage("CreatedByUserId is required.");
        }
    }
}
