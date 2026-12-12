USE [ITWorksHBL]
GO
-- SELECT * from Permissions
INSERT INTO [dbo].[Permissions]([PermissionCode], [PermissionName], [MenuParentId], [Url], [Icon], [Module], [OrderIndex])
VALUES('MANAGE_MATERIAL_PARAMETER','Parameter',18,'/Material/Master/Parameter/Index','bi-box-seam','Material',17)