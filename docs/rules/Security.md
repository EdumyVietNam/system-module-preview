# Security Standards

## [!] JWT Authentication

```csharp
// Program.cs
builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateLifetime = true,
        ClockSkew = TimeSpan.FromDays(config.GetValue("Security:Tokens:Expiry", 14)),
        ValidateIssuer = false,
        ValidateAudience = false,
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(config.GetValue<string>("Security:Tokens:Key")))
    };
});
```

## [!] JWT Configuration

```json
{
  "Security": {
    "Tokens": {
      "Key": "<secret-key>",
      "Issuer": "Issuer",
      "Audience": "Audience",
      "Expiry": 120
    }
  }
}
```

## [!] JWT Security Model

```csharp
public class JwtSecurityToken
{
    public string Key { get; set; }
    public string Issuer { get; set; }
    public string Audience { get; set; }
    public int Expiry { get; set; } // in days
}
```

## [!] Authorization Policies

```csharp
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminRole",
        policy => policy.RequireClaim("isAdmin", true.ToString()));
});
```

## [!] Authorization Attribute Convention

```csharp
// [*] Controller-level authorization
[Route("api/[controller]")]
[ApiController, EdotAuth]
public class EduClassScheduleController : ControllerBase
```

## [!] Authorization Middleware Pipeline

```csharp
app.UseAuthentication();
app.UseAuthorization();
```

## [!] ISecurityContextAccessor

```csharp
// Injected via Autofac
private readonly ISecurityContextAccessor _securityContextAccessor;

// Usage
_securityContextAccessor.Language        // Current language
_securityContextAccessor.SecretData()    // User data
```

## [!] Cookie Authentication (Alternative)

```csharp
.AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, options =>
{
    options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
    options.SlidingExpiration = true;
    options.AccessDeniedPath = "/Forbidden/";
    options.Events.OnValidatePrincipal = SecurityStampValidator.ValidatePrincipalAsync;
});
```

## [!] Security Best Practices

- **Không commit secret keys** vào repository
- JWT key lấy từ appsettings.Development.json, environment variables hoặc secret store
- Connection strings không commit public
- Sử dụng `[EdotAuth]` attribute cho các endpoint yêu cầu xác thực
