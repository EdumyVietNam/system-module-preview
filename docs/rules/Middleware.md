# Middleware Standards

## [!] Middleware Pipeline Order

```csharp
// Program.cs — thứ tự quan trọng

app.UseSwagger();                    // 1. Swagger (development)
app.UseSwaggerUI();

app.UseHttpsRedirection();           // 2. HTTPS (optional)

app.UseRequestLocalization();        // 3. Localization (before auth)

app.UseAuthentication();             // 4. Authentication
app.UseAuthorization();              // 5. Authorization

app.MapControllers();                // 6. Controllers
app.Run();
```

## [!] Global Filters Registration

```csharp
builder.Services.AddControllers(options =>
{
    options.Filters.Add(typeof(ApiExceptionFilterAttribute));   // Exception handling
    options.Filters.Add(typeof(ReturnResponseAttribute));       // Response wrapping
});
```

## [!] ReturnResponseAttribute (ActionFilter)

```csharp
public class ReturnResponseAttribute : ResultFilterAttribute
{
    public override void OnResultExecuting(ResultExecutingContext context)
    {
        if (context.Result is ObjectResult originResult)
        {
            context.HttpContext.Response.ContentType = "application/json";
            int statusCode = originResult.StatusCode ?? StatusCodes.Status200OK;
            context.Result = MiddlewareContext.ModifyContentResult(statusCode, originResult.Value);
        }
        else
        {
            base.OnResultExecuting(context);
        }
    }
}
```

## [!] ApiExceptionFilterAttribute (ExceptionFilter)

```csharp
public class ApiExceptionFilterAttribute : ExceptionFilterAttribute
{
    // Dictionary-based exception type dispatch
    private readonly IDictionary<Type, Action<ExceptionContext>> _exceptionHandlers;

    public override void OnException(ExceptionContext context)
    {
        HandleException(context);
        base.OnException(context);
    }
}
```

## [!] Filter Naming Convention

```csharp
// [!] Hậu tố Attribute cho filter classes
public class ApiExceptionFilterAttribute : ExceptionFilterAttribute { }
public class ReturnResponseAttribute : ResultFilterAttribute { }

// Khi register: typeof(ApiExceptionFilterAttribute) — bỏ hậu tố
```

## [!] Middleware Placement Rules

| Middleware/Filter | Type | Đặt tại |
|------------------|------|---------|
| ApiExceptionFilterAttribute | ExceptionFilterAttribute | `Presentation.Extensions/Middlewares/` |
| ReturnResponseAttribute | ResultFilterAttribute | `Presentation.Extensions/Middlewares/` |
| MiddlewareContext | static helper | `Presentation.Extensions/Middlewares/` |
| SwaggerExcludeAttribute | Attribute | `Presentation.Common/Attributes/` |
| DefaultValueSchemaFilter | ISchemaFilter | `Presentation.Common/Attributes/` |

## [!] Custom Swagger Filters

```csharp
// SwaggerExcludeAttribute — ẩn property trong Swagger
[AttributeUsage(AttributeTargets.Property)]
public class SwaggerExcludeAttribute : Attribute { }

// SwaggerExcludePropertySchemaFilter — xóa property khỏi schema
public class SwaggerExcludePropertySchemaFilter : ISchemaFilter { }

// DefaultValueSchemaFilter — hiển thị default value trong Swagger
public class DefaultValueSchemaFilter : ISchemaFilter { }
```
