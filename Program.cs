using Asp.Versioning;
using Asp.Versioning.ApiExplorer;
using ProductCatalog.Infrastructure;
using ProductCatalog.Middleware;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
//builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.ConfigureOptions<ConfigureSwaggerOptions>();
builder.Services.AddApiVersioning(options =>
    {
        options.ApiVersionReader = ApiVersionReader.Combine( new UrlSegmentApiVersionReader(),
            new QueryStringApiVersionReader("api-version"),
            new HeaderApiVersionReader("X-Api-Version")
        );
        options.AssumeDefaultVersionWhenUnspecified = true;
        options.DefaultApiVersion = new ApiVersion(1, 0);
        options.ReportApiVersions = true;
    }).AddMvc()
    .AddApiExplorer(options =>
    {
        options.GroupNameFormat = "'v'VVV";
        options.SubstituteApiVersionInUrl = true;
    }).AddOpenApi(option =>
    {
        option.Document.AddDocumentTransformer<VersionInfoTransformer>();
    });

var app = builder.Build();

app.UseRouting();
app.UseMiddleware<ApiVersionSunsetMiddleware>();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().WithDocumentPerVersion();
       
  //  app.MapScalarApiReference("/docs");
     app.MapScalarApiReference("/docs",options =>
     {
         var descriptions = app.DescribeApiVersions();
    
         for (var i = 0; i < descriptions.Count; i++)
         {
             var description = descriptions[i];
             var isDefault = i == descriptions.Count - 1;
    
             // isDefault is used to mark the default API version in Scalar.
             // This decides which version is selected by default when users visit the Scalar UI.
             options.AddDocument(description.GroupName, description.GroupName, isDefault: isDefault);
         }
});

    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        var provider = app.Services.GetRequiredService<IApiVersionDescriptionProvider>();
        
        foreach (var description in provider.ApiVersionDescriptions)
        {
            options.SwaggerEndpoint($"/swagger/{description.GroupName}/swagger.json",
                description.GroupName.ToUpperInvariant());
        }
    });
}

app.MapControllers();
app.MapGet("/api-explorer/versions",(IApiVersionDescriptionProvider provider) =>
{
    var descriptions = provider.ApiVersionDescriptions
        .Select(d => new
        {
            GroupName = d.GroupName,
            Version = d.ApiVersion.ToString(),
            IsDeprecated = d.IsDeprecated
        })
        .ToList();

    return Results.Ok(descriptions);
});

app.Run();