using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace WebApi.OpenApi;

/// <summary>Rewrites every documented 2xx response schema into the <c>{ code, message, data }</c> envelope that <c>ApiResponseFilter</c> produces at runtime.</summary>
public sealed class ApiResponseSchemaTransformer : IOpenApiOperationTransformer
{
    public Task TransformAsync(OpenApiOperation operation, OpenApiOperationTransformerContext context, CancellationToken cancellationToken)
    {
        foreach (var (statusCode, response) in operation.Responses)
        {
            if (!int.TryParse(statusCode, out var code) || code is < 200 or >= 300)
                continue;

            var dataSchema = response.Content.Values.FirstOrDefault()?.Schema;

            var envelopeSchema = new OpenApiSchema
            {
                Type = JsonSchemaType.Object,
                Properties = new Dictionary<string, IOpenApiSchema>
                {
                    ["code"] = new OpenApiSchema { Type = JsonSchemaType.Integer, Format = "int32" },
                    ["message"] = new OpenApiSchema { Type = JsonSchemaType.String },
                    ["data"] = dataSchema ?? new OpenApiSchema(),
                },
                Required = new HashSet<string> { "code", "message" },
            };

            response.Content.Clear();
            response.Content["application/json"] = new OpenApiMediaType { Schema = envelopeSchema };
        }

        return Task.CompletedTask;
    }
}
