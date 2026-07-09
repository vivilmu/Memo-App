

using MemoApp.Infrastructure.Model;
using System.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
namespace MemoApp.Infrastructure{

    public static class DepedencyInjections{
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
            {
                var ConstringMemo = configuration["DbContextSettings:postgresql:MemoDatabase"] ?? "";
                services.AddDbContext<MemoAppDbContext>(options =>
                    options.UseNpgsql(ConstringMemo)
                );  
                
                services.AddScoped<IUserRepository, UserRepository>();
                services.AddScoped<IMemoRepository, MemoRepository>();
                services.AddScoped<IUserService, UserService>();
                services.AddScoped<IMemoService, MemoService>();
                return services;
            }
            
    }
}