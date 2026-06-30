# API Response Standards

## [!] Response Envelope

Mọi API response được bọc trong `ResultModel` qua `ReturnResponseAttribute`:

```json
{
    "success": true,
    "error": "",
    "data": {}
}
```

## [!] Success Response

```csharp
// Controller action
return Ok(result);

// Response format
{
    "success": true,
    "error": "",
    "data": <giá trị trả về>
}
```

## [!] Error Response

```csharp
// With localized message
return NotFound(_localizer["CurriculumFramework_NotFound"].Value);
return StatusCode(500, _localizer["AccTrainingPlan_Error"].Value);
return BadRequest(_localizer["EduClassSchedule_InvalidData"].Value);

// Response format
{
    "success": false,
    "error": "Error message from localization",
    "data": null
}
```

## [!] Pagination Response

```csharp
var resMap = new Pagination<AccTrainingPlanViewVM>(
    res.PageIndex, res.PageSize, res.TotalRecords, result);

return Ok(resMap);

// Response format
{
    "success": true,
    "error": "",
    "data": {
        "pageIndex": 1,
        "pageSize": 10,
        "totalRecords": 100,
        "totalPages": 10,
        "records": [ ... ]
    }
}
```

## [!] Validation Error Response

```csharp
// ModelState invalid
if (!ModelState.IsValid)
    return BadRequest(ModelState);

// Response format (via ApiExceptionFilterAttribute)
{
    "success": false,
    "error": "Field1 is required, Field2 must be between 1 and 100",
    "data": null
}
```

## [!] Created Response

```csharp
// Option 1: Return CreatedAtAction (RESTful)
return CreatedAtAction(nameof(GetById), new { id = entity.Id }, curriculumFrameworkDto);

// Option 2: Return Ok(true) (simpler)
return Ok(true);

// CreatedAtAction response format
{
    "success": true,
    "error": "",
    "data": {
        // created entity
    }
}
```

## [!] NoContent Response

```csharp
// For Update/Delete that don't return data
return NoContent();

// Response: HTTP 204, no body (ReturnResponseAttribute không wrap 204)
```

## [!] Response Codes Summary

| HTTP Status | Situation | Body |
|-------------|-----------|------|
| 200 | Success | `{ success: true, data: {...} }` |
| 201 | Created | `{ success: true, data: {...} }` |
| 204 | No content | No body |
| 400 | Bad request / Validation error | `{ success: false, error: "..." }` |
| 401 | Unauthorized | `{ success: false, error: "..." }` |
| 403 | Forbidden | `{ success: false, error: "..." }` |
| 404 | Not found | `{ success: false, error: "..." }` |
| 500 | Internal server error | `{ success: false, error: "..." }` |

## [!] JSON Serialization

```csharp
// Sử dụng Newtonsoft.Json với CamelCase
var settings = new JsonSerializerSettings
{
    ReferenceLoopHandling = ReferenceLoopHandling.Ignore
};
settings.ContractResolver = new CamelCasePropertyNamesContractResolver();

// Hoặc ở cấp controller:
builder.Services.AddControllers()
    .AddNewtonsoftJson(options =>
    {
        options.SerializerSettings.ReferenceLoopHandling =
            ReferenceLoopHandling.Ignore;
    });
```
