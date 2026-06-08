using ShopApplication.BLL.DTOs;
using ShopApplication.BLL.Interfaces;
using ShopApplication.DAL.Entities;
using ShopApplication.DAL.Interfaces;
using ShopApplication.BLL.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShopApplication.BLL.Services
{
    internal class ItemService : IItemService
    {
        private readonly IItemRepository _itemRepository;

        public ItemService(IItemRepository itemRepository)
        {
                _itemRepository = itemRepository;
        }

        public async Task<IReadOnlyList<ItemDto>> GetAllItemsAsync()
        {
            var items = await _itemRepository.GetAllItemsAsync();
            return [.. items.Select(i => MapToDto(i))]; // return items.Select(i => MapToDto(i)).ToList();
        }
        public async Task<IReadOnlyList<ItemDto>> GetInStockItemsAsync()
        {
            var items = await _itemRepository.GetInStockItemsAsync();
            return [.. items.Select(i => MapToDto(i))];
        }
        public async Task<ItemDto?> GetByItemCodeAsync(string itemCode)
        {
            var item = await _itemRepository.GetByCodeItemAsync(itemCode);
            return item is null ? null : MapToDto(item);
        }
        public async Task<bool> ExistsItemAsync(string itemCode)
        {
            return await _itemRepository.ExistsItemAsync(itemCode);
        }
        public async Task<ServiceResult> AddItemAsync(ItemDto itemDto)
        {
            var existingItem = await _itemRepository.GetByCodeItemAsync(itemDto.ItemCode);

            if (existingItem is not null)
            {
                itemDto.Quantity += existingItem!.Quantity;
                var updated = await _itemRepository.UpdateItemAsync(MapToEntity(itemDto));
                return updated ? ServiceResult.Success : ServiceResult.ValidationError;
            }

            var added = await _itemRepository.AddItemAsync(MapToEntity(itemDto));
            return added ? ServiceResult.Success : ServiceResult.ValidationError;
        }
        public async Task<ServiceResult> UpdateItemAsync(ItemDto itemDto)
        {
            var exists = await _itemRepository.ExistsItemAsync(itemDto.ItemCode);
            if (!exists)
            {
                return ServiceResult.NotFound;
            }

            var updated = await _itemRepository.UpdateItemAsync(MapToEntity(itemDto));
            return updated ? ServiceResult.Success : ServiceResult.ValidationError;
        }
        public async Task<ServiceResult> DeleteItemAsync(string itemCode)
        {
            var exists = await _itemRepository.ExistsItemAsync(itemCode);
            if (!exists)
            {
                return ServiceResult.NotFound;
            }

            var deleted = await _itemRepository.DeleteItemAsync(itemCode);
            return deleted ? ServiceResult.Success : ServiceResult.ValidationError;
        }

        public async Task<ServiceResult> IncreaseQuantityAsync(string itemCode, int quantity)
        {
            if (quantity <= 0)
            {
                return ServiceResult.ValidationError;
            }

            var item = await _itemRepository.GetByCodeItemAsync(itemCode);
            if (item is null) { return ServiceResult.NotFound; }

            item.Quantity += quantity;
            var updated = await _itemRepository.UpdateItemAsync(item);
            return updated ? ServiceResult.Success : ServiceResult.ValidationError;
        }

        public async Task<ServiceResult> DecreaseQuantityAsync(string itemCode, int quantity)
        {
            if (quantity <= 0)
            {
                return ServiceResult.ValidationError;
            }

            var item = await _itemRepository.GetByCodeItemAsync(itemCode);
            if (item is null) { return ServiceResult.NotFound; }

            if (item.Quantity < quantity)
            {
                return ServiceResult.ValidationError;
            }
            item.Quantity -= quantity;
            var updated = await _itemRepository.UpdateItemAsync(item);
            return updated ? ServiceResult.Success : ServiceResult.ValidationError;
        }

        private static ItemDto MapToDto(Item item)
        {
            return new ItemDto
            {
                ItemCode = item.ItemCode,
                Description = item.Description,
                ItemType = item.ItemType,
                Cost = item.Cost,
                Price = item.Price,
                Quantity = item.Quantity,
                Taxable = item.Taxable,
            };
        }
        private static Item MapToEntity(ItemDto dto)
        {
            return new Item
            {
                ItemCode = dto.ItemCode,
                Description = dto.Description,
                ItemType = dto.ItemType,
                Cost = dto.Cost,
                Price = dto.Price,
                Quantity = dto.Quantity,
                Taxable = dto.Taxable,
            };
        }
    }
}
