using System.Fabric;
using Microsoft.ServiceFabric.Services.Communication.AspNetCore;
using Microsoft.ServiceFabric.Services.Communication.Runtime;
using Microsoft.ServiceFabric.Services.Runtime;

namespace WebApiCore;

/// <summary>A stateless Service Fabric service that hosts the web API on HTTP.sys.</summary>
internal sealed class WebApiCore(StatelessServiceContext context) : StatelessService(context)
{
    protected override IEnumerable<ServiceInstanceListener> CreateServiceInstanceListeners() =>
    [
        new ServiceInstanceListener(serviceContext =>
            new HttpSysCommunicationListener(serviceContext, "ServiceEndpoint", (url, listener) =>
            {
                ServiceEventSource.Current.ServiceMessage(serviceContext, $"Starting HTTP.sys on {url}");

                var builder = WebApplication.CreateBuilder(
                    new WebApplicationOptions { ContentRootPath = Directory.GetCurrentDirectory() });
                builder.Services.AddSingleton(serviceContext);
                builder.WebHost
                    .UseHttpSys()
                    .UseServiceFabricIntegration(listener, ServiceFabricIntegrationOptions.None)
                    .UseUrls(url);

                return WebApi.Build(builder);
            }))
    ];
}
