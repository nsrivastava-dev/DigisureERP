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
    'MANAGE_SALES_SALE_ORDER',
    'Sale Order',
    21,                                                  
    '/sales/activities/sale-order/Index',
    'bi-table',
    'Sales',
    5                                                   
),
(
    'MANAGE_SALES_SALE_ORDER_APPROVAL',
    'Sale Order Approval',
    21,                                                 
    '/sales/activities/sale-order-approval/Index',
    'bi-check2-circle',
    'Sales',
    6                                                   
);