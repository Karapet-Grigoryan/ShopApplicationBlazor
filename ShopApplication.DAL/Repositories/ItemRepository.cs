using Microsoft.EntityFrameworkCore;
using ShopApplication.DAL.Context;
using ShopApplication.DAL.Entities;
using ShopApplication.DAL.Interfaces;

namespace ShopApplication.DAL.Repositories
{
    internal class ItemRepository : IItemRepository
    {
        private readonly ShopDbDevContext _db;

        public ItemRepository(ShopDbDevContext db)
        {
            _db = db;
        }

        public async Task<IReadOnlyList<Item>> GetAllItemsAsync()
        {
            return await _db.Items
                .OrderBy(i => i.ItemCode)
                .AsNoTracking()
                .ToListAsync();
        }
        public async Task<IReadOnlyList<Item>> GetInStockItemsAsync()
        {
            return await _db.Items
                .Where(i => i.Quantity > 0)
                .OrderBy(i => i.ItemCode)
                .AsNoTracking()
                .ToListAsync();
        }
        public async Task<Item?> GetByCodeItemAsync(string itemCode)
        {
            return await _db.Items
                .FirstOrDefaultAsync(i => i.ItemCode == itemCode);
        }
        public async Task<bool> ExistsItemAsync(string itemCode)
        {
            return await _db.Items
                .AnyAsync(i => i.ItemCode == itemCode);
        }
        public async Task<bool> AddItemAsync(Item item)
        {
            await _db.Items.AddAsync(item);
            return await _db.SaveChangesAsync() > 0;
        }
        public async Task<bool> UpdateItemAsync(Item item)
        {
            int affectedRows = await _db.Items
                .Where(i => i.ItemCode == item.ItemCode)
                .ExecuteUpdateAsync(s => s
                .SetProperty(i => i.Description, item.Description)
                .SetProperty(i => i.ItemType, item.ItemType)
                .SetProperty(i => i.Cost, item.Cost)
                .SetProperty(i => i.Price, item.Price)
                .SetProperty(i => i.Quantity, item.Quantity)
                .SetProperty(i => i.Taxable, item.Taxable));
            return affectedRows > 0;
        }
        public async Task<bool> DeleteItemAsync(string itemCode)
        {
            return await _db.Items
                .Where(i => i.ItemCode == itemCode)
                .ExecuteDeleteAsync() > 0;
        }
    }
}
