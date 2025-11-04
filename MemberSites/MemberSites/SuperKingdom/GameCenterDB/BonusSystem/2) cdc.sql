USE GameCenterDB
GO
EXEC sys.sp_cdc_enable_db
GO

USE GameCenterDB
GO
EXEC sys.sp_cdc_enable_table
@source_schema = N'bonus',
@source_name   = N'MemberBonus',
@role_name     = NULL,
@supports_net_changes = 1

GO

USE GameCenterDB

GO

------EXEC sp_changedbowner 'sa'

USE GameCenterDB
GO
EXEC sys.sp_cdc_enable_table
@source_schema = N'bonus',
@source_name   = N'MemberBonus',
@role_name     = N'BonusRole',
@supports_net_changes = 1
GO
