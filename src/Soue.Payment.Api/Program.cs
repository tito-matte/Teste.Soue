using Microsoft.EntityFrameworkCore;
using Soue.Payment.Api.Interfaces;
using Soue.Payment.Api.Services;
using Soue.Payment.Domain.Data;

namespace Soue.Payment.Api
{
    public static class Program
    {
        private static void ConfigureMiddlewares(WebApplication app)
        {
            app.UseHttpsRedirection();
            app.MapControllers();
        }
        private static void ConfigureServices(WebApplicationBuilder builder)
        {
            builder.Services.AddSingleton<IPaymentServices, SecurePayPaymentService>();
            builder.Services.AddSingleton<IPaymentServices, FastPayPaymentService>();
            builder.Services.AddHttpClient<FastPayPaymentService>();
            builder.Services.AddControllers();
            builder.Services.AddDbContext<PaymentContext>((provider, options) => options.UseNpgsql(provider.GetRequiredService<IConfiguration>().GetConnectionString("DefaultConnection")));
        }
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            ConfigureServices(builder);
            var app = builder.Build();
            await using (app.ConfigureAwait(false))
            {
                ConfigureMiddlewares(app);
                await app.RunAsync().ConfigureAwait(false);
            }
        }
    }
}