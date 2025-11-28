using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.StaticFiles;
using VOMS.API.Services;
using VOMS.Application;
using VOMS.Infrastructure;
using VOMS.Persistence;

var builder = WebApplication.CreateBuilder(args);

// ============================================================================
// SERVICE REGISTRATION
// ============================================================================

// ----------------------------------------------------------------------------
// Core MVC Services
// ----------------------------------------------------------------------------

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler =
            System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.DefaultIgnoreCondition =
            System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
    });

builder.Services.AddHttpContextAccessor();

// ----------------------------------------------------------------------------
// Swagger / OpenAPI Services
// ----------------------------------------------------------------------------

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "VOMS API",
        Version = "v1",
        Description = "Vehicle Operations Monitoring System API"
    });
});

// ----------------------------------------------------------------------------
// Application Layer Services (Clean Architecture)
// ----------------------------------------------------------------------------

builder.Services.AddApplication();
builder.Services.AddInfrastructure();
builder.Services.AddPersistence(builder.Configuration);

// ----------------------------------------------------------------------------
// Authentication & Authorization Services
// ----------------------------------------------------------------------------

builder.Services.AddJwtTokenBearerAuthentication(builder.Configuration);

// ----------------------------------------------------------------------------
// Security Services
// ----------------------------------------------------------------------------

builder.Services.AddDataProtection();

// ----------------------------------------------------------------------------
// CORS Policy Configuration
// ----------------------------------------------------------------------------

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// ----------------------------------------------------------------------------
// Form Options Configuration (File Upload Limits)
// ----------------------------------------------------------------------------

builder.Services.Configure<FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 209715200; // 200 MB
});

// ============================================================================
// BUILD APPLICATION
// ============================================================================

var app = builder.Build();

// ============================================================================
// MIDDLEWARE PIPELINE (Order Matters!)
// ============================================================================

// ----------------------------------------------------------------------------
// 1. Exception Handling (First in pipeline)
// ----------------------------------------------------------------------------

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

// ----------------------------------------------------------------------------
// 2. HTTPS Redirection
// ----------------------------------------------------------------------------

app.UseHttpsRedirection();

// ----------------------------------------------------------------------------
// 3. Static Files (Before Routing)
// ----------------------------------------------------------------------------

app.UseStaticFiles(new StaticFileOptions
{
    ContentTypeProvider = new FileExtensionContentTypeProvider
    {
        Mappings =
        {
            [".avif"] = "image/avif",
            [".webp"] = "image/webp",
            [".heif"] = "image/heif",
            [".heic"] = "image/heic",
            [".tiff"] = "image/tiff",
            [".jfif"] = "image/jpeg"
        }
    },
    OnPrepareResponse = ctx =>
    {
        ctx.Context.Response.Headers.Append(
            "Access-Control-Allow-Origin",
            "https://localhost:7147"
        );
    }
});

// ----------------------------------------------------------------------------
// 4. Routing
// ----------------------------------------------------------------------------

app.UseRouting();

// ----------------------------------------------------------------------------
// 5. CORS (After Routing, Before Auth)
// ----------------------------------------------------------------------------

app.UseCors("AllowAll");

// ----------------------------------------------------------------------------
// 6. Authentication & Authorization
// ----------------------------------------------------------------------------

app.UseAuthentication();
app.UseAuthorization();

// ----------------------------------------------------------------------------
// 7. Swagger UI (Development Only)
// ----------------------------------------------------------------------------

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "VOMS API v1");
        options.RoutePrefix = string.Empty;
    });
}

// ----------------------------------------------------------------------------
// 8. Endpoint Mapping (Last in pipeline)
// ----------------------------------------------------------------------------

app.MapControllers();

// ============================================================================
// RUN APPLICATION
// ============================================================================

app.Run();