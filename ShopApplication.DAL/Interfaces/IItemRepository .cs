using ShopApplication.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShopApplication.DAL.Interfaces
{
    public interface IItemRepository
    {
        Task<IReadOnlyList<Item>> GetAllItemsAsync();
        Task<IReadOnlyList<Item>> GetInStockItemsAsync();
        Task<Item?> GetByCodeItemAsync(string itemCode);
        Task<bool> ExistsItemAsync(string itemCode);
        Task<bool> AddItemAsync(Item item);
        Task<bool> UpdateItemAsync(Item item);
        Task<bool> DeleteItemAsync(string itemCode);
    }
}
