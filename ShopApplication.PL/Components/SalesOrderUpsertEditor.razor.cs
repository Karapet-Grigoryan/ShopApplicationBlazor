using Microsoft.AspNetCore.Components;
using ShopApplication.BLL.DTOs;
using ShopApplication.PL.Models;

namespace ShopApplication.PL.Components
{
    public partial class SalesOrderUpsertEditor
    {
        // Parameter

        [Parameter]
        public SalesOrderUpsertVm Vm { get; set; } = new();

        [Parameter]
        public List<CustomerDto> Customers { get; set; } = [];

        [Parameter]
        public List<ItemDto> Items { get; set; } = [];

        private bool IsEdit => !string.IsNullOrEmpty(Vm.Order.OrderNbr) && Vm.OrderLines.Count > 0;


        //-----------------------------------Event-----------------------------------

        // Add default Line
        private void AddLine()
        {
            Vm.OrderLines.Add(new SalesOrderDetailDto
            {
                OrderNbr = Vm.Order.OrderNbr,
                DetailId = 0,
                ItemCode = "",
                Description = "",
                Quantity = 1,
                Price = 0,
                Amount = 0,
                Taxable = false,
                TaxRate = 0,
                TaxAmount = 0
            });
        }

        // Remove Line
        private void RemoveLine(SalesOrderDetailDto line)
        {
            Vm.OrderLines.Remove(line);
        }

        // Recalc Line
        private void RecalculateLine(SalesOrderDetailDto line)
        {
            line.Amount = GetAmount(line);
            line.TaxAmount = GetTaxAmount(line);
        }

        // ItemSelect Changed
        private void OnItemChanged(SalesOrderDetailDto line, string? itemCode)
        {
            var item = GetItem(itemCode);

            line.ItemCode = item?.ItemCode ?? string.Empty;
            line.Description = item?.Description ?? string.Empty;
            line.Price = item?.Price ?? 0;
            line.Taxable = item?.Taxable ?? false;

            if (!line.Taxable)
            {
                line.TaxRate = 0;
                line.TaxAmount = 0;
            }

            RecalculateLine(line);
        }


        // Quantity Changed
        private void OnQuantityChanged(SalesOrderDetailDto line, int quantity)
        {
            line.Quantity = Math.Max(1, quantity);
            RecalculateLine(line);
        }

        // Price Changed
        private void OnPriceChanged(SalesOrderDetailDto line, decimal price)
        {
            line.Price = Math.Max(0, price);
            RecalculateLine(line);
        }

        // Autofill fields Existing OrderNumber
        private async Task LoadExistingOrderIfAny()
        {
            var orderNbr = Vm.Order.OrderNbr?.Trim();

            if (string.IsNullOrWhiteSpace(orderNbr))
            {
                return;
            }

            var existingOrder = await SalesOrderService.GetByOrderNbrAsync(orderNbr);

            if (existingOrder is null)
            {
                return;
            }

            var existingLines = await SalesOrderDetailService.GetAllOrderLinesByOrderNbrAsync(orderNbr);

            Vm.Order = existingOrder;
            Vm.OrderLines = existingLines.ToList();

            // foreach (var line in Vm.OrderLines)
            // {
            //     RecalculateLine(line);
            // }
        }

        //-----------------------------------Get-----------------------------------

        // Get Amount Line
        private decimal GetAmount(SalesOrderDetailDto line)
        {
            return line.Quantity * line.Price;
        }

        // Get Tax Amount
        private decimal GetTaxAmount(SalesOrderDetailDto line)
        {
            if (!line.Taxable)
            {
                return 0;
            }

            return GetAmount(line) * line.TaxRate / 100;
        }

        // Get Subtotal
        private decimal GetSubtotal()
        {
            return Vm.OrderLines.Sum(GetAmount);
        }

        // Get TaxTotal
        private decimal GetTaxTotal()
        {
            return Vm.OrderLines.Sum(GetTaxAmount);
        }

        // Get Total
        private decimal GetTotal()
        {
            return GetSubtotal() + GetTaxTotal();
        }

        // Get Item
        private ItemDto? GetItem(string? itemCode)
        {
            if (string.IsNullOrWhiteSpace(itemCode))
            {
                return null;
            }

            return Items.FirstOrDefault(x => x.ItemCode == itemCode);
        }

        // Get Item Cost
        private decimal GetItemCost(string? itemCode)
        {
            return GetItem(itemCode)?.Cost ?? 0;
        }

        // Is Item Taxable
        private bool IsItemTaxable(string? itemCode)
        {
            return GetItem(itemCode)?.Taxable == true;
        }

        //-----------------------------------TaxTable-----------------------------------

        // Get Tax Lines
        private IEnumerable<SalesOrderDetailDto> GetTaxLines()
        {
            return Vm.OrderLines.Where(line => GetItem(line.ItemCode)?.Taxable == true);
        }

        // Taxable Checkbox Changed
        private void OnToTaxChanged(SalesOrderDetailDto line, bool toTax)
        {
            line.Taxable = toTax;
            RecalculateLine(line);
        }

        // Tax Rate Changed
        private void OnTaxRateChanged(SalesOrderDetailDto line, decimal taxRate)
        {
            line.TaxRate = Math.Max(0, taxRate);
            RecalculateLine(line);
        }

        //-----------------------------------Validation-----------------------------------

        // Price Validation
        private bool IsPriceInvalid(SalesOrderDetailDto line)
        {
            var item = GetItem(line.ItemCode);

            if (item is null)
            {
                return false;
            }

            return line.Price <= item.Cost;
        }

        // Price Class Depending On The Price Validation
        private string GetPriceClass(SalesOrderDetailDto line)
        {
            return IsPriceInvalid(line)
                ? "form-control is-invalid"
                : "form-control";
        }

        // Submit Button Validation
        public bool HasValidationErrors()
        {
            return Vm.OrderLines.Count == 0 || Vm.OrderLines.Any(IsPriceInvalid);
        }
    }
}
