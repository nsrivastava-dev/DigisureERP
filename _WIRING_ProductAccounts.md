# Wiring — Product Accounts

The feature files were generated. Finish these one-time registrations:

## 1. Permission seed (Database)
```sql
IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE PermissionCode = N'MANAGE_SALES_PRODUCT_ACCOUNTS')
    INSERT INTO dbo.Permissions (PermissionCode, PermissionName, MenuParentId, Url, Icon, OrderIndex, Module)
    VALUES (N'MANAGE_SALES_PRODUCT_ACCOUNTS', N'Product Accounts', NULL, N'productaccounts/Index', N'bi-table', 99, N'Sales');
-- Grant it to the Admin role:
INSERT INTO dbo.RolePermissions (RoleId, PermissionId, CanView, CanAdd, CanEdit, CanDelete)
SELECT r.Id, p.Id, 1, 1, 1, 1 FROM dbo.Roles r, dbo.Permissions p
WHERE r.Name = N'Admin' AND p.PermissionCode = N'MANAGE_SALES_PRODUCT_ACCOUNTS'
  AND NOT EXISTS (SELECT 1 FROM dbo.RolePermissions rp WHERE rp.RoleId = r.Id AND rp.PermissionId = p.Id);
```

## 2. Dependency Injection
- **DigisureERP.Infrastructure/DependencyInjection.cs**
  `services.AddScoped<IProductAccountsRepository, ProductAccountsRepository>();`  *(table-based only)*
- **DigisureERP.Application/DependencyInjection.cs**
  `services.AddScoped<ProductAccountsService>();`

## 3. Module API client — one-time DI registration
The file `Services/SalesApiClient.cs` was scaffolded (skipped if it already existed).
If this is the **first** feature in the "Sales" module, add this line to your UI `Program.cs`:
```csharp
builder.Services.AddHttpClient<DigisureERP.UI.Services.SalesApiClient>(
    c => c.BaseAddress = new Uri(builder.Configuration["ApiBaseUrl"]!));
```

Blank-page features only generate a Service, API controller, MVC controller and view —
no entity, DTOs or repository.