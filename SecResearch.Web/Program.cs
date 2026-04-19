using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using SecResearch.Web;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Point to our local API
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri("https://localhost:7145") });

await builder.Build().RunAsync();
