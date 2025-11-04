USE [PaymentProvidersDB]
GO
INSERT [p365].[Account] ([Name], [MerchantCode], [SecurityCode], [SubmitURL], [CreatedBy], [CreatedDate], [UpdatedBy], [UpdatedDate]) VALUES (N'Pay365Account01', N'6699011', N's$kYhbv76vb', N'http://api.365secure.biz/MerchantTransfer', NULL, NULL, NULL, NULL)
GO
INSERT [p365].[Account] ([Name], [MerchantCode], [SecurityCode], [SubmitURL], [CreatedBy], [CreatedDate], [UpdatedBy], [UpdatedDate]) VALUES (N'Pay365Account02', N'6699011', N's$kYhbv76vb', N'http://api.365secure.biz/MerchantTransfer', NULL, NULL, NULL, NULL)
GO
INSERT [p365].[Bank] ([Code], [Name], [MapCode]) VALUES (N'ABC', N'ABC', N'ABC')
GO
INSERT [p365].[Bank] ([Code], [Name], [MapCode]) VALUES (N'BAY', N'BAY', N'BAY')
GO
INSERT [p365].[Bank] ([Code], [Name], [MapCode]) VALUES (N'BCOM', N'BCOM', N'BCOM')
GO
INSERT [p365].[Bank] ([Code], [Name], [MapCode]) VALUES (N'BOA', N'BOA', N'BOA')
GO
INSERT [p365].[Bank] ([Code], [Name], [MapCode]) VALUES (N'BOC', N'BOC', N'BOC')
GO
INSERT [p365].[Bank] ([Code], [Name], [MapCode]) VALUES (N'BOSH', N'BOSH', N'BOSH')
GO
INSERT [p365].[Bank] ([Code], [Name], [MapCode]) VALUES (N'CCB', N'CCB', N'CCB')
GO
INSERT [p365].[Bank] ([Code], [Name], [MapCode]) VALUES (N'CEB', N'CEB', N'CEB')
GO
INSERT [p365].[Bank] ([Code], [Name], [MapCode]) VALUES (N'CIB', N'CIB', N'CIB')
GO
INSERT [p365].[Bank] ([Code], [Name], [MapCode]) VALUES (N'CITIC', N'CITIC', N'CITIC')
GO
INSERT [p365].[Bank] ([Code], [Name], [MapCode]) VALUES (N'CMB', N'CMB', N'CMB')
GO
INSERT [p365].[Bank] ([Code], [Name], [MapCode]) VALUES (N'CMBC', N'CMBC', N'CMBC')
GO
INSERT [p365].[Bank] ([Code], [Name], [MapCode]) VALUES (N'CPSRB', N'CPSRB', N'CPSRB')
GO
INSERT [p365].[Bank] ([Code], [Name], [MapCode]) VALUES (N'GDB', N'GDB', N'GDB')
GO
INSERT [p365].[Bank] ([Code], [Name], [MapCode]) VALUES (N'HKBEA', N'HKBEA', N'HKBEA')
GO
INSERT [p365].[Bank] ([Code], [Name], [MapCode]) VALUES (N'HSBC', N'HSBC', N'HSBC')
GO
INSERT [p365].[Bank] ([Code], [Name], [MapCode]) VALUES (N'HXB', N'HXB', N'HXB')
GO
INSERT [p365].[Bank] ([Code], [Name], [MapCode]) VALUES (N'ICBC', N'ICBC', N'ICBC')
GO
INSERT [p365].[Bank] ([Code], [Name], [MapCode]) VALUES (N'JCB', N'JCB', N'JCB')
GO
INSERT [p365].[Bank] ([Code], [Name], [MapCode]) VALUES (N'KTB', N'KTB', N'KTB')
GO
INSERT [p365].[Bank] ([Code], [Name], [MapCode]) VALUES (N'MASTER', N'MASTER', N'MASTER')
GO
INSERT [p365].[Bank] ([Code], [Name], [MapCode]) VALUES (N'PAB', N'PAB', N'PAB')
GO
INSERT [p365].[Bank] ([Code], [Name], [MapCode]) VALUES (N'PSBC', N'PSBC', N'PSBC')
GO
INSERT [p365].[Bank] ([Code], [Name], [MapCode]) VALUES (N'SCB', N'SCB', N'SCB')
GO
INSERT [p365].[Bank] ([Code], [Name], [MapCode]) VALUES (N'SDB', N'SDB', N'SDB')
GO
INSERT [p365].[Bank] ([Code], [Name], [MapCode]) VALUES (N'SPD', N'SPD', N'SPD')
GO
INSERT [p365].[Bank] ([Code], [Name], [MapCode]) VALUES (N'SRCB', N'SRCB', N'SRCB')
GO
INSERT [p365].[Bank] ([Code], [Name], [MapCode]) VALUES (N'VISA', N'VISA', N'VISA')
GO
INSERT [p365].[Currency] ([Code], [Name], [MapCode]) VALUES (N'CNY', N'CNY', N'CNY')
GO
INSERT [p365].[Status] ([Code], [Description]) VALUES (N' ', NULL)
GO
INSERT [p365].[Status] ([Code], [Description]) VALUES (N'000', N'success')
GO
INSERT [p365].[Status] ([Code], [Description]) VALUES (N'001', N'fail')
GO
INSERT [p365].[Status] ([Code], [Description]) VALUES (N'002', N'UnknownError')
GO
INSERT [p365].[Status] ([Code], [Description]) VALUES (N'003', N'InsufficientBalance')
GO
INSERT [p365].[Status] ([Code], [Description]) VALUES (N'004', N'Timeout')
GO
INSERT [p365].[Status] ([Code], [Description]) VALUES (N'005', N'Invalid')
GO
INSERT [p365].[Status] ([Code], [Description]) VALUES (N'006', N'Approved')
GO
INSERT [p365].[Status] ([Code], [Description]) VALUES (N'007', N'Rejected')
GO
INSERT [p365].[Status] ([Code], [Description]) VALUES (N'008', N'Canceled')
GO
INSERT [p365].[Status] ([Code], [Description]) VALUES (N'009', N'Pending')
GO
INSERT [p365].[Status] ([Code], [Description]) VALUES (N'010', N'Lost')
GO
INSERT [p365].[Status] ([Code], [Description]) VALUES (N'create', N'create')
GO
