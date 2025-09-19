using System.Reflection;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace DeprecatedApiDemo.Filters
{
    // Marks operations as deprecated in Swagger if the controller or action has [Obsolete]
    public class DeprecatedOperationFilter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            var methodInfo = context.MethodInfo;
            var obsoleteAttr = methodInfo.GetCustomAttribute<ObsoleteAttribute>()
                              ?? methodInfo.DeclaringType?.GetCustomAttribute<ObsoleteAttribute>();

            if (obsoleteAttr != null)
            {
                operation.Deprecated = true;
                operation.Description = (operation.Description ?? "") + $" **Deprecated**: {obsoleteAttr.Message}";
            }
        }
    }
}
