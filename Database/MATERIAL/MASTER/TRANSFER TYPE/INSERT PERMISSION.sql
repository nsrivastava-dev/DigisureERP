USE [ITWorksHBL]
GO
-- SELECT * from Permissions
INSERT INTO [dbo].[Permissions]([PermissionCode], [PermissionName], [MenuParentId], [Url], [Icon], [Module], [OrderIndex])
VALUES('MANAGE_MATERIAL_TRANSFER_TYPE','Transfer Type',18,'/Material/Master/TransferType/Index','bi-box-seam','Material',19)