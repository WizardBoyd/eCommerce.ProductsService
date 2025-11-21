

using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace BussinessLogicLayer
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddBussinessLogicLayer(this IServiceCollection services)
        {
            services.AddAutoMapper(config =>
            {
                config.AddProfile<Mappers.ProductMappingProfile>();
            });
            services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);
            services.AddScoped<Abstract.IProductsService, Services.ProductsService>();
            return services;
        }
    }
}
