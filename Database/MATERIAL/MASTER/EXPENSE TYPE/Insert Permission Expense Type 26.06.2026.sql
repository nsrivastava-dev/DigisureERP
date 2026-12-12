USE [ITWorksHBL]
GO
-- SELECT * from Permissions
INSERT INTO [dbo].[Permissions]([PermissionCode], [PermissionName], [MenuParentId], [Url], [Icon], [Module], [OrderIndex])
VALUES('MANAGE_MATERIAL_EXPENSE_TYPE','Expense Type',18,'/Material/Master/ExpenseType/Index','bi-box-seam','Material',12)