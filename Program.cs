using System.Net.Sockets;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.AspNetCore.Server.Kestrel.Core;

var builder = FunctionsApplication.CreateBuilder(args);

// Adiciona a configuração manualmente (opcional)
builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
{
    ["Functions:Worker:HostEndpoint"] = "127.0.0.1:9091"
});

builder.ConfigureFunctionsWebApplication();

builder.Services.Configure<KestrelServerOptions>(options =>
{
    options.Limits.MaxRequestBufferSize = 1024 * 1024 * 10; // 10 MB
});

builder.Build().Run();using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.AspNetCore.Server.Kestrel.Core;

var builder = FunctionsApplication.CreateBuilder(args);

// Adiciona a configuração manualmente (opcional)
builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
{
    ["Functions:Worker:HostEndpoint"] = "127.0.0.1:9091"
});

builder.ConfigureFunctionsWebApplication();

builder.Services.Configure<KestrelServerOptions>(options =>
{
    options.Limits.MaxRequestBufferSize = 1024 * 1024 * 10; // 10 MB
});

builder.Build().Run();