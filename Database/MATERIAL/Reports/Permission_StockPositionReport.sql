IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE PermissionCode = 'VIEW_MATERIAL_STOCK_POSITION_REPORT')
BEGIN
    INSERT INTO dbo.Permissions (PermissionCode, PermissionName)
    VALUES ('VIEW_MATERIAL_STOCK_POSITION_REPORT', 'Stock Position Receipt Issue Report');

    DECLARE @id INT = SCOPE_IDENTITY();

    UPDATE dbo.Permissions
    SET MenuParentId = 20,
        Url          = '/Material/Reports/MaterialStockPositionReport',
        Icon         = 'bi-box-seam',
        Module       = 'Material',
        OrderIndex   = 11
    WHERE Id = @id;

    -- Grant view to all roles that already have another Material Reports permission
    INSERT INTO dbo.RolePermissions (RoleId, PermissionId, CanView, CanAdd, CanEdit, CanDelete)
    SELECT DISTINCT rp.RoleId, @id, 1, 0, 0, 0
    FROM dbo.RolePermissions rp
    JOIN dbo.Permissions p ON p.Id = rp.PermissionId
    WHERE p.PermissionCode = 'VIEW_MATERIAL_QUOT_COMPARATIVE';
END
