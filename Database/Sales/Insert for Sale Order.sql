USE DigisureERP_Meerganj
GO
INSERT INTO [dbo].[Permissions]
(
    PermissionCode,
    PermissionName,
    MenuParentId,
    Url,
    Icon,
    Module,
    OrderIndex
)
VALUES
(
    'MANAGE_SALES_SALE_ORDER',
    'Sale Order Entry',
    21,
    '/sales/activities/sale-order/Index',
    'bi-table',
    'Sales',
    2
);

GO