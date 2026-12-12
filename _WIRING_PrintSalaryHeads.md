# Wiring — Print Salary Heads

The feature files were generated. Finish these one-time registrations:

## 1. Permission seed (Database)
```sql
IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE PermissionCode = N'MANAGE_HRMS_PRINT_SALARY_HEADS')
    INSERT INTO dbo.Permissions (PermissionCode, PermissionName, MenuParentId, Url, Icon, OrderIndex, Module)
    VALUES (N'MANAGE_HRMS_PRINT_SALARY_HEADS', N'Print Salary Heads', NULL, N'printsalaryheads/Index', N'bi-table', 99, N'HRMS');
-- Grant it to the Admin role:
INSERT INTO dbo.RolePermissions (RoleId, PermissionId, CanView, CanAdd, CanEdit, CanDelete)
SELECT r.Id, p.Id, 1, 1, 1, 1 FROM dbo.Roles r, dbo.Permissions p
WHERE r.Name = N'Admin' AND p.PermissionCode = N'MANAGE_HRMS_PRINT_SALARY_HEADS'
  AND NOT EXISTS (SELECT 1 FROM dbo.RolePermissions rp WHERE rp.RoleId = r.Id AND rp.PermissionId = p.Id);
```

## 2. Dependency Injection
- **DigisureERP.Infrastructure/DependencyInjection.cs**
  `services.AddScoped<IPrintSalaryHeadsRepository, PrintSalaryHeadsRepository>();`  *(table-based only)*
- **DigisureERP.Application/DependencyInjection.cs**
  `services.AddScoped<PrintSalaryHeadsService>();`

## 3. Module API client — one-time DI registration
The file `Services/HrmsApiClient.cs` was scaffolded (skipped if it already existed).
If this is the **first** feature in the "HRMS" module, add this line to your UI `Program.cs`:
```csharp
builder.Services.AddHttpClient<DigisureERP.UI.Services.HrmsApiClient>(
    c => c.BaseAddress = new Uri(builder.Configuration["ApiBaseUrl"]!));
```

Blank-page features only generate a Service, API controller, MVC controller and view —
no entity, DTOs or repository.