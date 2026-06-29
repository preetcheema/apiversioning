using Asp.Versioning.ApiExplorer;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace ProductCatalog.Infrastructure;

public class VersionInfoTransformer: IOpenApiDocumentTransformer
{
    public Task TransformAsync(OpenApiDocument document, 
        OpenApiDocumentTransformerContext context,
        CancellationToken cancellationToken)
    {
        var provider = context.ApplicationServices.GetRequiredService<IApiVersionDescriptionProvider>();

        var version = provider.ApiVersionDescriptions.FirstOrDefault(d => d.GroupName == context.DocumentName);
        if (version is null)
        {
            return Task.CompletedTask;
        }
        
        var status = version.IsDeprecated?"Deprecated":"Active";
        document.Info.Title = $"Product catalog with {version.GroupName}";
        document.Info.Description = $"{status} endpoint. Product catalog API, version {version.ApiVersion}.";
        document.Info.Version=version.ApiVersion.ToString();
        return Task.CompletedTask;
    }
}