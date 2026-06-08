using Microsoft.Extensions.DependencyInjection;
using ShopApplication.BLL.Interfaces;
using ShopApplication.BLL.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShopApplication.BLL.Extensions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddBllServices(this IServiceCollection services)
        {
            services.AddScoped<IItemService, ItemService>();
            services.AddScoped<ISalesOrderService, SalesOrderService>();
            services.AddScoped<ISalesOrderDetailService, SalesOrderDetailService>();
            services.AddScoped<IDailyTotalsService, DailyTotalsService>();
            services.AddScoped<ICustomerService, CustomerService>();

            return services;
        }
    }
}
