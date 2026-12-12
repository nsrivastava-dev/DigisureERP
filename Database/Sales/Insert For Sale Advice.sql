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
    'MANAGE_SALES_SALE_ADVICE',
    'Sale Advice Entry',
    21,
    '/sales/activities/sale-advice/Index',
    'bi-table',
    'Sales',
    1
);

