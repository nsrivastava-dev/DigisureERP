INSERT INTO [dbo].[Permissions]
(
    [PermissionCode],
    [PermissionName],
    [MenuParentId],
    [Url],
    [Icon],
    [Module],
    [OrderIndex]
)
VALUES
(
    'MANAGE_SALES_SALE_ADVICE_APPROVAL',
    'Sale Advice Approval',
    21,                                                  -- same parent (Sales > Activities)
    '/sales/activities/sale-advice-approval/Index',
    'bi-check2-circle',
    'Sales',
    4                                                    -- OrderIndex: Sale Advice ke baad
);