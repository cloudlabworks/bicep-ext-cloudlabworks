using System.Text.Json;
using Azure.Bicep.Types.Concrete;
using Bicep.Local.Extension.Host.Extensions;
using Bicep.Local.Extension.Host.Handlers;
using Bicep.Local.Extension.Types.Attributes;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder();
builder.AddBicepExtensionHost(args);
builder.Services
    .AddBicepExtension("cloudlabworks", "0.1.0", isSingleton: true, typeAssembly: typeof(Program).Assembly)
    .WithResourceHandler<PermissionsHandler>();
var app = builder.Build();
app.MapBicepExtension();
await app.RunAsync();

public class PermissionsIdentifier
{
    [TypeProperty("The lookup name", ObjectTypePropertyFlags.Identifier | ObjectTypePropertyFlags.Required)]
    public required string Name { get; set; }
}

[ResourceType("NC2Permissions")]
public class Permissions : PermissionsIdentifier
{
    [TypeProperty("aws, azure or gcp", ObjectTypePropertyFlags.Required)]
    public required string Cloud { get; set; }

    [TypeProperty("The supported NC2 onboarding role", ObjectTypePropertyFlags.Required)]
    public required string Role { get; set; }

    [TypeProperty("The public JSON response", ObjectTypePropertyFlags.ReadOnly)]
    public string? ResponseJson { get; set; }
}

public class PermissionsHandler : TypedResourceHandler<Permissions, PermissionsIdentifier>
{
    private static readonly HttpClient Http = new(new HttpClientHandler { AllowAutoRedirect = false, MaxResponseHeadersLength = 32 }) {
        Timeout = TimeSpan.FromSeconds(10), MaxResponseContentBufferSize = 1024 * 1024,
    };

    protected override Task<ResourceResponse> Preview(ResourceRequest request, CancellationToken cancellationToken)
        => Task.FromResult(GetResponse(request));

    protected override async Task<ResourceResponse> CreateOrUpdate(ResourceRequest request, CancellationToken cancellationToken)
    {
        var p = request.Properties;
        if ((p.Cloud, p.Role) is not (("aws", "onboarding-user") or ("azure", "nc2-app") or ("gcp", "console-sa") or ("gcp", "nodes-sa")))
            throw new InvalidOperationException("Unsupported cloud and role.");
        using var get = new HttpRequestMessage(HttpMethod.Get, $"https://api.cloudlabworks.dev/v1/nc2/permissions/{p.Cloud}/{p.Role}");
        get.Headers.Accept.ParseAdd("application/json");
        get.Headers.UserAgent.ParseAdd("bicep-ext-cloudlabworks/0.1.0");
        using var response = await Http.SendAsync(get, cancellationToken);
        response.EnsureSuccessStatusCode();
        var text = await response.Content.ReadAsStringAsync(cancellationToken);
        using var json = JsonDocument.Parse(text);
        var data = json.RootElement;
        if (data.GetProperty("cloud").GetString() != p.Cloud ||
            data.GetProperty("role").GetString() != p.Role ||
            string.IsNullOrEmpty(data.GetProperty("source").GetProperty("url").GetString()) ||
            string.IsNullOrEmpty(data.GetProperty("source").GetProperty("fetched").GetString()) ||
            data.GetProperty("lists").ValueKind != JsonValueKind.Object)
            throw new InvalidOperationException("The public API returned incomplete or wrong-target evidence.");
        p.ResponseJson = text;
        return GetResponse(request);
    }

    protected override PermissionsIdentifier GetIdentifiers(Permissions properties)
        => new() { Name = properties.Name };
}
