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
    'MANAGE_SALES_PAYMENT_RECEIPT',
    'Payment Receipt Entry',
    21,
    '/sales/activities/payment-receipt/Index',
    'bi-table',
    'Sales',
    3
);



