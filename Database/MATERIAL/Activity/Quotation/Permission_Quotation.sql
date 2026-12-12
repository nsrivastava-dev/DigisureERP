IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE PermissionCode = 'MANAGE_MATERIAL_QUOTATION')
BEGIN
    INSERT INTO dbo.Permissions (PermissionCode, PermissionName)
    VALUES ('MANAGE_MATERIAL_QUOTATION', 'Quotation Entry');

    DECLARE @id INT = SCOPE_IDENTITY();

    UPDATE dbo.Permissions
    SET MenuParentId = 17,
        Url          = '/Material/Activity/Quotation',
        Icon         = 'bi-file-earmark-text',
        Module       = 'Material',
        OrderIndex   = 5
    WHERE Id = @id;

    INSERT INTO dbo.RolePermissions (RoleId, PermissionId, CanView, CanAdd, CanEdit, CanDelete)
    SELECT DISTINCT rp.RoleId, @id, 1, 1, 1, 1
    FROM dbo.RolePermissions rp
    JOIN dbo.Permissions p ON p.Id = rp.PermissionId
    WHERE p.PermissionCode = 'MANAGE_MATERIAL_ENQUIRY';
END
