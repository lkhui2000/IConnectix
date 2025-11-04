USE [GameCenterDB]
GO
SET IDENTITY_INSERT [dbo].[SitePaymentAccountOption] ON 

GO
INSERT [dbo].[SitePaymentAccountOption] ([ID], [Name], [SiteName], [PaymentAccountID], [PaymentTypeCode], [CurrencyCode], [AmountMin], [AmountMax], [Active], [IsDefault], [Remark], [CreatedDate], [CreatedBy], [UpdatedDate], [UpdatedBy]) VALUES (1, N'General Default 1 ~ 1k', N'Development', 1, N'FundIn', NULL, 1.0000, 1000.0000, 1, 1, NULL, CAST(0x0000A48B00000000 AS DateTime), NULL, CAST(0x0000A492011AF726 AS DateTime), N'Admin')
GO
INSERT [dbo].[SitePaymentAccountOption] ([ID], [Name], [SiteName], [PaymentAccountID], [PaymentTypeCode], [CurrencyCode], [AmountMin], [AmountMax], [Active], [IsDefault], [Remark], [CreatedDate], [CreatedBy], [UpdatedDate], [UpdatedBy]) VALUES (4, N'General Default 1k~5k', N'Development', 1, N'FundIn', NULL, 1000.0000, 5000.0000, 1, 1, NULL, CAST(0x0000A48B00000000 AS DateTime), NULL, CAST(0x0000A49400DB3B7A AS DateTime), N'Admin')
GO
INSERT [dbo].[SitePaymentAccountOption] ([ID], [Name], [SiteName], [PaymentAccountID], [PaymentTypeCode], [CurrencyCode], [AmountMin], [AmountMax], [Active], [IsDefault], [Remark], [CreatedDate], [CreatedBy], [UpdatedDate], [UpdatedBy]) VALUES (10, N'VIP Default 5k~10k', N'Development', 1002, N'FundOut', N'CNY', 5000.0000, 10000.0000, 1, 0, NULL, CAST(0x0000A492011AB437 AS DateTime), N'Admin', CAST(0x0000A495005B3813 AS DateTime), N'Admin')
GO
SET IDENTITY_INSERT [dbo].[SitePaymentAccountOption] OFF
GO
