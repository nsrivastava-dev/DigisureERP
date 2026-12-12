USE DigisureERP
GO

INSERT INTO [dbo].[Permissions]([PermissionCode], [PermissionName], [MenuParentId], [Url], [Icon], [Module], [OrderIndex])
VALUES('MANAGE_PASSWORD_RESET_REQUEST','Password Reset Requests',2,'/Users/PasswordResetRequestIndex','bi-person-gear','System',7)