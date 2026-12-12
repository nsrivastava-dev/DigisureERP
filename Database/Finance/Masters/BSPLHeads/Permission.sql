USE [DigisureERP]
GO
INSERT INTO [dbo].[Permissions]([PermissionCode], [PermissionName], [MenuParentId], [Url], [Icon], [Module], [OrderIndex])
VALUES('MANAGE_FINANCE_BSPL_HEADS','BSPL Heads',14,'/Finance/Master/BsplHeads/Index','bi-file-earmark-spreadsheet','Finance',11)
GO
