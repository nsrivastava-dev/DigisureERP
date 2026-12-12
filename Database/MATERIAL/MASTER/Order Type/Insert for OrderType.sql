INSERT INTO Permissions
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
    'MANAGE_MATERIAL_ORDER_TYPE',
    'Order Type',
    18,
    '/material/master/OrderType/Index',
    'bi-table',
    'Material',
    99
);

Update Permissions Set Url='/material/master/ordertype/Index' Where Id=211



Select * from Permissions