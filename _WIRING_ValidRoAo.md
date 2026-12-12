# Wiring — Valid Release Order/ Allotment Order

The feature files were generated. Finish these one-time registrations:

## 1. Permission seed (Database)
```sql
IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE PermissionCode = N'MANAGE_SALES_VALID_RELEASE_ORDER_ALLOTMENT_ORDER')
    INSERT INTO dbo.Permissions (PermissionCode, PermissionName, MenuParentId, Url, Icon, OrderIndex, Module)
    VALUES (N'MANAGE_SALES_VALID_RELEASE_ORDER_ALLOTMENT_ORDER', N'Valid Release Order/ Allotment Order', NULL, N'validroao/Index', N'bi-table', 99, N'Sales');
-- Grant it to the Admin role:
INSERT INTO dbo.RolePermissions (RoleId, PermissionId, CanView, CanAdd, CanEdit, CanDelete)
SELECT r.Id, p.Id, 1, 1, 1, 1 FROM dbo.Roles r, dbo.Permissions p
WHERE r.Name = N'Admin' AND p.PermissionCode = N'MANAGE_SALES_VALID_RELEASE_ORDER_ALLOTMENT_ORDER'
  AND NOT EXISTS (SELECT 1 FROM dbo.RolePermissions rp WHERE rp.RoleId = r.Id AND rp.PermissionId = p.Id);
```

## 2. Dependency Injection
- **DigisureERP.Infrastructure/DependencyInjection.cs**
  `services.AddScoped<IValidRoAoRepository, ValidRoAoRepository>();`  *(table-based only)*
- **DigisureERP.Application/DependencyInjection.cs**
  `services.AddScoped<ValidRoAoService>();`

## 3. Module API client — one-time DI registration
The file `Services/SalesApiClient.cs` was scaffolded (skipped if it already existed).
If this is the **first** feature in the "Sales" module, add this line to your UI `Program.cs`:
```csharp
builder.Services.AddHttpClient<DigisureERP.UI.Services.SalesApiClient>(
    c => c.BaseAddress = new Uri(builder.Configuration["ApiBaseUrl"]!));
```

Blank-page features only generate a Service, API controller, MVC controller and view —
no entity, DTOs or repository.