using Asp.Versioning;
using Asp.Versioning.ApiExplorer;
using Microsoft.AspNetCore.Routing;

namespace ProductCatalog.Middleware;

public class ApiVersionSunsetMiddleware(RequestDelegate next, IApiVersionDescriptionProvider versionDescriptionProvider)
{
    public async Task InvokeAsync(HttpContext context)
    {
        context.Response.OnStarting(() =>
        {
            // Only run after routing has resolved an endpoint
            var endpoint = context.GetEndpoint();
            if (endpoint is null)
                return Task.CompletedTask;

            // Skip version-neutral endpoints entirely (e.g. legacy controllers, health checks)
            if (endpoint.Metadata.GetMetadata<IApiVersionNeutral>() is not null)
                return Task.CompletedTask;

            // Get the API version that was actually requested via the versioning feature
            var requestedVersion = context.Features.Get<IApiVersioningFeature>()?.RequestedApiVersion;
            if (requestedVersion is null)
                return Task.CompletedTask;

            // Check if this version is marked as deprecated using the version description provider
            // (more reliable than reading ApiVersionModel from endpoint metadata)
            var isDeprecated = versionDescriptionProvider.ApiVersionDescriptions
                .Any(d => d.ApiVersion == requestedVersion && d.IsDeprecated);

            if (!isDeprecated)
                return Task.CompletedTask;

            var sunsetAttribute = endpoint.Metadata.GetMetadata<SunsetAttribute>();

            // Only emit Sunset header if explicitly defined via [Sunset] attribute.
            // Never infer or default a sunset date — that would affect controllers
            // that simply haven't opted in (e.g. legacy controllers with default versioning).
            if (sunsetAttribute is null)
                return Task.CompletedTask;

            context.Response.Headers.Append("Sunset", sunsetAttribute.Date?.ToString("R")
                ?? DateTimeOffset.UtcNow.AddMonths(6).ToString("R"));

            // Successor version: prefer explicit attribute value, otherwise auto-discover
            // the latest non-deprecated version from the pre-built (startup-cached) descriptions
            var successorVersionString = sunsetAttribute?.SuccessorVersion
                ?? versionDescriptionProvider.ApiVersionDescriptions
                    .Where(d => !d.IsDeprecated)
                    .Select(d => d.ApiVersion)
                    .OrderByDescending(v => v)
                    .FirstOrDefault()
                    ?.ToString();

            if (successorVersionString is not null)
            {
                var path = context.Request.Path.Value?.Replace(
                    $"v{requestedVersion}",
                    $"v{successorVersionString}",
                    StringComparison.OrdinalIgnoreCase);

                context.Response.Headers.Append("Link", $"<{path}>; rel=\"successor-version\"");
            }

            return Task.CompletedTask;
        });

        await next(context);
    }
}
