-- Permission: Quotation Comparative Report
-- Run once on each environment database (DigisureERP_Meerganj, etc.)
-- Idempotent – safe to re-run; skips insert if permission already exists.

IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE PermissionCode = 'VIEW_MATERIAL_QUOT_COMPARATIVE')
BEGIN
    INSERT INTO dbo.Permissions (PermissionCode, PermissionName)
    VALUES ('VIEW_MATERIAL_QUOT_COMPARATIVE', 'Quotation Comparative Report');

    DECLARE @id INT = SCOPE_IDENTITY();

    UPDATE dbo.Permissions
    SET MenuParentId = 20,
        Url          = '/Material/Reports/MaterialQuotationComparativeReport',
        Icon         = 'bi-file-earmark-bar-graph',
        Module       = 'Material',
        OrderIndex   = 10
    WHERE Id = @id;

    -- Grant the same roles that already have Quotation Entry access
    INSERT INTO dbo.RolePermissions (RoleId, PermissionId, CanView, CanAdd, CanEdit, CanDelete)
    SELECT DISTINCT rp.RoleId, @id, 1, 0, 0, 0
    FROM dbo.RolePermissions rp
    JOIN dbo.Permissions p ON p.Id = rp.PermissionId
    WHERE p.PermissionCode = 'MANAGE_MATERIAL_QUOTATION';
END
