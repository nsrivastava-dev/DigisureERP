USE DigisureERP
GO

INSERT INTO [dbo].[Permissions]([PermissionCode], [PermissionName], [MenuParentId], [Url], [Icon], [Module], [OrderIndex])
VALUES('MANAGE_FINANCE_ACCOUNT_TYPE','Account Type',14,'/Finance/Master/AccountType/Index','bi-tags','Finance',12)
GO
