using ShopApplication.BLL.DTOs;
using ShopApplication.BLL.Enums;
using ShopApplication.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShopApplication.BLL.Interfaces
{
    public interface IItemService
    {
        Task<IReadOnlyList<ItemDto>> GetAllItemsAsync();
        Task<IReadOnlyList<ItemDto>> GetInStockItemsAsync();
        Task<ItemDto?> GetByItemCodeAsync(string itemCode);
        Task<bool> ExistsItemAsync(string itemCode);
        Task<ServiceResult> AddItemAsync(ItemDto item);
        Task<ServiceResult> UpdateItemAsync(ItemDto item);
        Task<ServiceResult> DeleteItemAsync(string itemCode);
        Task<ServiceResult> IncreaseQuantityAsync(string itemCode, int quantity);
        Task<ServiceResult> DecreaseQuantityAsync(string itemCode, int quantity);
    }
}
