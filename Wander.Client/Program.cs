using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.Extensions.Logging.Abstractions;
using Wander.Client;
using Wander.Client.APIs;

namespace Wander.Client
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebAssemblyHostBuilder.CreateDefault(args);

            // Register root components
            builder.RootComponents.Add<App>("#app");
            builder.RootComponents.Add<HeadOutlet>("head::after");

            // Configure services
            builder.Services.AddAntDesign();
            builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
            builder.Services.AddScoped<UserService>();
            builder.Services.AddScoped<TrailSegmentService>();
            builder.Services.AddScoped<UserPointService>();
            builder.Services.AddScoped<SessionTokenService>();
            builder.Services.AddBlazoredLocalStorage();
            builder.Services.AddBlazorDownloadFile();

            // Build and run the app
            await builder.Build().RunAsync();
        }
    }
}