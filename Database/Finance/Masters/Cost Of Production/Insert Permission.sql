USE [DigisureERP]
GO

INSERT INTO [dbo].[Permissions]([PermissionCode], [PermissionName], [MenuParentId], [Url], [Icon], [Module], [OrderIndex])
VALUES('MANAGE_FINANCE_COST_OF_PRODUCTION','Cost of Production',14,'/Finance/Master/CostOfProduction/Index','bi-gear','Finance',13)
GO
