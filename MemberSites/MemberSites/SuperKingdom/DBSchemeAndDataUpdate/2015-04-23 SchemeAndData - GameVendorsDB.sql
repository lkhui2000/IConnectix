USE [GameVendorsDB]
GO
ALTER TABLE [ibc].[Transfer] DROP CONSTRAINT [FK_Transfer_TransferStatus]
GO
ALTER TABLE [ibc].[Transfer] DROP CONSTRAINT [FK_Transfer_TransferDirection]
GO
ALTER TABLE [ibc].[Transfer] DROP CONSTRAINT [FK_Transfer_Member]
GO
ALTER TABLE [ibc].[Transfer] DROP CONSTRAINT [FK_Transfer_ErrorCode]
GO
ALTER TABLE [ibc].[Member] DROP CONSTRAINT [FK_Member_OddsType]
GO
ALTER TABLE [ibc].[Member] DROP CONSTRAINT [FK_Member_Currency]
GO
ALTER TABLE [ibc].[Member] DROP CONSTRAINT [FK_Member_Account1]
GO
ALTER TABLE [ibc].[CheckBalance] DROP CONSTRAINT [FK_CheckBalance_Member]
GO
ALTER TABLE [ibc].[CheckBalance] DROP CONSTRAINT [FK_CheckBalance_ErrorCode]
GO
ALTER TABLE [ibc].[CheckBalance] DROP CONSTRAINT [FK_CheckBalance_Currency]
GO
ALTER TABLE [ibc].[BetHistoryBetVirtualSportDetails] DROP CONSTRAINT [FK_BetHistoryBetVirtualSportDetails_Member]
GO
ALTER TABLE [ibc].[BetHistoryBetVirtualSportDetails] DROP CONSTRAINT [FK_BetHistoryBetVirtualSportDetails_Currency]
GO
ALTER TABLE [ibc].[BetHistoryBetVirtualSportDetails] DROP CONSTRAINT [FK_BetHistoryBetVirtualSportDetails_Account]
GO
ALTER TABLE [ibc].[BetHistoryBetNumberDetails] DROP CONSTRAINT [FK_BetHistoryBetNumberDetails_Member]
GO
ALTER TABLE [ibc].[BetHistoryBetNumberDetails] DROP CONSTRAINT [FK_BetHistoryBetNumberDetails_Currency]
GO
ALTER TABLE [ibc].[BetHistoryBetNumberDetails] DROP CONSTRAINT [FK_BetHistoryBetNumberDetails_Account]
GO
ALTER TABLE [ibc].[BetHistoryBetLiveCasinoDetails] DROP CONSTRAINT [FK_BetHistoryBetLiveCasinoDetails_Member]
GO
ALTER TABLE [ibc].[BetHistoryBetLiveCasinoDetails] DROP CONSTRAINT [FK_BetHistoryBetLiveCasinoDetails_Currency]
GO
ALTER TABLE [ibc].[BetHistoryBetLiveCasinoDetails] DROP CONSTRAINT [FK_BetHistoryBetLiveCasinoDetails_Account]
GO
ALTER TABLE [ibc].[BetHistoryBetHorseDetails] DROP CONSTRAINT [FK_BetHistoryBetHorseDetails_Member]
GO
ALTER TABLE [ibc].[BetHistoryBetHorseDetails] DROP CONSTRAINT [FK_BetHistoryBetHorseDetails_Currency]
GO
ALTER TABLE [ibc].[BetHistoryBetHorseDetails] DROP CONSTRAINT [FK_BetHistoryBetHorseDetails_Account]
GO
ALTER TABLE [ibc].[BetHistoryBetDetails] DROP CONSTRAINT [FK_BetHistoryBetDetails_Member]
GO
ALTER TABLE [ibc].[BetHistoryBetDetails] DROP CONSTRAINT [FK_BetHistoryBetDetails_Currency]
GO
ALTER TABLE [ibc].[BetHistoryBetDetails] DROP CONSTRAINT [FK_BetHistoryBetDetails_Account]
GO
ALTER TABLE [ibc].[APICall] DROP CONSTRAINT [FK_APICall_Member]
GO
ALTER TABLE [ibc].[APICall] DROP CONSTRAINT [FK_APICall_ErrorCode]
GO
ALTER TABLE [dum].[Transfer] DROP CONSTRAINT [FK_Transfer_Status]
GO
ALTER TABLE [dum].[Transfer] DROP CONSTRAINT [FK_Transfer_Member1]
GO
ALTER TABLE [dum].[Transfer] DROP CONSTRAINT [FK_Transfer_Direction]
GO
ALTER TABLE [dum].[Member] DROP CONSTRAINT [FK_Member_Site]
GO
ALTER TABLE [dum].[Member] DROP CONSTRAINT [FK_Member_Account]
GO
ALTER TABLE [dum].[Balance] DROP CONSTRAINT [FK_Balance_Status]
GO
ALTER TABLE [dum].[Balance] DROP CONSTRAINT [FK_Balance_Member1]
GO
/****** Object:  Index [IX_Account]    Script Date: 23/4/2015 5:55:15 PM ******/
DROP INDEX [IX_Account] ON [ibc].[Account]
GO
/****** Object:  Table [ibc].[TransferStatus]    Script Date: 23/4/2015 5:55:15 PM ******/
DROP TABLE [ibc].[TransferStatus]
GO
/****** Object:  Table [ibc].[TransferDirection]    Script Date: 23/4/2015 5:55:15 PM ******/
DROP TABLE [ibc].[TransferDirection]
GO
/****** Object:  Table [ibc].[Transfer]    Script Date: 23/4/2015 5:55:15 PM ******/
DROP TABLE [ibc].[Transfer]
GO
/****** Object:  Table [ibc].[TraceLog]    Script Date: 23/4/2015 5:55:15 PM ******/
DROP TABLE [ibc].[TraceLog]
GO
/****** Object:  Table [ibc].[OddsType]    Script Date: 23/4/2015 5:55:15 PM ******/
DROP TABLE [ibc].[OddsType]
GO
/****** Object:  Table [ibc].[Member]    Script Date: 23/4/2015 5:55:15 PM ******/
DROP TABLE [ibc].[Member]
GO
/****** Object:  Table [ibc].[ExceptionLog]    Script Date: 23/4/2015 5:55:15 PM ******/
DROP TABLE [ibc].[ExceptionLog]
GO
/****** Object:  Table [ibc].[ErrorLog]    Script Date: 23/4/2015 5:55:15 PM ******/
DROP TABLE [ibc].[ErrorLog]
GO
/****** Object:  Table [ibc].[ErrorCode]    Script Date: 23/4/2015 5:55:15 PM ******/
DROP TABLE [ibc].[ErrorCode]
GO
/****** Object:  Table [ibc].[Currency]    Script Date: 23/4/2015 5:55:15 PM ******/
DROP TABLE [ibc].[Currency]
GO
/****** Object:  Table [ibc].[CheckBalance]    Script Date: 23/4/2015 5:55:15 PM ******/
DROP TABLE [ibc].[CheckBalance]
GO
/****** Object:  Table [ibc].[BetHistoryBetVirtualSportDetails]    Script Date: 23/4/2015 5:55:15 PM ******/
DROP TABLE [ibc].[BetHistoryBetVirtualSportDetails]
GO
/****** Object:  Table [ibc].[BetHistoryBetNumberDetails]    Script Date: 23/4/2015 5:55:15 PM ******/
DROP TABLE [ibc].[BetHistoryBetNumberDetails]
GO
/****** Object:  Table [ibc].[BetHistoryBetLiveCasinoDetails]    Script Date: 23/4/2015 5:55:15 PM ******/
DROP TABLE [ibc].[BetHistoryBetLiveCasinoDetails]
GO
/****** Object:  Table [ibc].[BetHistoryBetHorseDetails]    Script Date: 23/4/2015 5:55:15 PM ******/
DROP TABLE [ibc].[BetHistoryBetHorseDetails]
GO
/****** Object:  Table [ibc].[BetHistoryBetDetails]    Script Date: 23/4/2015 5:55:15 PM ******/
DROP TABLE [ibc].[BetHistoryBetDetails]
GO
/****** Object:  Table [ibc].[APIUrl]    Script Date: 23/4/2015 5:55:15 PM ******/
DROP TABLE [ibc].[APIUrl]
GO
/****** Object:  Table [ibc].[APICall]    Script Date: 23/4/2015 5:55:15 PM ******/
DROP TABLE [ibc].[APICall]
GO
/****** Object:  Table [ibc].[Account]    Script Date: 23/4/2015 5:55:15 PM ******/
DROP TABLE [ibc].[Account]
GO
/****** Object:  Table [dum].[Transfer]    Script Date: 23/4/2015 5:55:15 PM ******/
DROP TABLE [dum].[Transfer]
GO
/****** Object:  Table [dum].[Status]    Script Date: 23/4/2015 5:55:15 PM ******/
DROP TABLE [dum].[Status]
GO
/****** Object:  Table [dum].[Site]    Script Date: 23/4/2015 5:55:15 PM ******/
DROP TABLE [dum].[Site]
GO
/****** Object:  Table [dum].[Member]    Script Date: 23/4/2015 5:55:15 PM ******/
DROP TABLE [dum].[Member]
GO
/****** Object:  Table [dum].[Direction]    Script Date: 23/4/2015 5:55:15 PM ******/
DROP TABLE [dum].[Direction]
GO
/****** Object:  Table [dum].[Balance]    Script Date: 23/4/2015 5:55:15 PM ******/
DROP TABLE [dum].[Balance]
GO
/****** Object:  Table [dum].[Account]    Script Date: 23/4/2015 5:55:15 PM ******/
DROP TABLE [dum].[Account]
GO
/****** Object:  Schema [ibc]    Script Date: 23/4/2015 5:55:15 PM ******/
DROP SCHEMA [ibc]
GO
/****** Object:  Schema [dum]    Script Date: 23/4/2015 5:55:15 PM ******/
DROP SCHEMA [dum]
GO
/****** Object:  Schema [dum]    Script Date: 23/4/2015 5:55:15 PM ******/
CREATE SCHEMA [dum]
GO
/****** Object:  Schema [ibc]    Script Date: 23/4/2015 5:55:15 PM ******/
CREATE SCHEMA [ibc]
GO
/****** Object:  Table [dum].[Account]    Script Date: 23/4/2015 5:55:15 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dum].[Account](
	[Name] [nvarchar](50) NOT NULL,
	[CreatedBy] [nvarchar](50) NULL,
	[CreatedDate] [datetime] NULL,
	[UpdatedBy] [nvarchar](50) NULL,
	[UpdatedDate] [datetime] NULL,
 CONSTRAINT [PK_Account] PRIMARY KEY CLUSTERED 
(
	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [dum].[Balance]    Script Date: 23/4/2015 5:55:15 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dum].[Balance](
	[ID] [bigint] IDENTITY(1,1) NOT NULL,
	[AccountName] [nvarchar](50) NOT NULL,
	[SiteName] [nvarchar](50) NOT NULL,
	[MemberCode] [nvarchar](50) NOT NULL,
	[StatusCode] [nvarchar](50) NULL,
	[RefID] [bigint] NULL,
	[CurrencyCode] [nvarchar](3) NULL,
	[Amount] [money] NULL,
	[CreatedDate] [datetime] NULL,
	[CreatedBy] [nvarchar](50) NULL,
	[UpdateDate] [datetime] NULL,
	[UpdateBy] [nvarchar](50) NULL,
 CONSTRAINT [PK_Balance_1] PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [dum].[Direction]    Script Date: 23/4/2015 5:55:15 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dum].[Direction](
	[Type] [nvarchar](50) NOT NULL,
 CONSTRAINT [PK_Direction] PRIMARY KEY CLUSTERED 
(
	[Type] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [dum].[Member]    Script Date: 23/4/2015 5:55:15 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dum].[Member](
	[AccountName] [nvarchar](50) NOT NULL,
	[SiteName] [nvarchar](50) NOT NULL,
	[MemberCode] [nvarchar](50) NOT NULL,
	[UserName] [nvarchar](100) NULL,
	[CurrencyCode] [nvarchar](3) NULL,
	[CreatedDate] [datetime] NULL,
	[CreatedBy] [nvarchar](50) NULL,
	[UpdatedDate] [datetime] NULL,
	[UpdatedBy] [nvarchar](50) NULL,
 CONSTRAINT [PK_Member] PRIMARY KEY CLUSTERED 
(
	[AccountName] ASC,
	[SiteName] ASC,
	[MemberCode] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [dum].[Site]    Script Date: 23/4/2015 5:55:15 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dum].[Site](
	[Name] [nvarchar](50) NOT NULL,
 CONSTRAINT [PK_Site] PRIMARY KEY CLUSTERED 
(
	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [dum].[Status]    Script Date: 23/4/2015 5:55:15 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dum].[Status](
	[Code] [nvarchar](50) NOT NULL,
 CONSTRAINT [PK_TransferStatus] PRIMARY KEY CLUSTERED 
(
	[Code] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [dum].[Transfer]    Script Date: 23/4/2015 5:55:15 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dum].[Transfer](
	[ID] [bigint] IDENTITY(1,1) NOT NULL,
	[AccountName] [nvarchar](50) NULL,
	[SiteName] [nvarchar](50) NULL,
	[MemberCode] [nvarchar](50) NULL,
	[CurrencyCode] [nvarchar](3) NULL,
	[Amount] [money] NULL,
	[StatusCode] [nvarchar](50) NULL,
	[DirectionType] [nvarchar](50) NULL,
	[RefID] [bigint] NULL,
	[CreatedDate] [datetime] NULL,
	[CreatedBy] [nvarchar](50) NULL,
	[UpdatedDate] [datetime] NULL,
	[UpdatedBy] [nvarchar](50) NULL,
 CONSTRAINT [PK_Transfer] PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [ibc].[Account]    Script Date: 23/4/2015 5:55:15 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [ibc].[Account](
	[AccountID] [nvarchar](50) NOT NULL,
	[AccountName] [nvarchar](50) NOT NULL,
	[SecretKey] [nvarchar](50) NULL,
	[VersionKey] [bigint] NULL,
 CONSTRAINT [PK_Account_1] PRIMARY KEY CLUSTERED 
(
	[AccountID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [ibc].[APICall]    Script Date: 23/4/2015 5:55:15 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [ibc].[APICall](
	[CallID] [bigint] IDENTITY(1,1) NOT NULL,
	[MethodCalled] [nvarchar](50) NOT NULL,
	[VendorMemberID] [nvarchar](50) NULL,
	[MessageSent] [nvarchar](max) NULL,
	[MessageReceived] [nvarchar](max) NULL,
	[ErrorCodeID] [int] NULL,
	[CreatedDate] [datetime] NULL,
	[UpdatedDate] [datetime] NULL,
 CONSTRAINT [PK_APICall] PRIMARY KEY CLUSTERED 
(
	[CallID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

GO
/****** Object:  Table [ibc].[APIUrl]    Script Date: 23/4/2015 5:55:15 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [ibc].[APIUrl](
	[Code] [nvarchar](20) NOT NULL,
	[Url] [nvarchar](200) NOT NULL,
 CONSTRAINT [PK_APIUrl] PRIMARY KEY CLUSTERED 
(
	[Code] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [ibc].[BetHistoryBetDetails]    Script Date: 23/4/2015 5:55:15 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [ibc].[BetHistoryBetDetails](
	[ID] [bigint] IDENTITY(1,1) NOT NULL,
	[AccountName] [nvarchar](50) NOT NULL,
	[JObject] [nvarchar](max) NOT NULL,
	[CreatedDate] [datetime] NOT NULL,
	[trans_id] [bigint] NOT NULL,
	[vender_member_id] [nvarchar](50) NULL,
	[transaction_time] [datetime] NULL,
	[ticket_status] [nvarchar](50) NULL,
	[winlost_amount] [decimal](12, 2) NULL,
	[after_amount] [decimal](12, 2) NULL,
	[currency] [int] NULL,
	[winlost_datetime] [datetime] NULL,
	[version_key] [bigint] NULL,
 CONSTRAINT [PK_BetHistoryBetDetails] PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

GO
/****** Object:  Table [ibc].[BetHistoryBetHorseDetails]    Script Date: 23/4/2015 5:55:15 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [ibc].[BetHistoryBetHorseDetails](
	[ID] [bigint] IDENTITY(1,1) NOT NULL,
	[AccountName] [nvarchar](50) NOT NULL,
	[JObject] [nvarchar](max) NOT NULL,
	[CreatedDate] [datetime] NOT NULL,
	[trans_id] [bigint] NOT NULL,
	[vender_member_id] [nvarchar](50) NULL,
	[transaction_time] [datetime] NULL,
	[ticket_status] [nvarchar](50) NULL,
	[winlost_amount] [decimal](12, 2) NULL,
	[after_amount] [decimal](12, 2) NULL,
	[currency] [int] NULL,
	[winlost_datetime] [datetime] NULL,
	[version_key] [bigint] NULL,
 CONSTRAINT [PK_BetHistoryBetHorseDetails] PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

GO
/****** Object:  Table [ibc].[BetHistoryBetLiveCasinoDetails]    Script Date: 23/4/2015 5:55:15 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [ibc].[BetHistoryBetLiveCasinoDetails](
	[ID] [bigint] IDENTITY(1,1) NOT NULL,
	[AccountName] [nvarchar](50) NOT NULL,
	[JObject] [nvarchar](max) NOT NULL,
	[CreatedDate] [datetime] NOT NULL,
	[trans_id] [bigint] NOT NULL,
	[vender_member_id] [nvarchar](50) NULL,
	[transaction_time] [datetime] NULL,
	[ticket_status] [nvarchar](50) NULL,
	[winlost_amount] [decimal](12, 2) NULL,
	[after_amount] [decimal](12, 2) NULL,
	[currency] [int] NULL,
	[winlost_datetime] [datetime] NULL,
	[version_key] [bigint] NULL,
 CONSTRAINT [PK_BetHistoryBetLiveCasinoDetails] PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

GO
/****** Object:  Table [ibc].[BetHistoryBetNumberDetails]    Script Date: 23/4/2015 5:55:15 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [ibc].[BetHistoryBetNumberDetails](
	[ID] [bigint] IDENTITY(1,1) NOT NULL,
	[AccountName] [nvarchar](50) NOT NULL,
	[JObject] [nvarchar](max) NOT NULL,
	[CreatedDate] [datetime] NOT NULL,
	[trans_id] [bigint] NOT NULL,
	[vender_member_id] [nvarchar](50) NULL,
	[transaction_time] [datetime] NULL,
	[ticket_status] [nvarchar](50) NULL,
	[winlost_amount] [decimal](12, 2) NULL,
	[after_amount] [decimal](12, 2) NULL,
	[currency] [int] NULL,
	[winlost_datetime] [datetime] NULL,
	[version_key] [bigint] NULL,
 CONSTRAINT [PK_BetHistoryBetNumberDetails] PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

GO
/****** Object:  Table [ibc].[BetHistoryBetVirtualSportDetails]    Script Date: 23/4/2015 5:55:15 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [ibc].[BetHistoryBetVirtualSportDetails](
	[ID] [bigint] IDENTITY(1,1) NOT NULL,
	[AccountName] [nvarchar](50) NOT NULL,
	[JObject] [nvarchar](max) NOT NULL,
	[CreatedDate] [datetime] NOT NULL,
	[trans_id] [bigint] NOT NULL,
	[vender_member_id] [nvarchar](50) NULL,
	[transaction_time] [datetime] NULL,
	[ticket_status] [nvarchar](50) NULL,
	[winlost_amount] [decimal](12, 2) NULL,
	[after_amount] [decimal](12, 2) NULL,
	[currency] [int] NULL,
	[winlost_datetime] [datetime] NULL,
	[version_key] [bigint] NULL,
 CONSTRAINT [PK_BetHistoryBetVirtualSportDetails] PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

GO
/****** Object:  Table [ibc].[CheckBalance]    Script Date: 23/4/2015 5:55:15 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [ibc].[CheckBalance](
	[CheckBalanceID] [bigint] IDENTITY(1,1) NOT NULL,
	[RefID] [bigint] NOT NULL,
	[VendorMemberID] [nvarchar](50) NOT NULL,
	[Balance] [decimal](12, 2) NULL,
	[Outstanding] [decimal](12, 2) NULL,
	[CurrencyID] [int] NULL,
	[ErrorCodeID] [int] NULL,
	[CreatedDate] [datetime] NULL,
	[UpdatedDate] [datetime] NULL,
 CONSTRAINT [PK_CheckBalance] PRIMARY KEY CLUSTERED 
(
	[CheckBalanceID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [ibc].[Currency]    Script Date: 23/4/2015 5:55:15 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [ibc].[Currency](
	[CurrencyID] [int] NOT NULL,
	[CurrencyCode] [nchar](3) NOT NULL,
	[Name] [nvarchar](50) NULL,
 CONSTRAINT [PK_Currency] PRIMARY KEY CLUSTERED 
(
	[CurrencyID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [ibc].[ErrorCode]    Script Date: 23/4/2015 5:55:15 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [ibc].[ErrorCode](
	[ErrorCodeID] [int] NOT NULL,
	[Text] [nvarchar](10) NULL,
	[Description] [nvarchar](100) NULL,
 CONSTRAINT [PK_ErrorCode] PRIMARY KEY CLUSTERED 
(
	[ErrorCodeID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [ibc].[ErrorLog]    Script Date: 23/4/2015 5:55:15 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [ibc].[ErrorLog](
	[ID] [bigint] IDENTITY(1,1) NOT NULL,
	[Message] [nvarchar](500) NULL,
	[Source] [nvarchar](500) NULL,
	[Detail] [nvarchar](max) NULL,
	[RefTableName] [nvarchar](50) NULL,
	[RefID] [nvarchar](50) NULL,
	[Application] [nvarchar](50) NULL,
	[LogLevel] [nvarchar](20) NULL,
	[Resolved] [bit] NULL,
	[Remark] [nvarchar](max) NULL,
	[CreatedBy] [nvarchar](50) NULL,
	[CreatedDate] [datetime] NULL,
	[UpdatedBy] [nvarchar](50) NULL,
	[UpdatedDate] [datetime] NULL,
 CONSTRAINT [PK_ErrorLog] PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

GO
/****** Object:  Table [ibc].[ExceptionLog]    Script Date: 23/4/2015 5:55:15 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [ibc].[ExceptionLog](
	[ExceptionID] [int] IDENTITY(1,1) NOT NULL,
	[Message] [nvarchar](max) NULL,
	[CatchedLocation] [nvarchar](50) NULL,
	[CreatedDate] [datetime] NULL,
 CONSTRAINT [PK_ExceptionLog] PRIMARY KEY CLUSTERED 
(
	[ExceptionID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

GO
/****** Object:  Table [ibc].[Member]    Script Date: 23/4/2015 5:55:15 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [ibc].[Member](
	[VendorMemberID] [nvarchar](50) NOT NULL,
	[SiteName] [nvarchar](50) NOT NULL,
	[MemberID] [int] NOT NULL,
	[AccountName] [nvarchar](50) NOT NULL,
	[FirstName] [nvarchar](50) NOT NULL,
	[LastName] [nvarchar](50) NOT NULL,
	[UserName] [nvarchar](30) NOT NULL,
	[OddsTypeID] [int] NOT NULL,
	[CurrencyID] [int] NOT NULL,
	[IsLocked] [bit] NOT NULL,
	[MaxTransfer] [decimal](12, 2) NOT NULL,
	[MinTransfer] [decimal](12, 2) NOT NULL,
	[Balance] [decimal](12, 2) NULL,
	[CustomInfo1] [nvarchar](200) NULL,
	[CustomInfo2] [nvarchar](200) NULL,
	[CustomInfo3] [nvarchar](200) NULL,
	[CustomInfo4] [nvarchar](200) NULL,
	[CustomInfo5] [nvarchar](200) NULL,
	[CreatedDate] [datetime] NULL,
	[UpdatedDate] [datetime] NULL,
	[AuthenticateToken] [nvarchar](50) NULL,
	[AuthenticateDate] [datetime] NULL,
 CONSTRAINT [PK_Member] PRIMARY KEY CLUSTERED 
(
	[VendorMemberID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [ibc].[OddsType]    Script Date: 23/4/2015 5:55:15 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [ibc].[OddsType](
	[OddsTypeID] [int] NOT NULL,
	[Define] [nvarchar](50) NULL,
 CONSTRAINT [PK_OddsType] PRIMARY KEY CLUSTERED 
(
	[OddsTypeID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [ibc].[TraceLog]    Script Date: 23/4/2015 5:55:15 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [ibc].[TraceLog](
	[ID] [bigint] IDENTITY(1,1) NOT NULL,
	[Message] [nvarchar](500) NULL,
	[Source] [nvarchar](500) NULL,
	[Detail] [nvarchar](max) NULL,
	[RefTableName] [nvarchar](50) NULL,
	[RefID] [nvarchar](50) NULL,
	[Application] [nvarchar](50) NULL,
	[LogLevel] [nvarchar](20) NULL,
	[Resolved] [bit] NULL,
	[Remark] [nvarchar](max) NULL,
	[CreatedBy] [nvarchar](50) NULL,
	[CreatedDate] [datetime] NULL,
	[UpdatedBy] [nvarchar](50) NULL,
	[UpdatedDate] [datetime] NULL,
 CONSTRAINT [PK_TraceLog] PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

GO
/****** Object:  Table [ibc].[Transfer]    Script Date: 23/4/2015 5:55:15 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [ibc].[Transfer](
	[TransferID] [bigint] IDENTITY(1,1) NOT NULL,
	[RefID] [bigint] NOT NULL,
	[VendorMemberID] [nvarchar](50) NOT NULL,
	[Amount] [decimal](12, 2) NOT NULL,
	[DirectionID] [int] NOT NULL,
	[StatusID] [int] NULL,
	[ErrorCodeID] [int] NULL,
	[CreatedDate] [datetime] NULL,
	[UpdatedDate] [datetime] NULL,
 CONSTRAINT [PK_Transfer] PRIMARY KEY CLUSTERED 
(
	[TransferID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [ibc].[TransferDirection]    Script Date: 23/4/2015 5:55:15 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [ibc].[TransferDirection](
	[DirectionID] [int] NOT NULL,
	[Description] [nvarchar](50) NOT NULL,
 CONSTRAINT [PK_TransferDirection] PRIMARY KEY CLUSTERED 
(
	[DirectionID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [ibc].[TransferStatus]    Script Date: 23/4/2015 5:55:15 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [ibc].[TransferStatus](
	[StatusID] [int] NOT NULL,
	[Status] [nvarchar](10) NOT NULL,
	[Description] [nvarchar](100) NULL,
 CONSTRAINT [PK_TransferStatus] PRIMARY KEY CLUSTERED 
(
	[StatusID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
INSERT [dum].[Account] ([Name], [CreatedBy], [CreatedDate], [UpdatedBy], [UpdatedDate]) VALUES (N'DUMMY001', NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Account] ([Name], [CreatedBy], [CreatedDate], [UpdatedBy], [UpdatedDate]) VALUES (N'DUMMY002', NULL, NULL, NULL, NULL)
GO
SET IDENTITY_INSERT [dum].[Balance] ON 

GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (0, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 375271809.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (1, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 17.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (2, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 17.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (3, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 17.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (4, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 17.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (5, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 17.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (6, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 17.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (7, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 17.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (8, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 17.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (9, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 17.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (10, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 17.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (11, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 17.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (12, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 17.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (13, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 17.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (14, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 17.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (15, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 17.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (16, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 17.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (17, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 17.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (18, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 17.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (19, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 17.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (20, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 17.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (21, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 17.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (22, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 17.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (23, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 17.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (24, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 17.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (25, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 17.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (26, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 17.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (27, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 17.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (28, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 17.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (29, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 17.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (30, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 17.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (31, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 17.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (32, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 17.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (33, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 17.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (34, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 17.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (35, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 17.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (36, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 17.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (37, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 17.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (38, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 17.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (39, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 17.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (40, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 17.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (41, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 17.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (42, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 17.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (43, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 17.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (44, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 17.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (45, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 17.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (46, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 17.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (47, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 17.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (48, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 17.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (49, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 17.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (50, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 17.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (51, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 17.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (52, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 17.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (53, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 86.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (54, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 93.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (55, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 24.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (56, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 66.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (57, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 1.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (58, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 81.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (59, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 24.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (60, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 84.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (61, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 58.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (62, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 58.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (63, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 93.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (64, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 13.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (65, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 60.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (66, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 34.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (67, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 19.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (68, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 48.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (69, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 20.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (70, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 4.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (71, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 41.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (72, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 41.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (73, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 5.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (74, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 36.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (75, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 3.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (76, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 75.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (77, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 14.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (78, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 53.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (79, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 91.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (80, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 66.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (81, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 97.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (82, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 16.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (83, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 35.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (84, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 19.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (85, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 66.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (86, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 2.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (87, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 17.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (88, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 56.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (89, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 52.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (90, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 43.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (91, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 12.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (92, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 32.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (93, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 45.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (94, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 0.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (95, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 64.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (96, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 3.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (97, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 89.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (98, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 72.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (99, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 24.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (100, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 90.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (101, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 13.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (102, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 8.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (103, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 73.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (104, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 9.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (105, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 47.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (106, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 2.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (107, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 42.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (108, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 63.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (109, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 51.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (110, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 46.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (111, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 14.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (112, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 58.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (113, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 44.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (114, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 35.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (115, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 30.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (116, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 65.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (117, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 44.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (118, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 27.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (119, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 8.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (120, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 4.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (121, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 20.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (122, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 29.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (123, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 93.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (124, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 14.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (125, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 0.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (126, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 5.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (127, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 34.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (128, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 29.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (129, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 11.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (130, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 21.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (131, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 70.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (132, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 89.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (133, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 11.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (134, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 86.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (135, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 45.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (136, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 31.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (137, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 5.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (138, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 25.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (139, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 28.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (140, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 22.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (141, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 82.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (142, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 38.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (143, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 29.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (144, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 6.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (145, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 72.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (146, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 8.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (147, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 19.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (148, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 14.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (149, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 38.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (150, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 85.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (151, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 37.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (152, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 64.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (153, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 92.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (154, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 75.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (155, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 90.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (156, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 65.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (157, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 80.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (158, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 75.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (159, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 77.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (160, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 61.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (161, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 88.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (162, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 70.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (163, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 30.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (164, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 99.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (165, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 16.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (166, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 2.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (167, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 34.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (168, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 65.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (169, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 71.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (170, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 62.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (171, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 38.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (172, N'DUMMY002', N'Development', N'tester001', N'Done', 0, N'CNY', 96.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (173, N'DUMMY001', N'Development', N'tester001', N'Done', 0, N'CNY', 1.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (174, N'DUMMY001', N'Development', N'tester001', N'Done', 243, N'CNY', 63.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (175, N'DUMMY002', N'Development', N'tester001', N'Done', 244, N'CNY', 13.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (176, N'DUMMY001', N'Development', N'tester001', N'Done', 245, N'CNY', 18.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (177, N'DUMMY001', N'Development', N'tester001', N'Done', 246, N'CNY', 76.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (178, N'DUMMY002', N'Development', N'tester001', N'Done', 247, N'CNY', 1.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (179, N'DUMMY001', N'Development', N'tester001', N'Done', 248, N'CNY', 20.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (180, N'DUMMY002', N'Development', N'tester001', N'Done', 249, N'CNY', 13.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (181, N'DUMMY001', N'Development', N'tester001', N'Done', 250, N'CNY', 84.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (182, N'DUMMY001', N'Development', N'tester001', N'Done', 251, N'CNY', 3.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (183, N'DUMMY002', N'Development', N'tester001', N'Done', 252, N'CNY', 7.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (184, N'DUMMY001', N'Development', N'tester001', N'Done', 253, N'CNY', 57.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (185, N'DUMMY001', N'Development', N'tester001', N'Done', 254, N'CNY', 46.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (186, N'DUMMY002', N'Development', N'tester001', N'Done', 255, N'CNY', 8.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (187, N'DUMMY001', N'Development', N'tester001', N'Done', 256, N'CNY', 53.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (188, N'DUMMY001', N'Development', N'tester001', N'Done', 257, N'CNY', 92.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (189, N'DUMMY002', N'Development', N'tester001', N'Done', 258, N'CNY', 29.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (190, N'DUMMY001', N'Development', N'tester001', N'Done', 259, N'CNY', 52.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (191, N'DUMMY001', N'Development', N'tester001', N'Done', 260, N'CNY', 39.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (192, N'DUMMY002', N'Development', N'tester001', N'Done', 261, N'CNY', 98.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (193, N'DUMMY001', N'Development', N'tester001', N'Done', 262, N'CNY', 52.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (194, N'DUMMY001', N'Development', N'tester001', N'Done', 263, N'CNY', 91.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (195, N'DUMMY002', N'Development', N'tester001', N'Done', 264, N'CNY', 2.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (196, N'DUMMY001', N'Development', N'tester001', N'Done', 265, N'CNY', 98.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (197, N'DUMMY001', N'Development', N'tester001', N'Done', 266, N'CNY', 68.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (198, N'DUMMY002', N'Development', N'tester001', N'Done', 267, N'CNY', 79.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (199, N'DUMMY001', N'Development', N'tester001', N'Done', 268, N'CNY', 83.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (200, N'DUMMY001', N'Development', N'tester001', N'Done', 269, N'CNY', 35.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (201, N'DUMMY002', N'Development', N'tester001', N'Done', 270, N'CNY', 46.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (202, N'DUMMY001', N'Development', N'tester001', N'Done', 271, N'CNY', 58.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (203, N'DUMMY001', N'Development', N'tester001', N'Done', 272, N'CNY', 48.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (204, N'DUMMY002', N'Development', N'tester001', N'Done', 273, N'CNY', 79.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (205, N'DUMMY001', N'Development', N'tester001', N'Done', 274, N'CNY', 35.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (206, N'DUMMY001', N'Development', N'tester001', N'Done', 275, N'CNY', 72.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (207, N'DUMMY002', N'Development', N'tester001', N'Done', 276, N'CNY', 77.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (208, N'DUMMY001', N'Development', N'tester001', N'Done', 277, N'CNY', 96.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (209, N'DUMMY001', N'Development', N'tester001', N'Done', 278, N'CNY', 0.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (210, N'DUMMY002', N'Development', N'tester001', N'Done', 279, N'CNY', 14.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (211, N'DUMMY001', N'Development', N'tester001', N'Done', 280, N'CNY', 45.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (212, N'DUMMY001', N'Development', N'tester001', N'Done', 281, N'CNY', 73.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (213, N'DUMMY001', N'Development', N'tester001', N'Done', 282, N'CNY', 81.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (214, N'DUMMY002', N'Development', N'tester001', N'Done', 283, N'CNY', 95.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (215, N'DUMMY001', N'Development', N'tester001', N'Done', 284, N'CNY', 12.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (216, N'DUMMY001', N'Development', N'tester001', N'Done', 285, N'CNY', 30.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (217, N'DUMMY002', N'Development', N'tester001', N'Done', 286, N'CNY', 41.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (218, N'DUMMY001', N'Development', N'tester001', N'Done', 287, N'CNY', 22.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (219, N'DUMMY002', N'Development', N'tester001', N'Done', 288, N'CNY', 52.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (220, N'DUMMY001', N'Development', N'tester001', N'Done', 289, N'CNY', 44.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (221, N'DUMMY001', N'Development', N'tester001', N'Done', 290, N'CNY', 45.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (222, N'DUMMY002', N'Development', N'tester001', N'Done', 291, N'CNY', 39.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (223, N'DUMMY001', N'Development', N'tester001', N'Done', 292, N'CNY', 11.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (224, N'DUMMY001', N'Development', N'tester001', N'Done', 293, N'CNY', 55.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (225, N'DUMMY002', N'Development', N'tester001', N'Done', 294, N'CNY', 2.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (226, N'DUMMY001', N'Development', N'tester001', N'Done', 295, N'CNY', 28.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (227, N'DUMMY001', N'Development', N'tester001', N'Done', 296, N'CNY', 0.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (228, N'DUMMY002', N'Development', N'tester001', N'Done', 297, N'CNY', 95.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (229, N'DUMMY001', N'Development', N'tester001', N'Done', 298, N'CNY', 19.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (230, N'DUMMY001', N'Development', N'tester001', N'Done', 299, N'CNY', 29.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (231, N'DUMMY002', N'Development', N'tester001', N'Done', 300, N'CNY', 76.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (232, N'DUMMY001', N'Development', N'tester001', N'Done', 301, N'CNY', 18.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (233, N'DUMMY001', N'Development', N'tester001', N'Done', 302, N'CNY', 95.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (234, N'DUMMY002', N'Development', N'tester001', N'Done', 303, N'CNY', 89.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (235, N'DUMMY001', N'Development', N'tester001', N'Done', 304, N'CNY', 8.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (236, N'DUMMY001', N'Development', N'tester001', N'Done', 305, N'CNY', 94.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (237, N'DUMMY002', N'Development', N'tester001', N'Done', 306, N'CNY', 5.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (238, N'DUMMY001', N'Development', N'tester001', N'Done', 307, N'CNY', 45.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (239, N'DUMMY002', N'Development', N'tester001', N'Done', 308, N'CNY', 40.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (240, N'DUMMY001', N'Development', N'tester001', N'Done', 309, N'CNY', 25.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (241, N'DUMMY001', N'Development', N'tester001', N'Done', 310, N'CNY', 37.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (242, N'DUMMY002', N'Development', N'tester001', N'Done', 311, N'CNY', 48.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (243, N'DUMMY001', N'Development', N'tester001', N'Done', 312, N'CNY', 16.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (244, N'DUMMY002', N'Development', N'tester001', N'Done', 313, N'CNY', 26.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (245, N'DUMMY002', N'Development', N'tester001', N'Done', 314, N'CNY', 79.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (246, N'DUMMY001', N'Development', N'tester001', N'Done', 315, N'CNY', 79.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (247, N'DUMMY002', N'Development', N'tester001', N'Done', 316, N'CNY', 14.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (248, N'DUMMY001', N'Development', N'tester001', N'Done', 317, N'CNY', 32.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (249, N'DUMMY002', N'Development', N'tester001', N'Done', 318, N'CNY', 62.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (250, N'DUMMY001', N'Development', N'tester001', N'Done', 319, N'CNY', 74.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (251, N'DUMMY001', N'Development', N'tester001', N'Done', 320, N'CNY', 56.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (252, N'DUMMY002', N'Development', N'tester001', N'Done', 321, N'CNY', 50.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (253, N'DUMMY001', N'Development', N'tester001', N'Done', 322, N'CNY', 93.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (254, N'DUMMY001', N'Development', N'tester001', N'Done', 323, N'CNY', 98.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (255, N'DUMMY002', N'Development', N'tester001', N'Done', 324, N'CNY', 9.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (256, N'DUMMY001', N'Development', N'tester001', N'Done', 325, N'CNY', 0.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (257, N'DUMMY002', N'Development', N'tester001', N'Done', 326, N'CNY', 46.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (258, N'DUMMY002', N'Development', N'tester001', N'Done', 327, N'CNY', 18.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (259, N'DUMMY001', N'Development', N'tester001', N'Done', 328, N'CNY', 79.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (260, N'DUMMY002', N'Development', N'tester001', N'Done', 329, N'CNY', 74.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (261, N'DUMMY001', N'Development', N'tester001', N'Done', 330, N'CNY', 93.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (262, N'DUMMY002', N'Development', N'tester001', N'Done', 331, N'CNY', 29.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (263, N'DUMMY001', N'Development', N'tester001', N'Done', 332, N'CNY', 35.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (264, N'DUMMY002', N'Development', N'tester001', N'Done', 333, N'CNY', 43.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (265, N'DUMMY001', N'Development', N'tester001', N'Done', 334, N'CNY', 94.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (266, N'DUMMY001', N'Development', N'tester001', N'Done', 335, N'CNY', 18.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (267, N'DUMMY002', N'Development', N'tester001', N'Done', 336, N'CNY', 38.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (268, N'DUMMY001', N'Development', N'tester001', N'Done', 337, N'CNY', 1.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (269, N'DUMMY002', N'Development', N'tester001', N'Done', 338, N'CNY', 56.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (270, N'DUMMY001', N'Development', N'tester001', N'Done', 339, N'CNY', 19.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (271, N'DUMMY002', N'Development', N'tester001', N'Done', 340, N'CNY', 39.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (272, N'DUMMY001', N'Development', N'tester001', N'Done', 341, N'CNY', 80.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (273, N'DUMMY002', N'Development', N'tester001', N'Done', 342, N'CNY', 5.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (274, N'DUMMY001', N'Development', N'tester001', N'Done', 343, N'CNY', 55.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (275, N'DUMMY002', N'Development', N'tester001', N'Done', 344, N'CNY', 12.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (276, N'DUMMY001', N'Development', N'tester001', N'Done', 345, N'CNY', 93.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (277, N'DUMMY002', N'Development', N'tester001', N'Done', 346, N'CNY', 98.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (278, N'DUMMY001', N'Development', N'tester001', N'Done', 347, N'CNY', 45.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (279, N'DUMMY002', N'Development', N'tester001', N'Done', 348, N'CNY', 95.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (280, N'DUMMY001', N'Development', N'tester001', N'Done', 349, N'CNY', 92.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (281, N'DUMMY002', N'Development', N'tester001', N'Done', 350, N'CNY', 63.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (282, N'DUMMY001', N'Development', N'tester001', N'Done', 351, N'CNY', 57.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (283, N'DUMMY002', N'Development', N'tester001', N'Done', 352, N'CNY', 82.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (284, N'DUMMY001', N'Development', N'tester001', N'Done', 353, N'CNY', 85.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (285, N'DUMMY002', N'Development', N'tester001', N'Done', 354, N'CNY', 40.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (286, N'DUMMY001', N'Development', N'tester001', N'Done', 355, N'CNY', 38.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (287, N'DUMMY002', N'Development', N'tester001', N'Done', 356, N'CNY', 79.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (288, N'DUMMY001', N'Development', N'tester001', N'Done', 357, N'CNY', 32.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (289, N'DUMMY001', N'Development', N'tester001', N'Done', 358, N'CNY', 20.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (290, N'DUMMY002', N'Development', N'tester001', N'Done', 359, N'CNY', 67.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (291, N'DUMMY001', N'Development', N'tester001', N'Done', 360, N'CNY', 73.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (292, N'DUMMY002', N'Development', N'tester001', N'Done', 361, N'CNY', 9.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (293, N'DUMMY001', N'Development', N'tester001', N'Done', 362, N'CNY', 30.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (294, N'DUMMY002', N'Development', N'tester001', N'Done', 363, N'CNY', 49.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (295, N'DUMMY001', N'Development', N'tester001', N'Done', 364, N'CNY', 56.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (296, N'DUMMY002', N'Development', N'tester001', N'Done', 365, N'CNY', 11.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (297, N'DUMMY001', N'Development', N'tester001', N'Done', 366, N'CNY', 74.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (298, N'DUMMY002', N'Development', N'tester001', N'Done', 367, N'CNY', 40.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (10289, N'DUMMY001', N'Development', N'tester001', N'Done', 368, N'CNY', 24.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (10290, N'DUMMY002', N'Development', N'tester001', N'Done', 369, N'CNY', 63.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (10291, N'DUMMY001', N'Development', N'tester001', N'Done', 370, N'CNY', 95.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (10292, N'DUMMY002', N'Development', N'tester001', N'Done', 371, N'CNY', 31.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (10293, N'DUMMY001', N'Development', N'tester001', N'Done', 372, N'CNY', 50.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (10294, N'DUMMY001', N'Development', N'tester001', N'Done', 373, N'CNY', 20.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (10295, N'DUMMY002', N'Development', N'tester001', N'Done', 374, N'CNY', 56.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (10296, N'DUMMY001', N'Development', N'tester001', N'Done', 375, N'CNY', 2.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (10297, N'DUMMY002', N'Development', N'tester001', N'Done', 376, N'CNY', 22.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (10298, N'DUMMY001', N'Development', N'tester001', N'Done', 377, N'CNY', 33.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (10299, N'DUMMY002', N'Development', N'tester001', N'Done', 378, N'CNY', 52.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (10300, N'DUMMY001', N'Development', N'tester001', N'Done', 379, N'CNY', 41.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (10301, N'DUMMY002', N'Development', N'tester001', N'Done', 380, N'CNY', 61.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (10302, N'DUMMY001', N'Development', N'tester001', N'Done', 381, N'CNY', 62.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (10303, N'DUMMY002', N'Development', N'tester001', N'Done', 382, N'CNY', 98.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (10304, N'DUMMY001', N'Development', N'tester001', N'Done', 383, N'CNY', 36.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (10305, N'DUMMY002', N'Development', N'tester001', N'Done', 384, N'CNY', 72.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (10306, N'DUMMY001', N'Development', N'tester001', N'Done', 385, N'CNY', 42.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (10307, N'DUMMY002', N'Development', N'tester001', N'Done', 386, N'CNY', 61.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (10308, N'DUMMY001', N'Development', N'tester001', N'Done', 387, N'CNY', 38.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (10309, N'DUMMY002', N'Development', N'tester001', N'Done', 388, N'CNY', 57.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (10310, N'DUMMY001', N'Development', N'tester001', N'Done', 389, N'CNY', 42.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (10311, N'DUMMY002', N'Development', N'tester001', N'Done', 390, N'CNY', 62.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (10312, N'DUMMY001', N'Development', N'tester001', N'Done', 391, N'CNY', 32.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (10313, N'DUMMY002', N'Development', N'tester001', N'Done', 392, N'CNY', 62.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (10314, N'DUMMY001', N'Development', N'tester001', N'Done', 393, N'CNY', 50.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (10315, N'DUMMY002', N'Development', N'tester001', N'Done', 394, N'CNY', 69.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (10316, N'DUMMY001', N'Development', N'tester001', N'Done', 395, N'CNY', 96.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (10317, N'DUMMY002', N'Development', N'tester001', N'Done', 396, N'CNY', 51.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (10318, N'DUMMY001', N'Development', N'tester001', N'Done', 397, N'CNY', 80.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (10319, N'DUMMY002', N'Development', N'tester001', N'Done', 398, N'CNY', 99.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (10320, N'DUMMY001', N'Development', N'tester001', N'Done', 399, N'CNY', 26.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (10321, N'DUMMY002', N'Development', N'tester001', N'Done', 400, N'CNY', 17.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (10322, N'DUMMY001', N'Development', N'tester001', N'Done', 401, N'CNY', 76.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (10323, N'DUMMY002', N'Development', N'tester001', N'Done', 402, N'CNY', 11.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (10324, N'DUMMY001', N'Development', N'tester001', N'Done', 403, N'CNY', 91.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (10325, N'DUMMY002', N'Development', N'tester001', N'Done', 404, N'CNY', 83.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (20312, N'DUMMY001', N'Development', N'Tester001', N'Done', 405, N'CNY', 8.0000, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Balance] ([ID], [AccountName], [SiteName], [MemberCode], [StatusCode], [RefID], [CurrencyCode], [Amount], [CreatedDate], [CreatedBy], [UpdateDate], [UpdateBy]) VALUES (20313, N'DUMMY002', N'Development', N'Tester001', N'Done', 406, N'CNY', 61.0000, NULL, NULL, NULL, NULL)
GO
SET IDENTITY_INSERT [dum].[Balance] OFF
GO
INSERT [dum].[Direction] ([Type]) VALUES (N'In')
GO
INSERT [dum].[Direction] ([Type]) VALUES (N'Out')
GO
INSERT [dum].[Member] ([AccountName], [SiteName], [MemberCode], [UserName], [CurrencyCode], [CreatedDate], [CreatedBy], [UpdatedDate], [UpdatedBy]) VALUES (N'DUMMY001', N'Development', N'tester001', N'tester001', NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Member] ([AccountName], [SiteName], [MemberCode], [UserName], [CurrencyCode], [CreatedDate], [CreatedBy], [UpdatedDate], [UpdatedBy]) VALUES (N'DUMMY002', N'Development', N'tester001', N'tester001', NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Site] ([Name]) VALUES (N'Development')
GO
INSERT [dum].[Status] ([Code]) VALUES (N'Done')
GO
INSERT [dum].[Status] ([Code]) VALUES (N'Failed')
GO
SET IDENTITY_INSERT [dum].[Transfer] ON 

GO
INSERT [dum].[Transfer] ([ID], [AccountName], [SiteName], [MemberCode], [CurrencyCode], [Amount], [StatusCode], [DirectionType], [RefID], [CreatedDate], [CreatedBy], [UpdatedDate], [UpdatedBy]) VALUES (10, N'DUMMY001', N'Development', N'tester001', N'CNY', 1.0000, N'Done', N'Out', 10, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Transfer] ([ID], [AccountName], [SiteName], [MemberCode], [CurrencyCode], [Amount], [StatusCode], [DirectionType], [RefID], [CreatedDate], [CreatedBy], [UpdatedDate], [UpdatedBy]) VALUES (11, N'DUMMY002', N'Development', N'tester001', N'CNY', 1.0000, N'Done', N'In', 10, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Transfer] ([ID], [AccountName], [SiteName], [MemberCode], [CurrencyCode], [Amount], [StatusCode], [DirectionType], [RefID], [CreatedDate], [CreatedBy], [UpdatedDate], [UpdatedBy]) VALUES (12, N'DUMMY002', N'Development', N'tester001', N'CNY', 20.0000, N'Done', N'Out', 11, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Transfer] ([ID], [AccountName], [SiteName], [MemberCode], [CurrencyCode], [Amount], [StatusCode], [DirectionType], [RefID], [CreatedDate], [CreatedBy], [UpdatedDate], [UpdatedBy]) VALUES (13, N'DUMMY001', N'Development', N'tester001', N'CNY', 20.0000, N'Done', N'In', 11, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Transfer] ([ID], [AccountName], [SiteName], [MemberCode], [CurrencyCode], [Amount], [StatusCode], [DirectionType], [RefID], [CreatedDate], [CreatedBy], [UpdatedDate], [UpdatedBy]) VALUES (14, N'DUMMY001', N'Development', N'tester001', N'CNY', 14.0000, N'Done', N'Out', 25, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Transfer] ([ID], [AccountName], [SiteName], [MemberCode], [CurrencyCode], [Amount], [StatusCode], [DirectionType], [RefID], [CreatedDate], [CreatedBy], [UpdatedDate], [UpdatedBy]) VALUES (15, N'DUMMY001', N'Development', N'tester001', N'CNY', 14.0000, N'Done', N'In', 25, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Transfer] ([ID], [AccountName], [SiteName], [MemberCode], [CurrencyCode], [Amount], [StatusCode], [DirectionType], [RefID], [CreatedDate], [CreatedBy], [UpdatedDate], [UpdatedBy]) VALUES (16, N'DUMMY001', N'Development', N'tester001', N'CNY', 10.0000, N'Done', N'Out', 26, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Transfer] ([ID], [AccountName], [SiteName], [MemberCode], [CurrencyCode], [Amount], [StatusCode], [DirectionType], [RefID], [CreatedDate], [CreatedBy], [UpdatedDate], [UpdatedBy]) VALUES (17, N'DUMMY001', N'Development', N'tester001', N'CNY', 10.0000, N'Done', N'In', 26, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Transfer] ([ID], [AccountName], [SiteName], [MemberCode], [CurrencyCode], [Amount], [StatusCode], [DirectionType], [RefID], [CreatedDate], [CreatedBy], [UpdatedDate], [UpdatedBy]) VALUES (18, N'DUMMY001', N'Development', N'tester001', N'CNY', 10.0000, N'Done', N'Out', 27, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Transfer] ([ID], [AccountName], [SiteName], [MemberCode], [CurrencyCode], [Amount], [StatusCode], [DirectionType], [RefID], [CreatedDate], [CreatedBy], [UpdatedDate], [UpdatedBy]) VALUES (19, N'DUMMY001', N'Development', N'tester001', N'CNY', 10.0000, N'Done', N'In', 27, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Transfer] ([ID], [AccountName], [SiteName], [MemberCode], [CurrencyCode], [Amount], [StatusCode], [DirectionType], [RefID], [CreatedDate], [CreatedBy], [UpdatedDate], [UpdatedBy]) VALUES (20, N'DUMMY001', N'Development', N'tester001', N'CNY', 10.0000, N'Done', N'Out', 28, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Transfer] ([ID], [AccountName], [SiteName], [MemberCode], [CurrencyCode], [Amount], [StatusCode], [DirectionType], [RefID], [CreatedDate], [CreatedBy], [UpdatedDate], [UpdatedBy]) VALUES (21, N'DUMMY001', N'Development', N'tester001', N'CNY', 10.0000, N'Done', N'In', 28, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Transfer] ([ID], [AccountName], [SiteName], [MemberCode], [CurrencyCode], [Amount], [StatusCode], [DirectionType], [RefID], [CreatedDate], [CreatedBy], [UpdatedDate], [UpdatedBy]) VALUES (22, N'DUMMY001', N'Development', N'tester001', N'CNY', 0.0000, N'Done', N'Out', 29, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Transfer] ([ID], [AccountName], [SiteName], [MemberCode], [CurrencyCode], [Amount], [StatusCode], [DirectionType], [RefID], [CreatedDate], [CreatedBy], [UpdatedDate], [UpdatedBy]) VALUES (23, N'DUMMY002', N'Development', N'tester001', N'CNY', 0.0000, N'Done', N'In', 29, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Transfer] ([ID], [AccountName], [SiteName], [MemberCode], [CurrencyCode], [Amount], [StatusCode], [DirectionType], [RefID], [CreatedDate], [CreatedBy], [UpdatedDate], [UpdatedBy]) VALUES (24, N'DUMMY001', N'Development', N'tester001', N'CNY', 11.0000, N'Done', N'Out', 30, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Transfer] ([ID], [AccountName], [SiteName], [MemberCode], [CurrencyCode], [Amount], [StatusCode], [DirectionType], [RefID], [CreatedDate], [CreatedBy], [UpdatedDate], [UpdatedBy]) VALUES (25, N'DUMMY001', N'Development', N'tester001', N'CNY', 55.0000, N'Done', N'Out', 31, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Transfer] ([ID], [AccountName], [SiteName], [MemberCode], [CurrencyCode], [Amount], [StatusCode], [DirectionType], [RefID], [CreatedDate], [CreatedBy], [UpdatedDate], [UpdatedBy]) VALUES (26, N'DUMMY001', N'Development', N'tester001', N'CNY', 218.0000, N'Done', N'In', 32, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Transfer] ([ID], [AccountName], [SiteName], [MemberCode], [CurrencyCode], [Amount], [StatusCode], [DirectionType], [RefID], [CreatedDate], [CreatedBy], [UpdatedDate], [UpdatedBy]) VALUES (27, N'DUMMY002', N'Development', N'tester001', N'CNY', 1.0000, N'Done', N'Out', 33, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Transfer] ([ID], [AccountName], [SiteName], [MemberCode], [CurrencyCode], [Amount], [StatusCode], [DirectionType], [RefID], [CreatedDate], [CreatedBy], [UpdatedDate], [UpdatedBy]) VALUES (28, N'DUMMY001', N'Development', N'tester001', N'CNY', 1.0000, N'Done', N'In', 33, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Transfer] ([ID], [AccountName], [SiteName], [MemberCode], [CurrencyCode], [Amount], [StatusCode], [DirectionType], [RefID], [CreatedDate], [CreatedBy], [UpdatedDate], [UpdatedBy]) VALUES (29, N'DUMMY001', N'Development', N'tester001', N'CNY', 1.0000, N'Done', N'Out', 34, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Transfer] ([ID], [AccountName], [SiteName], [MemberCode], [CurrencyCode], [Amount], [StatusCode], [DirectionType], [RefID], [CreatedDate], [CreatedBy], [UpdatedDate], [UpdatedBy]) VALUES (30, N'DUMMY002', N'Development', N'tester001', N'CNY', 1.0000, N'Done', N'In', 34, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Transfer] ([ID], [AccountName], [SiteName], [MemberCode], [CurrencyCode], [Amount], [StatusCode], [DirectionType], [RefID], [CreatedDate], [CreatedBy], [UpdatedDate], [UpdatedBy]) VALUES (31, N'DUMMY001', N'Development', N'tester001', N'CNY', 11.0000, N'Done', N'Out', 35, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Transfer] ([ID], [AccountName], [SiteName], [MemberCode], [CurrencyCode], [Amount], [StatusCode], [DirectionType], [RefID], [CreatedDate], [CreatedBy], [UpdatedDate], [UpdatedBy]) VALUES (32, N'DUMMY001', N'Development', N'tester001', N'CNY', 11.0000, N'Done', N'In', 35, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Transfer] ([ID], [AccountName], [SiteName], [MemberCode], [CurrencyCode], [Amount], [StatusCode], [DirectionType], [RefID], [CreatedDate], [CreatedBy], [UpdatedDate], [UpdatedBy]) VALUES (33, N'DUMMY001', N'Development', N'tester001', N'CNY', 1.0000, N'Done', N'Out', 36, NULL, NULL, NULL, NULL)
GO
INSERT [dum].[Transfer] ([ID], [AccountName], [SiteName], [MemberCode], [CurrencyCode], [Amount], [StatusCode], [DirectionType], [RefID], [CreatedDate], [CreatedBy], [UpdatedDate], [UpdatedBy]) VALUES (34, N'DUMMY002', N'Development', N'tester001', N'CNY', 1.0000, N'Done', N'In', 36, NULL, NULL, NULL, NULL)
GO
SET IDENTITY_INSERT [dum].[Transfer] OFF
GO
INSERT [ibc].[Account] ([AccountID], [AccountName], [SecretKey], [VersionKey]) VALUES (N'ErrorVendor', N'ErrorVendor', N'ErrorErrorErrorErrorError', 0)
GO
INSERT [ibc].[Account] ([AccountID], [AccountName], [SecretKey], [VersionKey]) VALUES (N'hXHFDACxISrsebAONXnnUQ=', N'StagingVendor', N'hXHFDACxISrsebAONXnnUQ=', 0)
GO
INSERT [ibc].[APIUrl] ([Code], [Url]) VALUES (N'SBAnonmyousPage', N'http://sbtest.em555.com/')
GO
INSERT [ibc].[APIUrl] ([Code], [Url]) VALUES (N'SBMemberHomePage', N'http://cookies.em555.com/')
GO
INSERT [ibc].[APIUrl] ([Code], [Url]) VALUES (N'SportsBook', N'http://tsa.em555.com/api')
GO
INSERT [ibc].[APIUrl] ([Code], [Url]) VALUES (N'SportsBookDummy', N'http://localhost:49702/RestService.svc')
GO
INSERT [ibc].[Currency] ([CurrencyID], [CurrencyCode], [Name]) VALUES (1, N'SGD', N'Singapore Dollar')
GO
INSERT [ibc].[Currency] ([CurrencyID], [CurrencyCode], [Name]) VALUES (2, N'MYR', N'Malaysian Ringgit')
GO
INSERT [ibc].[Currency] ([CurrencyID], [CurrencyCode], [Name]) VALUES (3, N'USD', N'US Dollar')
GO
INSERT [ibc].[Currency] ([CurrencyID], [CurrencyCode], [Name]) VALUES (4, N'THB', N'Thai Baht')
GO
INSERT [ibc].[Currency] ([CurrencyID], [CurrencyCode], [Name]) VALUES (5, N'HKD', N'Hong Kong Dollar')
GO
INSERT [ibc].[Currency] ([CurrencyID], [CurrencyCode], [Name]) VALUES (6, N'EUR', N'Euro')
GO
INSERT [ibc].[Currency] ([CurrencyID], [CurrencyCode], [Name]) VALUES (9, N'AUD', N'Australian Dollar')
GO
INSERT [ibc].[Currency] ([CurrencyID], [CurrencyCode], [Name]) VALUES (12, N'GBP', N'British Pound')
GO
INSERT [ibc].[Currency] ([CurrencyID], [CurrencyCode], [Name]) VALUES (13, N'RMB', N'Chinese Renminbi')
GO
INSERT [ibc].[Currency] ([CurrencyID], [CurrencyCode], [Name]) VALUES (15, N'IDR', N'Indonesia Rupiah')
GO
INSERT [ibc].[Currency] ([CurrencyID], [CurrencyCode], [Name]) VALUES (20, N'UUS', N'Virtual Dollar (for testing propose)')
GO
INSERT [ibc].[Currency] ([CurrencyID], [CurrencyCode], [Name]) VALUES (32, N'JAP', N'Japan Yen')
GO
INSERT [ibc].[Currency] ([CurrencyID], [CurrencyCode], [Name]) VALUES (41, N'CHF', N'Swiss Franc')
GO
INSERT [ibc].[Currency] ([CurrencyID], [CurrencyCode], [Name]) VALUES (45, N'WON', N'Korean Won')
GO
INSERT [ibc].[Currency] ([CurrencyID], [CurrencyCode], [Name]) VALUES (46, N'BND', N'Brunei Dollar')
GO
INSERT [ibc].[Currency] ([CurrencyID], [CurrencyCode], [Name]) VALUES (49, N'MXN', N'Mexican Peso')
GO
INSERT [ibc].[Currency] ([CurrencyID], [CurrencyCode], [Name]) VALUES (50, N'CAN', N'Canadian Dollar')
GO
INSERT [ibc].[Currency] ([CurrencyID], [CurrencyCode], [Name]) VALUES (51, N'VND', N'Vietnamese Dong')
GO
INSERT [ibc].[Currency] ([CurrencyID], [CurrencyCode], [Name]) VALUES (52, N'DKK', N'Danish Krone')
GO
INSERT [ibc].[Currency] ([CurrencyID], [CurrencyCode], [Name]) VALUES (53, N'SEK', N'Swedish Krona')
GO
INSERT [ibc].[Currency] ([CurrencyID], [CurrencyCode], [Name]) VALUES (54, N'NOK', N'Norwegian Krone')
GO
INSERT [ibc].[Currency] ([CurrencyID], [CurrencyCode], [Name]) VALUES (55, N'RUB', N'Russian Ruble')
GO
INSERT [ibc].[Currency] ([CurrencyID], [CurrencyCode], [Name]) VALUES (56, N'PLN', N'Polish Zloty')
GO
INSERT [ibc].[Currency] ([CurrencyID], [CurrencyCode], [Name]) VALUES (57, N'CZK', N'Czech Koruny')
GO
INSERT [ibc].[Currency] ([CurrencyID], [CurrencyCode], [Name]) VALUES (58, N'RON', N'Romanian Leu')
GO
INSERT [ibc].[Currency] ([CurrencyID], [CurrencyCode], [Name]) VALUES (61, N'INR', N'Indian Rupee')
GO
INSERT [ibc].[ErrorCode] ([ErrorCodeID], [Text], [Description]) VALUES (0, N'OK', N'Successfully executed')
GO
INSERT [ibc].[ErrorCode] ([ErrorCodeID], [Text], [Description]) VALUES (1, N'Failed', N'Failed during executed')
GO
INSERT [ibc].[ErrorCode] ([ErrorCodeID], [Text], [Description]) VALUES (2, N'Failed', N'User Name Dupliated / User does not exist / Currency does not exist / Input parameter error')
GO
INSERT [ibc].[ErrorCode] ([ErrorCodeID], [Text], [Description]) VALUES (3, N'Failed', N'Language format error / User is not online / Extend user balance')
GO
INSERT [ibc].[ErrorCode] ([ErrorCodeID], [Text], [Description]) VALUES (4, N'Failed', N'Odds Type format error / Lower or Greater than min or max transfer')
GO
INSERT [ibc].[ErrorCode] ([ErrorCodeID], [Text], [Description]) VALUES (5, N'Failed', N'Currency format errord / Repeated same transfer ID')
GO
INSERT [ibc].[ErrorCode] ([ErrorCodeID], [Text], [Description]) VALUES (6, N'Failed', N'Vendoe_Member ID Duplicate / User has never transferred money / Currency Error')
GO
INSERT [ibc].[ErrorCode] ([ErrorCodeID], [Text], [Description]) VALUES (7, N'Failed', N'MinTransfer > MaxTransfer')
GO
INSERT [ibc].[ErrorCode] ([ErrorCodeID], [Text], [Description]) VALUES (8, N'Failed', N'?')
GO
INSERT [ibc].[ErrorCode] ([ErrorCodeID], [Text], [Description]) VALUES (9, N'Failed', N'Invalidate vendor_id')
GO
INSERT [ibc].[ErrorCode] ([ErrorCodeID], [Text], [Description]) VALUES (10, N'Failed', N'System is under maintenance')
GO
INSERT [ibc].[OddsType] ([OddsTypeID], [Define]) VALUES (1, N'Malay Odds')
GO
INSERT [ibc].[OddsType] ([OddsTypeID], [Define]) VALUES (2, N'Hong Kong Odds')
GO
INSERT [ibc].[OddsType] ([OddsTypeID], [Define]) VALUES (3, N'Decimal Odds')
GO
INSERT [ibc].[OddsType] ([OddsTypeID], [Define]) VALUES (4, N'Indo Odds')
GO
INSERT [ibc].[OddsType] ([OddsTypeID], [Define]) VALUES (5, N'American Odds')
GO
INSERT [ibc].[TransferDirection] ([DirectionID], [Description]) VALUES (0, N'Withdraw')
GO
INSERT [ibc].[TransferDirection] ([DirectionID], [Description]) VALUES (1, N'Deposit')
GO
INSERT [ibc].[TransferStatus] ([StatusID], [Status], [Description]) VALUES (0, N'OK', N'Successfully executed')
GO
INSERT [ibc].[TransferStatus] ([StatusID], [Status], [Description]) VALUES (1, N'Failed', N'System Error')
GO
INSERT [ibc].[TransferStatus] ([StatusID], [Status], [Description]) VALUES (2, N'Pending', N'Status unknown. Please call CheckFundTransfer Method to confirm')
GO
SET ANSI_PADDING ON

GO
/****** Object:  Index [IX_Account]    Script Date: 23/4/2015 5:55:15 PM ******/
CREATE UNIQUE NONCLUSTERED INDEX [IX_Account] ON [ibc].[Account]
(
	[AccountName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
ALTER TABLE [dum].[Balance]  WITH CHECK ADD  CONSTRAINT [FK_Balance_Member1] FOREIGN KEY([AccountName], [SiteName], [MemberCode])
REFERENCES [dum].[Member] ([AccountName], [SiteName], [MemberCode])
GO
ALTER TABLE [dum].[Balance] CHECK CONSTRAINT [FK_Balance_Member1]
GO
ALTER TABLE [dum].[Balance]  WITH CHECK ADD  CONSTRAINT [FK_Balance_Status] FOREIGN KEY([StatusCode])
REFERENCES [dum].[Status] ([Code])
GO
ALTER TABLE [dum].[Balance] CHECK CONSTRAINT [FK_Balance_Status]
GO
ALTER TABLE [dum].[Member]  WITH CHECK ADD  CONSTRAINT [FK_Member_Account] FOREIGN KEY([AccountName])
REFERENCES [dum].[Account] ([Name])
GO
ALTER TABLE [dum].[Member] CHECK CONSTRAINT [FK_Member_Account]
GO
ALTER TABLE [dum].[Member]  WITH CHECK ADD  CONSTRAINT [FK_Member_Site] FOREIGN KEY([SiteName])
REFERENCES [dum].[Site] ([Name])
GO
ALTER TABLE [dum].[Member] CHECK CONSTRAINT [FK_Member_Site]
GO
ALTER TABLE [dum].[Transfer]  WITH CHECK ADD  CONSTRAINT [FK_Transfer_Direction] FOREIGN KEY([DirectionType])
REFERENCES [dum].[Direction] ([Type])
GO
ALTER TABLE [dum].[Transfer] CHECK CONSTRAINT [FK_Transfer_Direction]
GO
ALTER TABLE [dum].[Transfer]  WITH CHECK ADD  CONSTRAINT [FK_Transfer_Member1] FOREIGN KEY([AccountName], [SiteName], [MemberCode])
REFERENCES [dum].[Member] ([AccountName], [SiteName], [MemberCode])
GO
ALTER TABLE [dum].[Transfer] CHECK CONSTRAINT [FK_Transfer_Member1]
GO
ALTER TABLE [dum].[Transfer]  WITH CHECK ADD  CONSTRAINT [FK_Transfer_Status] FOREIGN KEY([StatusCode])
REFERENCES [dum].[Status] ([Code])
GO
ALTER TABLE [dum].[Transfer] CHECK CONSTRAINT [FK_Transfer_Status]
GO
ALTER TABLE [ibc].[APICall]  WITH NOCHECK ADD  CONSTRAINT [FK_APICall_ErrorCode] FOREIGN KEY([ErrorCodeID])
REFERENCES [ibc].[ErrorCode] ([ErrorCodeID])
GO
ALTER TABLE [ibc].[APICall] NOCHECK CONSTRAINT [FK_APICall_ErrorCode]
GO
ALTER TABLE [ibc].[APICall]  WITH NOCHECK ADD  CONSTRAINT [FK_APICall_Member] FOREIGN KEY([VendorMemberID])
REFERENCES [ibc].[Member] ([VendorMemberID])
GO
ALTER TABLE [ibc].[APICall] NOCHECK CONSTRAINT [FK_APICall_Member]
GO
ALTER TABLE [ibc].[BetHistoryBetDetails]  WITH CHECK ADD  CONSTRAINT [FK_BetHistoryBetDetails_Account] FOREIGN KEY([AccountName])
REFERENCES [ibc].[Account] ([AccountName])
GO
ALTER TABLE [ibc].[BetHistoryBetDetails] CHECK CONSTRAINT [FK_BetHistoryBetDetails_Account]
GO
ALTER TABLE [ibc].[BetHistoryBetDetails]  WITH NOCHECK ADD  CONSTRAINT [FK_BetHistoryBetDetails_Currency] FOREIGN KEY([currency])
REFERENCES [ibc].[Currency] ([CurrencyID])
GO
ALTER TABLE [ibc].[BetHistoryBetDetails] NOCHECK CONSTRAINT [FK_BetHistoryBetDetails_Currency]
GO
ALTER TABLE [ibc].[BetHistoryBetDetails]  WITH CHECK ADD  CONSTRAINT [FK_BetHistoryBetDetails_Member] FOREIGN KEY([vender_member_id])
REFERENCES [ibc].[Member] ([VendorMemberID])
GO
ALTER TABLE [ibc].[BetHistoryBetDetails] CHECK CONSTRAINT [FK_BetHistoryBetDetails_Member]
GO
ALTER TABLE [ibc].[BetHistoryBetHorseDetails]  WITH CHECK ADD  CONSTRAINT [FK_BetHistoryBetHorseDetails_Account] FOREIGN KEY([AccountName])
REFERENCES [ibc].[Account] ([AccountName])
GO
ALTER TABLE [ibc].[BetHistoryBetHorseDetails] CHECK CONSTRAINT [FK_BetHistoryBetHorseDetails_Account]
GO
ALTER TABLE [ibc].[BetHistoryBetHorseDetails]  WITH NOCHECK ADD  CONSTRAINT [FK_BetHistoryBetHorseDetails_Currency] FOREIGN KEY([currency])
REFERENCES [ibc].[Currency] ([CurrencyID])
GO
ALTER TABLE [ibc].[BetHistoryBetHorseDetails] NOCHECK CONSTRAINT [FK_BetHistoryBetHorseDetails_Currency]
GO
ALTER TABLE [ibc].[BetHistoryBetHorseDetails]  WITH CHECK ADD  CONSTRAINT [FK_BetHistoryBetHorseDetails_Member] FOREIGN KEY([vender_member_id])
REFERENCES [ibc].[Member] ([VendorMemberID])
GO
ALTER TABLE [ibc].[BetHistoryBetHorseDetails] CHECK CONSTRAINT [FK_BetHistoryBetHorseDetails_Member]
GO
ALTER TABLE [ibc].[BetHistoryBetLiveCasinoDetails]  WITH CHECK ADD  CONSTRAINT [FK_BetHistoryBetLiveCasinoDetails_Account] FOREIGN KEY([AccountName])
REFERENCES [ibc].[Account] ([AccountName])
GO
ALTER TABLE [ibc].[BetHistoryBetLiveCasinoDetails] CHECK CONSTRAINT [FK_BetHistoryBetLiveCasinoDetails_Account]
GO
ALTER TABLE [ibc].[BetHistoryBetLiveCasinoDetails]  WITH NOCHECK ADD  CONSTRAINT [FK_BetHistoryBetLiveCasinoDetails_Currency] FOREIGN KEY([currency])
REFERENCES [ibc].[Currency] ([CurrencyID])
GO
ALTER TABLE [ibc].[BetHistoryBetLiveCasinoDetails] NOCHECK CONSTRAINT [FK_BetHistoryBetLiveCasinoDetails_Currency]
GO
ALTER TABLE [ibc].[BetHistoryBetLiveCasinoDetails]  WITH CHECK ADD  CONSTRAINT [FK_BetHistoryBetLiveCasinoDetails_Member] FOREIGN KEY([vender_member_id])
REFERENCES [ibc].[Member] ([VendorMemberID])
GO
ALTER TABLE [ibc].[BetHistoryBetLiveCasinoDetails] CHECK CONSTRAINT [FK_BetHistoryBetLiveCasinoDetails_Member]
GO
ALTER TABLE [ibc].[BetHistoryBetNumberDetails]  WITH CHECK ADD  CONSTRAINT [FK_BetHistoryBetNumberDetails_Account] FOREIGN KEY([AccountName])
REFERENCES [ibc].[Account] ([AccountName])
GO
ALTER TABLE [ibc].[BetHistoryBetNumberDetails] CHECK CONSTRAINT [FK_BetHistoryBetNumberDetails_Account]
GO
ALTER TABLE [ibc].[BetHistoryBetNumberDetails]  WITH NOCHECK ADD  CONSTRAINT [FK_BetHistoryBetNumberDetails_Currency] FOREIGN KEY([currency])
REFERENCES [ibc].[Currency] ([CurrencyID])
GO
ALTER TABLE [ibc].[BetHistoryBetNumberDetails] NOCHECK CONSTRAINT [FK_BetHistoryBetNumberDetails_Currency]
GO
ALTER TABLE [ibc].[BetHistoryBetNumberDetails]  WITH CHECK ADD  CONSTRAINT [FK_BetHistoryBetNumberDetails_Member] FOREIGN KEY([vender_member_id])
REFERENCES [ibc].[Member] ([VendorMemberID])
GO
ALTER TABLE [ibc].[BetHistoryBetNumberDetails] CHECK CONSTRAINT [FK_BetHistoryBetNumberDetails_Member]
GO
ALTER TABLE [ibc].[BetHistoryBetVirtualSportDetails]  WITH CHECK ADD  CONSTRAINT [FK_BetHistoryBetVirtualSportDetails_Account] FOREIGN KEY([AccountName])
REFERENCES [ibc].[Account] ([AccountName])
GO
ALTER TABLE [ibc].[BetHistoryBetVirtualSportDetails] CHECK CONSTRAINT [FK_BetHistoryBetVirtualSportDetails_Account]
GO
ALTER TABLE [ibc].[BetHistoryBetVirtualSportDetails]  WITH NOCHECK ADD  CONSTRAINT [FK_BetHistoryBetVirtualSportDetails_Currency] FOREIGN KEY([currency])
REFERENCES [ibc].[Currency] ([CurrencyID])
GO
ALTER TABLE [ibc].[BetHistoryBetVirtualSportDetails] NOCHECK CONSTRAINT [FK_BetHistoryBetVirtualSportDetails_Currency]
GO
ALTER TABLE [ibc].[BetHistoryBetVirtualSportDetails]  WITH CHECK ADD  CONSTRAINT [FK_BetHistoryBetVirtualSportDetails_Member] FOREIGN KEY([vender_member_id])
REFERENCES [ibc].[Member] ([VendorMemberID])
GO
ALTER TABLE [ibc].[BetHistoryBetVirtualSportDetails] CHECK CONSTRAINT [FK_BetHistoryBetVirtualSportDetails_Member]
GO
ALTER TABLE [ibc].[CheckBalance]  WITH CHECK ADD  CONSTRAINT [FK_CheckBalance_Currency] FOREIGN KEY([CurrencyID])
REFERENCES [ibc].[Currency] ([CurrencyID])
GO
ALTER TABLE [ibc].[CheckBalance] CHECK CONSTRAINT [FK_CheckBalance_Currency]
GO
ALTER TABLE [ibc].[CheckBalance]  WITH NOCHECK ADD  CONSTRAINT [FK_CheckBalance_ErrorCode] FOREIGN KEY([ErrorCodeID])
REFERENCES [ibc].[ErrorCode] ([ErrorCodeID])
GO
ALTER TABLE [ibc].[CheckBalance] NOCHECK CONSTRAINT [FK_CheckBalance_ErrorCode]
GO
ALTER TABLE [ibc].[CheckBalance]  WITH NOCHECK ADD  CONSTRAINT [FK_CheckBalance_Member] FOREIGN KEY([VendorMemberID])
REFERENCES [ibc].[Member] ([VendorMemberID])
GO
ALTER TABLE [ibc].[CheckBalance] NOCHECK CONSTRAINT [FK_CheckBalance_Member]
GO
ALTER TABLE [ibc].[Member]  WITH CHECK ADD  CONSTRAINT [FK_Member_Account1] FOREIGN KEY([AccountName])
REFERENCES [ibc].[Account] ([AccountName])
GO
ALTER TABLE [ibc].[Member] CHECK CONSTRAINT [FK_Member_Account1]
GO
ALTER TABLE [ibc].[Member]  WITH CHECK ADD  CONSTRAINT [FK_Member_Currency] FOREIGN KEY([CurrencyID])
REFERENCES [ibc].[Currency] ([CurrencyID])
GO
ALTER TABLE [ibc].[Member] CHECK CONSTRAINT [FK_Member_Currency]
GO
ALTER TABLE [ibc].[Member]  WITH CHECK ADD  CONSTRAINT [FK_Member_OddsType] FOREIGN KEY([OddsTypeID])
REFERENCES [ibc].[OddsType] ([OddsTypeID])
GO
ALTER TABLE [ibc].[Member] CHECK CONSTRAINT [FK_Member_OddsType]
GO
ALTER TABLE [ibc].[Transfer]  WITH NOCHECK ADD  CONSTRAINT [FK_Transfer_ErrorCode] FOREIGN KEY([ErrorCodeID])
REFERENCES [ibc].[ErrorCode] ([ErrorCodeID])
GO
ALTER TABLE [ibc].[Transfer] NOCHECK CONSTRAINT [FK_Transfer_ErrorCode]
GO
ALTER TABLE [ibc].[Transfer]  WITH CHECK ADD  CONSTRAINT [FK_Transfer_Member] FOREIGN KEY([VendorMemberID])
REFERENCES [ibc].[Member] ([VendorMemberID])
GO
ALTER TABLE [ibc].[Transfer] CHECK CONSTRAINT [FK_Transfer_Member]
GO
ALTER TABLE [ibc].[Transfer]  WITH CHECK ADD  CONSTRAINT [FK_Transfer_TransferDirection] FOREIGN KEY([DirectionID])
REFERENCES [ibc].[TransferDirection] ([DirectionID])
GO
ALTER TABLE [ibc].[Transfer] CHECK CONSTRAINT [FK_Transfer_TransferDirection]
GO
ALTER TABLE [ibc].[Transfer]  WITH CHECK ADD  CONSTRAINT [FK_Transfer_TransferStatus] FOREIGN KEY([StatusID])
REFERENCES [ibc].[TransferStatus] ([StatusID])
GO
ALTER TABLE [ibc].[Transfer] CHECK CONSTRAINT [FK_Transfer_TransferStatus]
GO
