using Microsoft.AspNetCore.JsonPatch.SystemTextJson;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace GwEquivalent.Api.Host.Filters;

public class JsonPatchDocumentSchemaFilter
{
    public void Apply(IOpenApiSchema schema, SchemaFilterContext context)
    {
        if (!IsJsonPatchDocument(context.Type))
            return;

        if (schema is not OpenApiSchema concrete)
            return;

        concrete.Properties?.Clear();
        concrete.AdditionalProperties = null;
        concrete.Type = JsonSchemaType.Array;
        concrete.Items = new OpenApiSchema
        {
            Type = JsonSchemaType.Object,
            Properties = new Dictionary<string, IOpenApiSchema>
            {
                ["op"] = new OpenApiSchema
                {
                    Type = JsonSchemaType.String,
                    Description = "The operation type (add, remove, replace, move, copy, test)."
                },
                ["path"] = new OpenApiSchema
                {
                    Type = JsonSchemaType.String,
                    Description = "A JSON pointer to the target location."
                },
                ["value"] = new OpenApiSchema
                {
                    Description = "The value to use in the operation."
                },
                ["from"] = new OpenApiSchema
                {
                    Type = JsonSchemaType.String,
                    Description = "A JSON pointer to the source location (for move/copy)."
                }
            },
            Required = new HashSet<string> { "op", "path" }
        };
    }

    private static bool IsJsonPatchDocument(Type type)
    {
        if (type == typeof(JsonPatchDocument))
            return true;

        return type.IsGenericType && type.GetGenericTypeDefinition() == typeof(JsonPatchDocument<>);
    }
}