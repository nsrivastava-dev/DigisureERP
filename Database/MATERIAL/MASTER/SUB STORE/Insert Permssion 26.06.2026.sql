
USE [DigisureERP]
GO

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
    'MANAGE_GATE_TRUCKSLIP',
    'Truck Slip',
    29,
    '/Gate/Activities/TruckSlip/Index',
    'bi-table',
    'Gate',
    101
);
