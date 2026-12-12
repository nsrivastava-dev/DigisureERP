USE [ITWorksHBL]
GO
-- SELECT * from Permissions
INSERT INTO [dbo].[Permissions]([PermissionCode], [PermissionName], [MenuParentId], [Url], [Icon], [Module], [OrderIndex])
VALUES('MANAGE_MATERIAL_BUDGET_HEAD','Budget Head',18,'/Material/Master/BudgetHead/Index','bi-box-seam','Material',16)