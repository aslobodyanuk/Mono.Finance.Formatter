using AutoMapper;
using Finance.Formatter.Core.Mapper;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.Formatter.Core
{
    public static class DIConfiguration
    {
        public static IServiceCollection RegisterCoreServices(this IServiceCollection services)
        {
            services.AddTransient<ExchangeService>();
            services.AddTransient<ProcessingService>();

            services.AddSingleton<CSVParserService>();
            services.AddSingleton<ExportService>();

            services.AddSingleton<IMapperProvider, MapperProvider>();
            services.AddSingleton(x => GetMapper(x));

            return services;
        }

        private static IMapper GetMapper(IServiceProvider serviceProvider)
        {
            var provider = serviceProvider.GetRequiredService<IMapperProvider>();
            return provider.GetMapper();
        }
    }
}
