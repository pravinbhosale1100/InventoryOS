using InventoryOS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryOS.Infrastructure.Persistence
{
    public class DatabaseSeeder
    {
        private readonly InventoryDbContext _context;
        public DatabaseSeeder(InventoryDbContext context)
        {
            _context = context;
        }
        public async Task SeedAsync()
        {
            await SeedRolesAsync();

            await SeedUsersAsync();

            await SeedCategoriesAsync();

            await SeedSuppliersAsync();

            await SeedProductsAsync();
        }

        private async Task SeedRolesAsync()
        {
            if (await _context.Roles.AnyAsync())
                return;
            var admin = new Role(SeedIds.AdminRoleId,"Admin", "SystemAdministrator");
            _context.Roles.Add(admin);
            await _context.SaveChangesAsync();
        }
        private async Task SeedUsersAsync()
        {
            if (await _context.Users.AnyAsync())
                return;

            var adminRole = await _context.Roles
                .FirstAsync(x => x.Name == "Admin");

            var adminUser = new User(SeedIds.AdminUserId,
                "Pravin",
                "Bhosale",
                "admin@inventoryos.com",
                "TEMP_HASH",
                adminRole.Id);

            _context.Users.Add(adminUser);

            await _context.SaveChangesAsync();
        }
        private async Task SeedCategoriesAsync()
        {
            if (await _context.Categories.AnyAsync())
                return;

            var category = new Category(SeedIds.SteelCategoryId,
                "Steel",
                "Steel Products");

            _context.Categories.Add(category);

            await _context.SaveChangesAsync();
        }
        private async Task SeedSuppliersAsync()
        {
            if (await _context.Suppliers.AnyAsync())
                return;

            var supplier = new Supplier(SeedIds.TataSteelSupplierId,
                "Tata Steel",
                "Rahul Sharma",
                "rahul@tatasteel.com",
                "9876543210",
                "27ABCDE1234F1Z5",
                "Mumbai");

            _context.Suppliers.Add(supplier);

            await _context.SaveChangesAsync();
        }
        private async Task SeedProductsAsync()
        {
            if (await _context.Products.AnyAsync())
                return;

            var category = await _context.Categories
                .FirstAsync(x => x.Id == SeedIds.SteelCategoryId);

            var supplier = await _context.Suppliers
                .FirstAsync(x => x.Id == SeedIds.TataSteelSupplierId);

            var product = new Product(
                SeedIds.SteelRodProductId,
                "Steel Rod 12mm",
                "STL001",
                "Mild Steel Rod",
                category.Id,
                supplier.Id,
                "Piece",
                20,
                650,
                520);

            _context.Products.Add(product);

            await _context.SaveChangesAsync();
        }
    }
}
