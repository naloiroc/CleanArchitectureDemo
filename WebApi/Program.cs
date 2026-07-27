using Application;
using Infrastructure;
using Scalar.AspNetCore;
using WebApi.Filters;
using WebApi.Middleware;
using WebApi.OpenApi;

namespace WebApi;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddControllers();
        // builder.Services.AddControllers(options => options.Filters.Add<ApiResponseFilter>());
        
        // Add services to the container.
        builder.Services.AddAuthorization();

        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi(options =>
        {
            options.AddDocumentTransformer((document, _, _) =>
            {
                document.Info.Title = "Clean Architecture Demo API";
                document.Info.Version = "v1";
                document.Info.Description = "Sample Web API built with Clean Architecture, Dapper, and FluentValidation.";
                return Task.CompletedTask;
            });

            // ApiResponseFilter wraps every successful (2xx) response at runtime in { code, message, data };
            // reflect that same shape in the generated schema instead of the raw per-action type.
            options.AddOperationTransformer<ApiResponseSchemaTransformer>();
        });

        builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
        builder.Services.AddProblemDetails();
        
        builder.Services.AddApplication();
        builder.Services.AddInfrastructure(builder.Configuration);
        
        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.MapScalarApiReference();
        }

        app.UseExceptionHandler();
        // app.UseHttpsRedirection();

        app.UseAuthorization();

        app.MapControllers();
        app.Run();
    }
}