USE [DigisureERP]
GO

/****** Object:  UserDefinedTableType [Finance].[VoucherEntryLineItemType]    Script Date: 14-10-2026 14:03:59 ******/
DROP TYPE [Finance].[VoucherEntryLineItemType]
GO

/****** Object:  UserDefinedTableType [Finance].[VoucherEntryLineItemType]    Script Date: 14-10-2026 14:03:59 ******/
CREATE TYPE [Finance].[VoucherEntryLineItemType] AS TABLE(
	[SerialNo] [int] NOT NULL,
	[AccountCode] [nvarchar](5) NOT NULL,
	[Amount] [numeric](18, 2) NOT NULL,
	[DbCrBit] [bit] NULL,
	[Narration1] [nvarchar](50) NULL,
	[Narration2] [nvarchar](50) NULL,
	[Narration3] [nvarchar](50) NULL,
	[CostCentreDetail] [nvarchar](3) NULL,
	[CostCentreCode] [smallint] NULL,
	[ChequeNo] [nvarchar](30) NULL,
	[ChequeDate] [datetime] NULL,
	[ChequeName] [nvarchar](50) NULL,
	[RefNo] [int] NULL,
	[RefDate] [datetime] NULL,
	[ReceiptNo] [int] NULL,
	[ReceiptDate] [datetime] NULL,
	[BillNo] [nvarchar](30) NULL,
	[BillDate] [datetime] NULL,
	[DueDate] [datetime] NULL,
	[PONo] [nvarchar](10) NULL,
	[PODate] [datetime] NULL,
	[Quantity] [numeric](18, 2) NULL,
	[Tag] [tinyint] NULL,
	[BillVchType] [nvarchar](2) NULL,
	[BillVchNumber] [int] NULL,
	[BillVchSrNo] [smallint] NULL,
	[BillVchDataPeriod] [smallint] NULL
)
GO


