using Microsoft.Extensions.DependencyInjection;
using ShopApplication.DAL.Interfaces;
using ShopApplication.DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShopApplication.DAL.Extensions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddDalServices(this IServiceCollection services)
        {
            services.AddScoped<IItemRepository, ItemRepository>();
            services.AddScoped<ISalesOrderRepository, SalesOrderRepository>();
            services.AddScoped<ISalesOrderDetailRepository, SalesOrderDetailRepository>();
            services.AddScoped<ICustomerRepository, CustomerRepository>();

            return services;
        }
    }
}
