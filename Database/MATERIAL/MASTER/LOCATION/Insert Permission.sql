USE [ITWorksHBL]
GO
-- SELECT * from Permissions
INSERT INTO [dbo].[Permissions]([PermissionCode], [PermissionName], [MenuParentId], [Url], [Icon], [Module], [OrderIndex])
VALUES('MANAGE_MATERIAL_LOCATION','Location',18,'/Material/Master/Location/Index','bi-box-seam','Material',14)