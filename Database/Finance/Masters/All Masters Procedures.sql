USE [DigisureERP]
GO
/****** Object:  StoredProcedure [Finance].[Finance_VoucherType_Update]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[Finance_VoucherType_Update]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[Finance_VoucherType_Update]
GO
/****** Object:  StoredProcedure [Finance].[Finance_VoucherType_Insert]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[Finance_VoucherType_Insert]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[Finance_VoucherType_Insert]
GO
/****** Object:  StoredProcedure [Finance].[Finance_VoucherType_GetAll]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[Finance_VoucherType_GetAll]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[Finance_VoucherType_GetAll]
GO
/****** Object:  StoredProcedure [Finance].[Finance_VoucherType_Get]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[Finance_VoucherType_Get]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[Finance_VoucherType_Get]
GO
/****** Object:  StoredProcedure [Finance].[Finance_VoucherType_Delete]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[Finance_VoucherType_Delete]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[Finance_VoucherType_Delete]
GO
/****** Object:  StoredProcedure [Finance].[Finance_TransactionType_Update]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[Finance_TransactionType_Update]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[Finance_TransactionType_Update]
GO
/****** Object:  StoredProcedure [Finance].[Finance_TransactionType_Insert]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[Finance_TransactionType_Insert]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[Finance_TransactionType_Insert]
GO
/****** Object:  StoredProcedure [Finance].[Finance_TransactionType_GetAll]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[Finance_TransactionType_GetAll]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[Finance_TransactionType_GetAll]
GO
/****** Object:  StoredProcedure [Finance].[Finance_TransactionType_Get]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[Finance_TransactionType_Get]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[Finance_TransactionType_Get]
GO
/****** Object:  StoredProcedure [Finance].[Finance_TransactionType_Delete]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[Finance_TransactionType_Delete]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[Finance_TransactionType_Delete]
GO
/****** Object:  StoredProcedure [Finance].[Finance_PartyType_Update]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[Finance_PartyType_Update]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[Finance_PartyType_Update]
GO
/****** Object:  StoredProcedure [Finance].[Finance_PartyType_Insert]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[Finance_PartyType_Insert]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[Finance_PartyType_Insert]
GO
/****** Object:  StoredProcedure [Finance].[Finance_PartyType_GetAll]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[Finance_PartyType_GetAll]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[Finance_PartyType_GetAll]
GO
/****** Object:  StoredProcedure [Finance].[Finance_PartyType_Get]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[Finance_PartyType_Get]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[Finance_PartyType_Get]
GO
/****** Object:  StoredProcedure [Finance].[Finance_PartyType_Delete]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[Finance_PartyType_Delete]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[Finance_PartyType_Delete]
GO
/****** Object:  StoredProcedure [Finance].[Finance_Narrations_Update]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[Finance_Narrations_Update]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[Finance_Narrations_Update]
GO
/****** Object:  StoredProcedure [Finance].[Finance_Narrations_Insert]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[Finance_Narrations_Insert]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[Finance_Narrations_Insert]
GO
/****** Object:  StoredProcedure [Finance].[Finance_Narrations_GetAll]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[Finance_Narrations_GetAll]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[Finance_Narrations_GetAll]
GO
/****** Object:  StoredProcedure [Finance].[Finance_Narrations_Get]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[Finance_Narrations_Get]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[Finance_Narrations_Get]
GO
/****** Object:  StoredProcedure [Finance].[Finance_Narrations_Delete]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[Finance_Narrations_Delete]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[Finance_Narrations_Delete]
GO
/****** Object:  StoredProcedure [Finance].[Finance_FaLocation_Update]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[Finance_FaLocation_Update]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[Finance_FaLocation_Update]
GO
/****** Object:  StoredProcedure [Finance].[Finance_FaLocation_Insert]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[Finance_FaLocation_Insert]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[Finance_FaLocation_Insert]
GO
/****** Object:  StoredProcedure [Finance].[Finance_FaLocation_GetAll]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[Finance_FaLocation_GetAll]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[Finance_FaLocation_GetAll]
GO
/****** Object:  StoredProcedure [Finance].[Finance_FaLocation_Get]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[Finance_FaLocation_Get]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[Finance_FaLocation_Get]
GO
/****** Object:  StoredProcedure [Finance].[Finance_FaLocation_Delete]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[Finance_FaLocation_Delete]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[Finance_FaLocation_Delete]
GO
/****** Object:  StoredProcedure [Finance].[Finance_FaBlock_Update]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[Finance_FaBlock_Update]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[Finance_FaBlock_Update]
GO
/****** Object:  StoredProcedure [Finance].[Finance_FaBlock_Insert]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[Finance_FaBlock_Insert]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[Finance_FaBlock_Insert]
GO
/****** Object:  StoredProcedure [Finance].[Finance_FaBlock_GetAll]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[Finance_FaBlock_GetAll]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[Finance_FaBlock_GetAll]
GO
/****** Object:  StoredProcedure [Finance].[Finance_FaBlock_Get]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[Finance_FaBlock_Get]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[Finance_FaBlock_Get]
GO
/****** Object:  StoredProcedure [Finance].[Finance_FaBlock_Delete]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[Finance_FaBlock_Delete]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[Finance_FaBlock_Delete]
GO
/****** Object:  StoredProcedure [Finance].[Finance_Bsheet_Update]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[Finance_Bsheet_Update]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[Finance_Bsheet_Update]
GO
/****** Object:  StoredProcedure [Finance].[Finance_Bsheet_Insert]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[Finance_Bsheet_Insert]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[Finance_Bsheet_Insert]
GO
/****** Object:  StoredProcedure [Finance].[Finance_Bsheet_GetAll]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[Finance_Bsheet_GetAll]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[Finance_Bsheet_GetAll]
GO
/****** Object:  StoredProcedure [Finance].[Finance_Bsheet_Get]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[Finance_Bsheet_Get]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[Finance_Bsheet_Get]
GO
/****** Object:  StoredProcedure [Finance].[Finance_Bsheet_Delete]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[Finance_Bsheet_Delete]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[Finance_Bsheet_Delete]
GO
/****** Object:  StoredProcedure [Finance].[Finance_Bank_Update]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[Finance_Bank_Update]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[Finance_Bank_Update]
GO
/****** Object:  StoredProcedure [Finance].[Finance_Bank_Insert]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[Finance_Bank_Insert]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[Finance_Bank_Insert]
GO
/****** Object:  StoredProcedure [Finance].[Finance_Bank_GetAll]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[Finance_Bank_GetAll]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[Finance_Bank_GetAll]
GO
/****** Object:  StoredProcedure [Finance].[Finance_Bank_Get]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[Finance_Bank_Get]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[Finance_Bank_Get]
GO
/****** Object:  StoredProcedure [Finance].[Finance_Bank_Delete]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[Finance_Bank_Delete]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[Finance_Bank_Delete]
GO
/****** Object:  StoredProcedure [Finance].[Finance_Accounts_Update]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[Finance_Accounts_Update]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[Finance_Accounts_Update]
GO
/****** Object:  StoredProcedure [Finance].[Finance_Accounts_Insert]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[Finance_Accounts_Insert]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[Finance_Accounts_Insert]
GO
/****** Object:  StoredProcedure [Finance].[Finance_Accounts_GetAll]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[Finance_Accounts_GetAll]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[Finance_Accounts_GetAll]
GO
/****** Object:  StoredProcedure [Finance].[Finance_Accounts_Get]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[Finance_Accounts_Get]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[Finance_Accounts_Get]
GO
/****** Object:  StoredProcedure [Finance].[Finance_Accounts_Delete]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[Finance_Accounts_Delete]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[Finance_Accounts_Delete]
GO
/****** Object:  StoredProcedure [dbo].[Finance_MainCostHead_Update]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Finance_MainCostHead_Update]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[Finance_MainCostHead_Update]
GO
/****** Object:  StoredProcedure [dbo].[Finance_MainCostHead_Insert]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Finance_MainCostHead_Insert]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[Finance_MainCostHead_Insert]
GO
/****** Object:  StoredProcedure [dbo].[Finance_MainCostHead_GetAll]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Finance_MainCostHead_GetAll]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[Finance_MainCostHead_GetAll]
GO
/****** Object:  StoredProcedure [dbo].[Finance_MainCostHead_Get]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Finance_MainCostHead_Get]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[Finance_MainCostHead_Get]
GO
/****** Object:  StoredProcedure [dbo].[Finance_MainCostHead_Delete]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Finance_MainCostHead_Delete]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[Finance_MainCostHead_Delete]
GO
/****** Object:  StoredProcedure [dbo].[Finance_Ledger_Update]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Finance_Ledger_Update]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[Finance_Ledger_Update]
GO
/****** Object:  StoredProcedure [dbo].[Finance_Ledger_Insert]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Finance_Ledger_Insert]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[Finance_Ledger_Insert]
GO
/****** Object:  StoredProcedure [dbo].[Finance_Ledger_GetAll]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Finance_Ledger_GetAll]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[Finance_Ledger_GetAll]
GO
/****** Object:  StoredProcedure [dbo].[Finance_Ledger_Get]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Finance_Ledger_Get]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[Finance_Ledger_Get]
GO
/****** Object:  StoredProcedure [dbo].[Finance_Ledger_Delete]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Finance_Ledger_Delete]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[Finance_Ledger_Delete]
GO
/****** Object:  StoredProcedure [dbo].[Finance_Ledger_AccountsLookup]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Finance_Ledger_AccountsLookup]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[Finance_Ledger_AccountsLookup]
GO
/****** Object:  StoredProcedure [dbo].[Finance_DetailCostHead_Update]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Finance_DetailCostHead_Update]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[Finance_DetailCostHead_Update]
GO
/****** Object:  StoredProcedure [dbo].[Finance_DetailCostHead_Insert]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Finance_DetailCostHead_Insert]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[Finance_DetailCostHead_Insert]
GO
/****** Object:  StoredProcedure [dbo].[Finance_DetailCostHead_GetAll]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Finance_DetailCostHead_GetAll]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[Finance_DetailCostHead_GetAll]
GO
/****** Object:  StoredProcedure [dbo].[Finance_DetailCostHead_Get]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Finance_DetailCostHead_Get]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[Finance_DetailCostHead_Get]
GO
/****** Object:  StoredProcedure [dbo].[Finance_DetailCostHead_Delete]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Finance_DetailCostHead_Delete]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[Finance_DetailCostHead_Delete]
GO
/****** Object:  StoredProcedure [dbo].[Finance_CostOfProduction_Update]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Finance_CostOfProduction_Update]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[Finance_CostOfProduction_Update]
GO
/****** Object:  StoredProcedure [dbo].[Finance_CostOfProduction_Insert]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Finance_CostOfProduction_Insert]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[Finance_CostOfProduction_Insert]
GO
/****** Object:  StoredProcedure [dbo].[Finance_CostOfProduction_GetAll]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Finance_CostOfProduction_GetAll]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[Finance_CostOfProduction_GetAll]
GO
/****** Object:  StoredProcedure [dbo].[Finance_CostOfProduction_Get]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Finance_CostOfProduction_Get]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[Finance_CostOfProduction_Get]
GO
/****** Object:  StoredProcedure [dbo].[Finance_CostOfProduction_Delete]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Finance_CostOfProduction_Delete]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[Finance_CostOfProduction_Delete]
GO
/****** Object:  StoredProcedure [dbo].[Finance_CostCentre_Update]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Finance_CostCentre_Update]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[Finance_CostCentre_Update]
GO
/****** Object:  StoredProcedure [dbo].[Finance_CostCentre_Insert]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Finance_CostCentre_Insert]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[Finance_CostCentre_Insert]
GO
/****** Object:  StoredProcedure [dbo].[Finance_CostCentre_GetAll]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Finance_CostCentre_GetAll]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[Finance_CostCentre_GetAll]
GO
/****** Object:  StoredProcedure [dbo].[Finance_CostCentre_Get]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Finance_CostCentre_Get]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[Finance_CostCentre_Get]
GO
/****** Object:  StoredProcedure [dbo].[Finance_CostCentre_Delete]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Finance_CostCentre_Delete]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[Finance_CostCentre_Delete]
GO
/****** Object:  StoredProcedure [dbo].[Finance_BsplHeads_Update]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Finance_BsplHeads_Update]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[Finance_BsplHeads_Update]
GO
/****** Object:  StoredProcedure [dbo].[Finance_BsplHeads_Insert]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Finance_BsplHeads_Insert]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[Finance_BsplHeads_Insert]
GO
/****** Object:  StoredProcedure [dbo].[Finance_BsplHeads_GetAll]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Finance_BsplHeads_GetAll]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[Finance_BsplHeads_GetAll]
GO
/****** Object:  StoredProcedure [dbo].[Finance_BsplHeads_Get]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Finance_BsplHeads_Get]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[Finance_BsplHeads_Get]
GO
/****** Object:  StoredProcedure [dbo].[Finance_BsplHeads_Delete]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Finance_BsplHeads_Delete]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[Finance_BsplHeads_Delete]
GO
/****** Object:  StoredProcedure [dbo].[Finance_AccountType_Update]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Finance_AccountType_Update]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[Finance_AccountType_Update]
GO
/****** Object:  StoredProcedure [dbo].[Finance_AccountType_Insert]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Finance_AccountType_Insert]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[Finance_AccountType_Insert]
GO
/****** Object:  StoredProcedure [dbo].[Finance_AccountType_GetAll]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Finance_AccountType_GetAll]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[Finance_AccountType_GetAll]
GO
/****** Object:  StoredProcedure [dbo].[Finance_AccountType_Get]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Finance_AccountType_Get]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[Finance_AccountType_Get]
GO
/****** Object:  StoredProcedure [dbo].[Finance_AccountType_Delete]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Finance_AccountType_Delete]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[Finance_AccountType_Delete]
GO
/****** Object:  StoredProcedure [dbo].[Finance_AccountGroupLookup]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Finance_AccountGroupLookup]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[Finance_AccountGroupLookup]
GO
/****** Object:  StoredProcedure [dbo].[Finance_AccountGroup_Update]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Finance_AccountGroup_Update]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[Finance_AccountGroup_Update]
GO
/****** Object:  StoredProcedure [dbo].[Finance_AccountGroup_Insert]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Finance_AccountGroup_Insert]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[Finance_AccountGroup_Insert]
GO
/****** Object:  StoredProcedure [dbo].[Finance_AccountGroup_GetAll]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Finance_AccountGroup_GetAll]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[Finance_AccountGroup_GetAll]
GO
/****** Object:  StoredProcedure [dbo].[Finance_AccountGroup_Get]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Finance_AccountGroup_Get]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[Finance_AccountGroup_Get]
GO
/****** Object:  StoredProcedure [dbo].[Finance_AccountGroup_Delete]    Script Date: 13/07/2026 11:15:30 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Finance_AccountGroup_Delete]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[Finance_AccountGroup_Delete]
GO
/****** Object:  StoredProcedure [dbo].[Finance_AccountGroup_Delete]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 22.June.2026
-- DESCRIPTION  : IT WILL DELETE AccountGroup DATA BY AccountGroupCode 
-- ======================================================================
CREATE   PROCEDURE [dbo].[Finance_AccountGroup_Delete]
(
    -- Add the parameters for the stored procedure here
    @AccountGroupCode NVARCHAR(20)
)
AS
BEGIN
    -- SET NOCOUNT ON ADDED TO PREVENT EXTRA RESULT SETS FROM
	-- INTERFERING WITH SELECT STATEMENTS.
	SET NOCOUNT ON;
    SET FMTONLY OFF;
	SET DATEFORMAT DMY

	-- VALIDATION -------- START

	-- VALIDATION -------- END

    -- STATEMENTS FOR PROCEDURE HERE
    BEGIN TRY

        IF NOT EXISTS
        (
            SELECT 1
            FROM Finance.Account_Group
            WHERE Ag_Code = @AccountGroupCode
        )
        BEGIN
            SELECT
                  Message = 'Account Group not found.'
                , Success = 'FALSE'
                , Code    = '404';
            RETURN;
        END

        DELETE FROM Finance.Account_Group
        WHERE Ag_Code = @AccountGroupCode;

        SELECT
              Message = 'Account Group deleted successfully.'
            , Success = 'TRUE'
            , Code    = '203';

    END TRY
    BEGIN CATCH

        SELECT
              Message = ERROR_MESSAGE()
            , Success = 'FALSE'
            , Code    = '403';

    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[Finance_AccountGroup_Get]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 22.June.2026
-- DESCRIPTION  : IT WILL GET AccountGroup DATA BY AccountID/ [Ag_Code] 
-- ======================================================================
CREATE    PROCEDURE [dbo].[Finance_AccountGroup_Get]
(
    -- ADD THE PARAMETERS FOR THE STORED PROCEDURE HERE
    @AccountCode NVARCHAR(20)
)
AS
BEGIN
    -- SET NOCOUNT ON ADDED TO PREVENT EXTRA RESULT SETS FROM
	-- INTERFERING WITH SELECT STATEMENTS.
	SET NOCOUNT ON;
    SET FMTONLY OFF;
	SET DATEFORMAT DMY

	-- VALIDATION -------- START

	-- VALIDATION -------- END

    -- STATEMENTS FOR PROCEDURE HERE
    SELECT 
          AccountGroupCode  = [Ag_Code]
        , AccountGroupName  = [Ag_Name]
        , ParamCode         = [Ag_Param_Code]
        , Lock              = ISNULL(ag_Lock, 0)
    FROM   [Finance].[Account_Group]
    WHERE  [Ag_Code] = @AccountCode;
END
GO
/****** Object:  StoredProcedure [dbo].[Finance_AccountGroup_GetAll]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 22.June.2026
-- DESCRIPTION  : IT WILL GET ALL AccountGroup DATA 
-- ======================================================================
CREATE     PROCEDURE [dbo].[Finance_AccountGroup_GetAll]
    -- Add the parameters for the stored procedure here
AS
BEGIN
    -- SET NOCOUNT ON ADDED TO PREVENT EXTRA RESULT SETS FROM
	-- INTERFERING WITH SELECT STATEMENTS.
	SET NOCOUNT ON;
    SET FMTONLY OFF;
	SET DATEFORMAT DMY

	-- VALIDATION -------- START

	-- VALIDATION -------- END

    -- STATEMENTS FOR PROCEDURE HERE
    SELECT 
          AccountGroupCode  = [Ag_Code]
        , AccountGroupName  = [Ag_Name]
        , ParamCode         = [Ag_Param_Code]
        , Lock              = ISNULL(ag_Lock, 0)
    FROM   [Finance].[Account_Group]
    ORDER BY AccountGroupCode DESC;
END
GO
/****** Object:  StoredProcedure [dbo].[Finance_AccountGroup_Insert]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 22.June.2026
-- DESCRIPTION  : IT WILL INSERT AccountGroup DATA 
-- ======================================================================
CREATE   PROCEDURE [dbo].[Finance_AccountGroup_Insert]
(
      @AccountGroupCode NVARCHAR(20)
    , @AccountGroupName NVARCHAR(80) = NULL
    , @ParamCode        NVARCHAR(20) = NULL
    , @Lock             BIT = 0
)
AS
BEGIN
       -- SET NOCOUNT ON ADDED TO PREVENT EXTRA RESULT SETS FROM
	-- INTERFERING WITH SELECT STATEMENTS.
	SET NOCOUNT ON;
    SET FMTONLY OFF;
	SET DATEFORMAT DMY

	-- VALIDATION -------- START

	-- VALIDATION -------- END

    -- STATEMENTS FOR PROCEDURE HERE
    BEGIN TRY

        -- Validation
        IF EXISTS
        (
            SELECT 1
            FROM Finance.Account_Group
            WHERE Ag_Code = @AccountGroupCode
        )
        BEGIN
            SELECT
                  Message = 'Account Group already exists.'
                , Success = 'FALSE'
                , Code    = '409';
            RETURN;
        END

        INSERT INTO Finance.Account_Group
        (
              Ag_Code
            , Ag_Name
            , Ag_Param_Code
            , Ag_Lock
        )
        VALUES
        (
              @AccountGroupCode
            , @AccountGroupName
            , @ParamCode
            , @Lock
        );

        SELECT
              Message = 'Account Group created successfully.'
            , Success = 'TRUE'
            , Code    = '201';

    END TRY
    BEGIN CATCH

        SELECT
              Message = ERROR_MESSAGE()
            , Success = 'FALSE'
            , Code    = '401';

    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[Finance_AccountGroup_Update]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 22.June.2026
-- DESCRIPTION  : IT WILL UPDATE AccountGroup DATA 
-- ======================================================================
CREATE   PROCEDURE [dbo].[Finance_AccountGroup_Update]
(
      @AccountGroupCode NVARCHAR(20)
    , @AccountGroupName NVARCHAR(80) = NULL
    , @ParamCode        NVARCHAR(20) = NULL
    , @Lock             BIT = 0
)
AS
BEGIN
    -- SET NOCOUNT ON ADDED TO PREVENT EXTRA RESULT SETS FROM
	-- INTERFERING WITH SELECT STATEMENTS.
	SET NOCOUNT ON;
    SET FMTONLY OFF;
	SET DATEFORMAT DMY

	-- VALIDATION -------- START

	-- VALIDATION -------- END

    -- STATEMENTS FOR PROCEDURE HERE
    BEGIN TRY

        IF NOT EXISTS
        (
            SELECT 1
            FROM Finance.Account_Group
            WHERE Ag_Code = @AccountGroupCode
        )
        BEGIN
            SELECT
                  Message = 'Account Group not found.'
                , Success = 'FALSE'
                , Code    = '404';
            RETURN;
        END

        UPDATE Finance.Account_Group
        SET
              Ag_Name       = @AccountGroupName
            , Ag_Param_Code = @ParamCode
            , Ag_Lock       = @Lock
        WHERE Ag_Code = @AccountGroupCode;

        SELECT
              Message = 'Account Group updated successfully.'
            , Success = 'TRUE'
            , Code    = '202';

    END TRY
    BEGIN CATCH

        SELECT
              Message = ERROR_MESSAGE()
            , Success = 'FALSE'
            , Code    = '402';

    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[Finance_AccountGroupLookup]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
CREATE PROCEDURE [dbo].[Finance_AccountGroupLookup]
AS
BEGIN
    SET NOCOUNT ON;
    SET FMTONLY OFF;

    SELECT
      id   = AG_CODE
    , name = AG_NAME
    FROM Finance.Account_Group
    ORDER BY AG_CODE;
END

GO
/****** Object:  StoredProcedure [dbo].[Finance_AccountType_Delete]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 09.July.2026
-- DESCRIPTION  : ACCOUNT_TYPE - Delete
-- ======================================================================
CREATE PROCEDURE [dbo].[Finance_AccountType_Delete]
(
    @AccountTypeCode SMALLINT
)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY

        IF NOT EXISTS
        (
            SELECT 1
            FROM Finance.ACCOUNT_TYPE
            WHERE AT_CODE = @AccountTypeCode
        )
        BEGIN
            SELECT
                  Message = 'Account Type not found.'
                , Success = 'FALSE'
                , Code    = '404';
            RETURN;
        END

        DELETE FROM Finance.ACCOUNT_TYPE
        WHERE AT_CODE = @AccountTypeCode;

        SELECT
              Message = 'Account Type deleted successfully.'
            , Success = 'TRUE'
            , Code    = '203';

    END TRY
    BEGIN CATCH
        SELECT
              Message = ERROR_MESSAGE()
            , Success = 'FALSE'
            , Code    = '403';
    END CATCH
END

GO
/****** Object:  StoredProcedure [dbo].[Finance_AccountType_Get]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 09.July.2026
-- DESCRIPTION  : ACCOUNT_TYPE - Get by Code
-- ======================================================================
CREATE PROCEDURE [dbo].[Finance_AccountType_Get]
(
    @AccountTypeCode SMALLINT
)
AS
BEGIN
    SET NOCOUNT ON;
    SET FMTONLY OFF;
    SET DATEFORMAT DMY;

  SELECT
      AccountTypeCode = AT_CODE
    , AccountTypeName = AT_NAME
		FROM Finance.ACCOUNT_TYPE
    WHERE AT_CODE = @AccountTypeCode;
END

GO
/****** Object:  StoredProcedure [dbo].[Finance_AccountType_GetAll]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 09.July.2026
-- DESCRIPTION  : ACCOUNT_TYPE - Get All
-- ======================================================================
CREATE PROCEDURE [dbo].[Finance_AccountType_GetAll]
AS
BEGIN
    SET NOCOUNT ON;
    SET FMTONLY OFF;
    SET DATEFORMAT DMY;

   SELECT
      AccountTypeCode = AT_CODE
    , AccountTypeName = AT_NAME
FROM Finance.ACCOUNT_TYPE
ORDER BY AT_CODE;
END

GO
/****** Object:  StoredProcedure [dbo].[Finance_AccountType_Insert]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 09.July.2026
-- DESCRIPTION  : ACCOUNT_TYPE - Insert
-- ======================================================================
CREATE PROCEDURE [dbo].[Finance_AccountType_Insert]
(
      @AccountTypeCode SMALLINT
    , @AccountTypeName NVARCHAR(30) = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY

        IF EXISTS
        (
            SELECT 1
            FROM Finance.ACCOUNT_TYPE
            WHERE AT_CODE = @AccountTypeCode
        )
        BEGIN
            SELECT
                  Message = 'Account Type already exists.'
                , Success = 'FALSE'
                , Code    = '409';
            RETURN;
        END

        INSERT INTO Finance.ACCOUNT_TYPE
				 (
				       AT_CODE
				     , AT_NAME
				 )
        VALUES
						(
						      @AccountTypeCode
						    , @AccountTypeName
						)

        SELECT
              Message = 'Account Type created successfully.'
            , Success = 'TRUE'
            , Code    = '201';

    END TRY
    BEGIN CATCH
        SELECT
              Message = ERROR_MESSAGE()
            , Success = 'FALSE'
            , Code    = '401';
    END CATCH
END

GO
/****** Object:  StoredProcedure [dbo].[Finance_AccountType_Update]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 09.July.2026
-- DESCRIPTION  : ACCOUNT_TYPE - Update
-- ======================================================================
CREATE PROCEDURE [dbo].[Finance_AccountType_Update]
(
      @AccountTypeCode SMALLINT
    , @AccountTypeName NVARCHAR(30) = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY

        IF NOT EXISTS
        (
            SELECT 1
            FROM Finance.ACCOUNT_TYPE
            WHERE AT_CODE = @AccountTypeCode
        )
        BEGIN
            SELECT
                  Message = 'Account Type not found.'
                , Success = 'FALSE'
                , Code    = '404';
            RETURN;
        END

       UPDATE Finance.ACCOUNT_TYPE
							SET
						  AT_NAME = @AccountTypeName
				WHERE AT_CODE	= @AccountTypeCode

        SELECT
              Message = 'Account Type updated successfully.'
            , Success = 'TRUE'
            , Code    = '202';

    END TRY
    BEGIN CATCH
        SELECT
              Message = ERROR_MESSAGE()
            , Success = 'FALSE'
            , Code    = '402';
    END CATCH
END

GO
/****** Object:  StoredProcedure [dbo].[Finance_BsplHeads_Delete]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 08.July.2026
-- DESCRIPTION  : BSPL_HEADS - Delete
-- ======================================================================
CREATE PROCEDURE [dbo].[Finance_BsplHeads_Delete]
(
    @BsplHeadCode NUMERIC(18, 0)
)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY

        IF NOT EXISTS
        (
            SELECT 1
            FROM Finance.BSPL_HEADS
            WHERE BS_CODE = @BsplHeadCode
        )
        BEGIN
            SELECT
                  Message = 'BSPL Head not found.'
                , Success = 'FALSE'
                , Code    = '404';
            RETURN;
        END

        IF EXISTS
        (
            SELECT 1
            FROM Finance.BSPL_HEADS
            WHERE BS_PARENT_CODE = @BsplHeadCode
        )
        BEGIN
            SELECT
                  Message = 'BSPL Head cannot be deleted as it is used as the Parent Code of other BSPL Heads.'
                , Success = 'FALSE'
                , Code    = '409';
            RETURN;
        END

        DELETE FROM Finance.BSPL_HEADS
        WHERE BS_CODE = @BsplHeadCode;

        SELECT
              Message = 'BSPL Head deleted successfully.'
            , Success = 'TRUE'
            , Code    = '203';

    END TRY
    BEGIN CATCH
        SELECT
              Message = ERROR_MESSAGE()
            , Success = 'FALSE'
            , Code    = '403';
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[Finance_BsplHeads_Get]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 08.July.2026
-- DESCRIPTION  : BSPL_HEADS - Get by Code
-- ======================================================================
CREATE PROCEDURE [dbo].[Finance_BsplHeads_Get]
(
    @BsplHeadCode NUMERIC(18, 0)
)
AS
BEGIN
    SET NOCOUNT ON;
    SET FMTONLY OFF;
    SET DATEFORMAT DMY;

  SELECT
      BsplHeadCode              = BS_CODE
    , BsplHeadName              = BS_NAME
    , BsplHeadNature            = BS_NATURE
    , BsplHeadExcelRow          = BS_PRINT_ORDER
    , BsplHeadPrintNumber       = BS_PRINT_NUMBER
    , BsplHeadParentCode        = BS_PARENT_CODE
    , BsplHeadAmount            = BS_AMOUNT
    , BsplHeadLastYearAmount    = BS_LAST_AMOUNT
    , BsplHeadQuantity          = BS_QUANTITY
    , BsplHeadLastYearQuantity  = BS_LAST_QUANTITY
    , BsplHeadIsMain            = ISNULL(BS_MAIN, 0)
    , BsplHeadIsAdditionalPrint = ISNULL(BS_ADD, 0)
    , BsplHeadIsSchedule        = ISNULL(BS_SCHEDULE, 0)
    , BsplHeadIsVerticalSchedule= ISNULL(BS_VERTICAL, 0)
		FROM Finance.BSPL_HEADS
    WHERE BS_CODE = @BsplHeadCode;
END
GO
/****** Object:  StoredProcedure [dbo].[Finance_BsplHeads_GetAll]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 08.July.2026
-- DESCRIPTION  : BSPL_HEADS - Get All
-- ======================================================================
CREATE PROCEDURE [dbo].[Finance_BsplHeads_GetAll]
AS
BEGIN
    SET NOCOUNT ON;
    SET FMTONLY OFF;
    SET DATEFORMAT DMY;

   SELECT
      BsplHeadCode              = BS_CODE
    , BsplHeadName              = BS_NAME
    , BsplHeadNature            = BS_NATURE
    , BsplHeadExcelRow          = BS_PRINT_ORDER
    , BsplHeadPrintNumber       = BS_PRINT_NUMBER
    , BsplHeadParentCode        = BS_PARENT_CODE
    , BsplHeadAmount            = BS_AMOUNT
    , BsplHeadLastYearAmount    = BS_LAST_AMOUNT
    , BsplHeadQuantity          = BS_QUANTITY
    , BsplHeadLastYearQuantity  = BS_LAST_QUANTITY
    , BsplHeadIsMain            = ISNULL(BS_MAIN, 0)
    , BsplHeadIsAdditionalPrint = ISNULL(BS_ADD, 0)
    , BsplHeadIsSchedule        = ISNULL(BS_SCHEDULE, 0)
    , BsplHeadIsVerticalSchedule= ISNULL(BS_VERTICAL, 0)
FROM Finance.BSPL_HEADS
ORDER BY BS_PRINT_NUMBER, BS_CODE;
END
GO
/****** Object:  StoredProcedure [dbo].[Finance_BsplHeads_Insert]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


-- ============================================================
--  BSPL HEADS
-- ============================================================

-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 08.July.2026
-- DESCRIPTION  : BSPL_HEADS - Insert

-- ======================================================================
CREATE PROCEDURE [dbo].[Finance_BsplHeads_Insert]
(
      @BsplHeadCode					NUMERIC(18, 0)
    , @BsplHeadName					NVARCHAR(100)  = NULL
    , @BsplHeadNature				TINYINT        = NULL
    , @BsplHeadExcelRow				SMALLINT       = NULL
    , @BsplHeadPrintNumber			NVARCHAR(3)    = NULL
    , @BsplHeadParentCode			NUMERIC(18, 0) = NULL
    , @BsplHeadAmount				NUMERIC(18, 2) = NULL
    , @BsplHeadLastYearAmount		NUMERIC(18, 2) = NULL
    , @BsplHeadQuantity				NUMERIC(18, 2) = NULL
    , @BsplHeadLastYearQuantity		NUMERIC(18, 2) = NULL
    , @BsplHeadIsMain				BIT            = NULL
    , @BsplHeadIsAdditionalPrint	BIT            = NULL
    , @BsplHeadIsSchedule			BIT            = NULL
    , @BsplHeadIsVerticalSchedule	BIT            = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY

        IF EXISTS
        (
            SELECT 1
            FROM Finance.BSPL_HEADS
            WHERE BS_CODE = @BsplHeadCode
        )
        BEGIN
            SELECT
                  Message = 'BSPL Head already exists.'
                , Success = 'FALSE'
                , Code    = '409';
            RETURN;
        END

        IF @BsplHeadParentCode IS NOT NULL AND NOT EXISTS
        (
            SELECT 1
            FROM Finance.BSPL_HEADS
            WHERE BS_CODE = @BsplHeadParentCode
        )
        BEGIN
            SELECT
                  Message = 'Parent BSPL Head not found.'
                , Success = 'FALSE'
                , Code    = '404';
            RETURN;
        END

        INSERT INTO Finance.BSPL_HEADS
				 (
				       BS_CODE
				     , BS_NAME
				     , BS_NATURE
				     , BS_PRINT_ORDER
				     , BS_PRINT_NUMBER
				     , BS_PARENT_CODE
				     , BS_AMOUNT
				     , BS_LAST_AMOUNT
				     , BS_QUANTITY
				     , BS_LAST_QUANTITY
				     , BS_MAIN
				     , BS_ADD
				     , BS_SCHEDULE
				     , BS_VERTICAL
				 )
        VALUES
						(
						      @BsplHeadCode
						    , @BsplHeadName
						    , @BsplHeadNature
						    , @BsplHeadExcelRow
						    , @BsplHeadPrintNumber
						    , @BsplHeadParentCode
						    , @BsplHeadAmount
						    , @BsplHeadLastYearAmount
						    , @BsplHeadQuantity
						    , @BsplHeadLastYearQuantity
						    , @BsplHeadIsMain
						    , @BsplHeadIsAdditionalPrint
						    , @BsplHeadIsSchedule
						    , @BsplHeadIsVerticalSchedule
						)

        SELECT
              Message = 'BSPL Head created successfully.'
            , Success = 'TRUE'
            , Code    = '201';

    END TRY
    BEGIN CATCH
        SELECT
              Message = ERROR_MESSAGE()
            , Success = 'FALSE'
            , Code    = '401';
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[Finance_BsplHeads_Update]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 08.July.2026
-- DESCRIPTION  : BSPL_HEADS - Update
-- ======================================================================
CREATE PROCEDURE [dbo].[Finance_BsplHeads_Update]
(
      @BsplHeadCode					NUMERIC(18, 0)
    , @BsplHeadName					NVARCHAR(100)  = NULL
    , @BsplHeadNature				TINYINT        = NULL
    , @BsplHeadExcelRow				SMALLINT       = NULL
    , @BsplHeadPrintNumber			NVARCHAR(3)    = NULL
    , @BsplHeadParentCode			NUMERIC(18, 0) = NULL
    , @BsplHeadAmount				NUMERIC(18, 2) = NULL
    , @BsplHeadLastYearAmount		NUMERIC(18, 2) = NULL
    , @BsplHeadQuantity				NUMERIC(18, 2) = NULL
    , @BsplHeadLastYearQuantity		NUMERIC(18, 2) = NULL
    , @BsplHeadIsMain				BIT            = NULL
    , @BsplHeadIsAdditionalPrint	BIT            = NULL
    , @BsplHeadIsSchedule			BIT            = NULL
    , @BsplHeadIsVerticalSchedule	BIT            = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY

        IF NOT EXISTS
        (
            SELECT 1
            FROM Finance.BSPL_HEADS
            WHERE BS_CODE = @BsplHeadCode
        )
        BEGIN
            SELECT
                  Message = 'BSPL Head not found.'
                , Success = 'FALSE'
                , Code    = '404';
            RETURN;
        END

        IF @BsplHeadParentCode IS NOT NULL AND NOT EXISTS
        (
            SELECT 1
            FROM Finance.BSPL_HEADS
            WHERE BS_CODE = @BsplHeadParentCode
        )
        BEGIN
            SELECT
                  Message = 'Parent BSPL Head not found.'
                , Success = 'FALSE'
                , Code    = '404';
            RETURN;
        END

        IF @BsplHeadParentCode = @BsplHeadCode
        BEGIN
            SELECT
                  Message = 'A BSPL Head cannot be its own parent.'
                , Success = 'FALSE'
                , Code    = '409';
            RETURN;
        END

        UPDATE Finance.BSPL_HEADS
        SET
              BS_NAME				= @BsplHeadName
            , BS_NATURE				= @BsplHeadNature
            , BS_PRINT_ORDER		= @BsplHeadExcelRow
            , BS_PRINT_NUMBER		= @BsplHeadPrintNumber
            , BS_PARENT_CODE		= @BsplHeadParentCode
            , BS_AMOUNT				= @BsplHeadAmount
            , BS_LAST_AMOUNT		= @BsplHeadLastYearAmount
            , BS_QUANTITY			= @BsplHeadQuantity
            , BS_LAST_QUANTITY		= @BsplHeadLastYearQuantity
            , BS_MAIN				= @BsplHeadIsMain
            , BS_ADD				= @BsplHeadIsAdditionalPrint
            , BS_SCHEDULE			= @BsplHeadIsSchedule
            , BS_VERTICAL			= @BsplHeadIsVerticalSchedule
        WHERE BS_CODE = @BsplHeadCode

        SELECT
              Message = 'BSPL Head updated successfully.'
            , Success = 'TRUE'
            , Code    = '202';

    END TRY
    BEGIN CATCH
        SELECT
              Message = ERROR_MESSAGE()
            , Success = 'FALSE'
            , Code    = '402';
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[Finance_CostCentre_Delete]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 24.June.2026
-- DESCRIPTION  : COST_CENTRE - Delete
-- ======================================================================
CREATE PROCEDURE [dbo].[Finance_CostCentre_Delete]
(
      @CostCentreDetailHead					NVARCHAR(50)
    , @CostCentreCode               SMALLINT
)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY

        IF NOT EXISTS
        (
            SELECT 1
            FROM Finance.COST_CENTRE
            WHERE CC_DETAIL_HEAD = @CostCentreDetailHead
              AND CC_CODE        = @CostCentreCode
        )
        BEGIN
            SELECT
                  Message = 'Cost Centre not found.'
                , Success = 'FALSE'
                , Code    = '404';
            RETURN;
        END

        DELETE FROM Finance.COST_CENTRE
        WHERE CC_DETAIL_HEAD = @CostCentreDetailHead
          AND CC_CODE        = @CostCentreCode;

        SELECT
              Message = 'Cost Centre deleted successfully.'
            , Success = 'TRUE'
            , Code    = '203';

    END TRY
    BEGIN CATCH
        SELECT
              Message = ERROR_MESSAGE()
            , Success = 'FALSE'
            , Code    = '403';
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[Finance_CostCentre_Get]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 24.June.2026
-- DESCRIPTION  : COST_CENTRE - Get by Key (DetailHead + Code)
-- ======================================================================
CREATE PROCEDURE [dbo].[Finance_CostCentre_Get]
(
      @CostCentreDetailHead  NVARCHAR(50)
    , @CostCentreCode        SMALLINT
)
AS
BEGIN
    SET NOCOUNT ON;
    SET FMTONLY OFF;
    SET DATEFORMAT DMY;

  SELECT
      CostCentreDetailHead = CC_DETAIL_HEAD
    , CostCentreCode       = CC_CODE
    , CostCentreName       = CC_NAME
    , CostCentreLock       = ISNULL(CC_LOCK, 0)
    , CostCentreLongName   = CC_LONG_NAME
    , CostCentreOldCode    = CC_OLD_CODE
    , CostCentreCost       = CC_COST
    , CostCentreAllocable  = ISNULL(CC_ALLOCABLE, 0)
    , CostCentreSheetName  = CC_SHEETNAME
    , CostCentreDrCellName = CC_Dr_CELLNAME
    , CostCentreCrCellName = CC_Cr_CELLNAME
		FROM Finance.COST_CENTRE
    WHERE CC_DETAIL_HEAD = @CostCentreDetailHead
      AND CC_CODE        = @CostCentreCode;
END
GO
/****** Object:  StoredProcedure [dbo].[Finance_CostCentre_GetAll]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 24.June.2026
-- DESCRIPTION  : COST_CENTRE - Get All
-- ======================================================================
CREATE PROCEDURE [dbo].[Finance_CostCentre_GetAll]
AS
BEGIN
    SET NOCOUNT ON;
    SET FMTONLY OFF;
    SET DATEFORMAT DMY;

   SELECT
      CostCentreDetailHead = CC_DETAIL_HEAD
    , CostCentreCode       = CC_CODE
    , CostCentreName       = CC_NAME
    , CostCentreLock       = ISNULL(CC_LOCK, 0)
    , CostCentreLongName   = CC_LONG_NAME
    , CostCentreOldCode    = CC_OLD_CODE
    , CostCentreCost       = CC_COST
    , CostCentreAllocable  = ISNULL(CC_ALLOCABLE, 0)
    , CostCentreSheetName  = CC_SHEETNAME
    , CostCentreDrCellName = CC_Dr_CELLNAME
    , CostCentreCrCellName = CC_Cr_CELLNAME
FROM Finance.COST_CENTRE
ORDER BY CC_DETAIL_HEAD, CC_CODE;
END
GO
/****** Object:  StoredProcedure [dbo].[Finance_CostCentre_Insert]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


-- ============================================================
--  COST CENTRE
-- ============================================================

-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 24.June.2026
-- DESCRIPTION  : COST_CENTRE - Insert
-- ======================================================================
CREATE PROCEDURE [dbo].[Finance_CostCentre_Insert]
(
      @CostCentreDetailHead NVARCHAR(50)
    , @CostCentreCode       SMALLINT
    , @CostCentreName       NVARCHAR(100) = NULL
    , @CostCentreLock       BIT           = NULL
    , @CostCentreLongName   NVARCHAR(200) = NULL
    , @CostCentreOldCode    NVARCHAR(50)  = NULL
    , @CostCentreCost       BIT           = NULL
    , @CostCentreAllocable  BIT           = NULL
    , @CostCentreSheetName  NVARCHAR(100) = NULL
    , @CostCentreDrCellName NVARCHAR(50)  = NULL
    , @CostCentreCrCellName NVARCHAR(50)  = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY

        IF EXISTS
        (
            SELECT 1
            FROM Finance.COST_CENTRE
            WHERE CC_DETAIL_HEAD = @CostCentreDetailHead
              AND CC_CODE        = @CostCentreCode
        )
        BEGIN
            SELECT
                  Message = 'Cost Centre already exists.'
                , Success = 'FALSE'
                , Code    = '409';
            RETURN;
        END

        INSERT INTO Finance.COST_CENTRE
				 (
				       CC_DETAIL_HEAD
				     , CC_CODE
				     , CC_NAME
				     , CC_LOCK
				     , CC_LONG_NAME
				     , CC_OLD_CODE
				     , CC_COST
				     , CC_ALLOCABLE
				     , CC_SHEETNAME
				     , CC_Dr_CELLNAME
				     , CC_Cr_CELLNAME
				 )
        VALUES
						(
						      @CostCentreDetailHead
						    , @CostCentreCode
						    , @CostCentreName
						    , @CostCentreLock
						    , @CostCentreLongName
						    , @CostCentreOldCode
						    , @CostCentreCost
						    , @CostCentreAllocable
						    , @CostCentreSheetName
						    , @CostCentreDrCellName
						    , @CostCentreCrCellName
						)

        SELECT
              Message = 'Cost Centre created successfully.'
            , Success = 'TRUE'
            , Code    = '201';

    END TRY
    BEGIN CATCH
        SELECT
              Message = ERROR_MESSAGE()
            , Success = 'FALSE'
            , Code    = '401';
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[Finance_CostCentre_Update]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 24.June.2026
-- DESCRIPTION  : COST_CENTRE - Update
-- ======================================================================
CREATE PROCEDURE [dbo].[Finance_CostCentre_Update]
(
      @CostCentreDetailHead NVARCHAR(50)
    , @CostCentreCode       SMALLINT
    , @CostCentreName       NVARCHAR(100) = NULL
    , @CostCentreLock       BIT           = NULL
    , @CostCentreLongName   NVARCHAR(200) = NULL
    , @CostCentreOldCode    NVARCHAR(50)  = NULL
    , @CostCentreCost       BIT           = NULL
    , @CostCentreAllocable  BIT           = NULL
    , @CostCentreSheetName  NVARCHAR(100) = NULL
    , @CostCentreDrCellName NVARCHAR(50)  = NULL
    , @CostCentreCrCellName NVARCHAR(50)  = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY

        IF NOT EXISTS
        (
            SELECT 1
            FROM Finance.COST_CENTRE
            WHERE CC_DETAIL_HEAD = @CostCentreDetailHead
              AND CC_CODE        = @CostCentreCode
        )
        BEGIN
            SELECT
                  Message = 'Cost Centre not found.'
                , Success = 'FALSE'
                , Code    = '404';
            RETURN;
        END

        UPDATE Finance.COST_CENTRE
        SET
              CC_NAME        = @CostCentreName
            , CC_LOCK        = @CostCentreLock
            , CC_LONG_NAME   = @CostCentreLongName
            , CC_OLD_CODE    = @CostCentreOldCode
            , CC_COST        = @CostCentreCost
            , CC_ALLOCABLE   = @CostCentreAllocable
            , CC_SHEETNAME   = @CostCentreSheetName
            , CC_Dr_CELLNAME = @CostCentreDrCellName
            , CC_Cr_CELLNAME = @CostCentreCrCellName
        WHERE CC_DETAIL_HEAD = @CostCentreDetailHead
          AND CC_CODE        = @CostCentreCode

        SELECT
              Message = 'Cost Centre updated successfully.'
            , Success = 'TRUE'
            , Code    = '202';

    END TRY
    BEGIN CATCH
        SELECT
              Message = ERROR_MESSAGE()
            , Success = 'FALSE'
            , Code    = '402';
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[Finance_CostOfProduction_Delete]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 09.July.2026
-- DESCRIPTION  : COST_OF_PRODUCTION - Delete
-- ======================================================================
CREATE PROCEDURE [dbo].[Finance_CostOfProduction_Delete]
(
    @CostOfProductionCode SMALLINT
)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY

        IF NOT EXISTS
        (
            SELECT 1
            FROM Finance.COST_OF_PRODUCTION
            WHERE CP_CODE = @CostOfProductionCode
        )
        BEGIN
            SELECT
                  Message = 'Cost of Production not found.'
                , Success = 'FALSE'
                , Code    = '404';
            RETURN;
        END

        DELETE FROM Finance.COST_OF_PRODUCTION
        WHERE CP_CODE = @CostOfProductionCode;

        SELECT
              Message = 'Cost of Production deleted successfully.'
            , Success = 'TRUE'
            , Code    = '203';

    END TRY
    BEGIN CATCH
        SELECT
              Message = ERROR_MESSAGE()
            , Success = 'FALSE'
            , Code    = '403';
    END CATCH
END

GO
/****** Object:  StoredProcedure [dbo].[Finance_CostOfProduction_Get]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 09.July.2026
-- DESCRIPTION  : COST_OF_PRODUCTION - Get by Code
-- ======================================================================
CREATE PROCEDURE [dbo].[Finance_CostOfProduction_Get]
(
    @CostOfProductionCode SMALLINT
)
AS
BEGIN
    SET NOCOUNT ON;
    SET FMTONLY OFF;
    SET DATEFORMAT DMY;

  SELECT
      CostOfProductionCode         = CP_CODE
    , CostOfProductionName         = CP_NAME
    , CostOfProductionConsiderForCop = ISNULL(CP_CONS_FOR_COP, 0)
		FROM Finance.COST_OF_PRODUCTION
    WHERE CP_CODE = @CostOfProductionCode;
END

GO
/****** Object:  StoredProcedure [dbo].[Finance_CostOfProduction_GetAll]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 09.July.2026
-- DESCRIPTION  : COST_OF_PRODUCTION - Get All
-- ======================================================================
CREATE PROCEDURE [dbo].[Finance_CostOfProduction_GetAll]
AS
BEGIN
    SET NOCOUNT ON;
    SET FMTONLY OFF;
    SET DATEFORMAT DMY;

   SELECT
      CostOfProductionCode         = CP_CODE
    , CostOfProductionName         = CP_NAME
    , CostOfProductionConsiderForCop = ISNULL(CP_CONS_FOR_COP, 0)
FROM Finance.COST_OF_PRODUCTION
ORDER BY CP_CODE;
END

GO
/****** Object:  StoredProcedure [dbo].[Finance_CostOfProduction_Insert]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 09.July.2026
-- DESCRIPTION  : COST_OF_PRODUCTION - Insert
-- ======================================================================
CREATE PROCEDURE [dbo].[Finance_CostOfProduction_Insert]
(
      @CostOfProductionCode SMALLINT
    , @CostOfProductionName NVARCHAR(40) = NULL
    , @CostOfProductionConsiderForCop BIT = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY

        IF EXISTS
        (
            SELECT 1
            FROM Finance.COST_OF_PRODUCTION
            WHERE CP_CODE = @CostOfProductionCode
        )
        BEGIN
            SELECT
                  Message = 'Cost of Production already exists.'
                , Success = 'FALSE'
                , Code    = '409';
            RETURN;
        END

        INSERT INTO Finance.COST_OF_PRODUCTION
				 (
				       CP_CODE
				     , CP_NAME
				     , CP_CONS_FOR_COP
				 )
        VALUES
						(
						      @CostOfProductionCode
						    , @CostOfProductionName
						    , @CostOfProductionConsiderForCop
						)

        SELECT
              Message = 'Cost of Production created successfully.'
            , Success = 'TRUE'
            , Code    = '201';

    END TRY
    BEGIN CATCH
        SELECT
              Message = ERROR_MESSAGE()
            , Success = 'FALSE'
            , Code    = '401';
    END CATCH
END

GO
/****** Object:  StoredProcedure [dbo].[Finance_CostOfProduction_Update]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 09.July.2026
-- DESCRIPTION  : COST_OF_PRODUCTION - Update
-- ======================================================================
CREATE PROCEDURE [dbo].[Finance_CostOfProduction_Update]
(
      @CostOfProductionCode SMALLINT
    , @CostOfProductionName NVARCHAR(40) = NULL
    , @CostOfProductionConsiderForCop BIT = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY

        IF NOT EXISTS
        (
            SELECT 1
            FROM Finance.COST_OF_PRODUCTION
            WHERE CP_CODE = @CostOfProductionCode
        )
        BEGIN
            SELECT
                  Message = 'Cost of Production not found.'
                , Success = 'FALSE'
                , Code    = '404';
            RETURN;
        END

       UPDATE Finance.COST_OF_PRODUCTION
							SET
						  CP_NAME         = @CostOfProductionName
						, CP_CONS_FOR_COP = @CostOfProductionConsiderForCop
				WHERE CP_CODE			= @CostOfProductionCode

        SELECT
              Message = 'Cost of Production updated successfully.'
            , Success = 'TRUE'
            , Code    = '202';

    END TRY
    BEGIN CATCH
        SELECT
              Message = ERROR_MESSAGE()
            , Success = 'FALSE'
            , Code    = '402';
    END CATCH
END

GO
/****** Object:  StoredProcedure [dbo].[Finance_DetailCostHead_Delete]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 24.June.2026
-- DESCRIPTION  : DETAIL_COST_HEAD - Delete
-- ======================================================================
CREATE PROCEDURE [dbo].[Finance_DetailCostHead_Delete]
(
    @DetailCostHeadCode NVARCHAR(50)
)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY

        IF NOT EXISTS
        (
            SELECT 1
            FROM Finance.DETAIL_COST_HEAD
            WHERE DC_CODE = @DetailCostHeadCode
        )
        BEGIN
            SELECT
                  Message = 'Detail Cost Head not found.'
                , Success = 'FALSE'
                , Code    = '404';
            RETURN;
        END

        DELETE FROM Finance.DETAIL_COST_HEAD
        WHERE DC_CODE = @DetailCostHeadCode;

        SELECT
              Message = 'Detail Cost Head deleted successfully.'
            , Success = 'TRUE'
            , Code    = '203';

    END TRY
    BEGIN CATCH
        SELECT
              Message = ERROR_MESSAGE()
            , Success = 'FALSE'
            , Code    = '403';
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[Finance_DetailCostHead_Get]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 24.June.2026
-- DESCRIPTION  : DETAIL_COST_HEAD - Get by Code
-- ======================================================================
CREATE PROCEDURE [dbo].[Finance_DetailCostHead_Get]
(
    @DetailCostHeadCode NVARCHAR(50)
)
AS
BEGIN
    SET NOCOUNT ON;
    SET FMTONLY OFF;
    SET DATEFORMAT DMY;

 SELECT
      DetailCostHeadCode      = DC_CODE
    , DetailCostHeadName      = DC_NAME
    , DetailCostMainHead			= DC_MAIN_HEAD
    , DetailCostLongName			= DC_LONG_NAME
    , DetailCostOldCode				= DC_OLD_CODE
		FROM Finance.DETAIL_COST_HEAD
    WHERE DC_CODE = @DetailCostHeadCode;

END
GO
/****** Object:  StoredProcedure [dbo].[Finance_DetailCostHead_GetAll]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 24.June.2026
-- DESCRIPTION  : DETAIL_COST_HEAD - Get All
-- ======================================================================
CREATE PROCEDURE [dbo].[Finance_DetailCostHead_GetAll]
AS
BEGIN
    SET NOCOUNT ON;
    SET FMTONLY OFF;
    SET DATEFORMAT DMY;

  SELECT
      DetailCostHeadCode      = DC_CODE
    , DetailCostHeadName      = DC_NAME
    , DetailCostMainHead			= DC_MAIN_HEAD
    , DetailCostLongName			= DC_LONG_NAME
    , DetailCostOldCode				= DC_OLD_CODE
		FROM Finance.DETAIL_COST_HEAD
		ORDER BY DC_CODE;
END
GO
/****** Object:  StoredProcedure [dbo].[Finance_DetailCostHead_Insert]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


-- ============================================================
--  DETAIL COST HEAD
-- ============================================================

-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 24.June.2026
-- DESCRIPTION  : DETAIL_COST_HEAD - Insert
-- ======================================================================
CREATE PROCEDURE [dbo].[Finance_DetailCostHead_Insert]
(
      @DetailCostHeadCode      NVARCHAR(50)
    , @DetailCostHeadName      NVARCHAR(100) = NULL
    , @DetailCostMainHead      NVARCHAR(50)  = NULL
    , @DetailCostLongName      NVARCHAR(200) = NULL
    , @DetailCostOldCode       NVARCHAR(50)  = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY

        IF EXISTS
        (
            SELECT 1
            FROM Finance.DETAIL_COST_HEAD
            WHERE DC_CODE = @DetailCostHeadCode
        )
        BEGIN
            SELECT
                  Message = 'Detail Cost Head already exists.'
                , Success = 'FALSE'
                , Code    = '409';
            RETURN;
        END

        INSERT INTO Finance.DETAIL_COST_HEAD
        (
              DC_CODE
            , DC_NAME
            , DC_MAIN_HEAD
            , DC_LONG_NAME
            , dc_old_code
        )
        VALUES
        (
              @DetailCostHeadCode
            , @DetailCostHeadName
            , @DetailCostMainHead
            , @DetailCostLongName
            , @DetailCostOldCode 
        );

        SELECT
              Message = 'Detail Cost Head created successfully.'
            , Success = 'TRUE'
            , Code    = '201';

    END TRY
    BEGIN CATCH
        SELECT
              Message = ERROR_MESSAGE()
            , Success = 'FALSE'
            , Code    = '401';
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[Finance_DetailCostHead_Update]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 24.June.2026
-- DESCRIPTION  : DETAIL_COST_HEAD - Update
-- ======================================================================
CREATE PROCEDURE [dbo].[Finance_DetailCostHead_Update]
(
      @DetailCostHeadCode  NVARCHAR(50)
    , @DetailCostHeadName  NVARCHAR(100)  = NULL
    , @DetailCostMainHead  NVARCHAR(50)   = NULL
    , @DetailCostLongName  NVARCHAR(200)  = NULL
    , @DetailCostOldCode   NVARCHAR(50)   = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY

        IF NOT EXISTS
        (
            SELECT 1
            FROM Finance.DETAIL_COST_HEAD
            WHERE DC_CODE = @DetailCostHeadCode
        )
        BEGIN
            SELECT
                  Message = 'Detail Cost Head not found.'
                , Success = 'FALSE'
                , Code    = '404';
            RETURN;
        END

       UPDATE Finance.DETAIL_COST_HEAD
							SET
						  DC_NAME       = @DetailCostHeadName
						, DC_MAIN_HEAD  = @DetailCostMainHead
						, DC_LONG_NAME  = @DetailCostLongName
						, DC_OLD_CODE   = @DetailCostOldCode
				WHERE DC_CODE				= @DetailCostHeadCode

        SELECT
              Message = 'Detail Cost Head updated successfully.'
            , Success = 'TRUE'
            , Code    = '202';

    END TRY
    BEGIN CATCH
        SELECT
              Message = ERROR_MESSAGE()
            , Success = 'FALSE'
            , Code    = '402';
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[Finance_Ledger_AccountsLookup]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 09.July.2026
-- ======================================================================
CREATE PROCEDURE [dbo].[Finance_Ledger_AccountsLookup]
AS
BEGIN
    SET NOCOUNT ON;
    SET FMTONLY OFF;

    SELECT
      AccountCode = A_CODE
    , AccountName = A_NAME
    FROM Finance.ACCOUNTS
    ORDER BY A_CODE;
END

GO
/****** Object:  StoredProcedure [dbo].[Finance_Ledger_Delete]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 09.July.2026
-- DESCRIPTION  : LEDGER - Delete
-- ======================================================================
CREATE PROCEDURE [dbo].[Finance_Ledger_Delete]
(
    @LedgerCode NVARCHAR(2)
)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY

        IF NOT EXISTS
        (
            SELECT 1
            FROM Finance.LEDGER
            WHERE L_CODE = @LedgerCode
        )
        BEGIN
            SELECT
                  Message = 'Ledger not found.'
                , Success = 'FALSE'
                , Code    = '404';
            RETURN;
        END

        DELETE FROM Finance.LEDGER
        WHERE L_CODE = @LedgerCode;

        SELECT
              Message = 'Ledger deleted successfully.'
            , Success = 'TRUE'
            , Code    = '203';

    END TRY
    BEGIN CATCH
        SELECT
              Message = ERROR_MESSAGE()
            , Success = 'FALSE'
            , Code    = '403';
    END CATCH
END

GO
/****** Object:  StoredProcedure [dbo].[Finance_Ledger_Get]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 09.July.2026
-- DESCRIPTION  : LEDGER - Get by Code
-- ======================================================================
CREATE PROCEDURE [dbo].[Finance_Ledger_Get]
(
    @LedgerCode NVARCHAR(2)
)
AS
BEGIN
    SET NOCOUNT ON;
    SET FMTONLY OFF;
    SET DATEFORMAT DMY;

  SELECT
      LedgerCode       = L_CODE
    , LedgerName       = L_NAME
    , LedgerAcCode     = L_AC_CODE
    , LedgerDbBsplHead = L_DB_BSPL_HEAD
    , LedgerCrBsplHead = L_CR_BSPL_HEAD
		FROM Finance.LEDGER
    WHERE L_CODE = @LedgerCode;
END

GO
/****** Object:  StoredProcedure [dbo].[Finance_Ledger_GetAll]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 09.July.2026
-- DESCRIPTION  : LEDGER - Get All
-- ======================================================================
CREATE PROCEDURE [dbo].[Finance_Ledger_GetAll]
AS
BEGIN
    SET NOCOUNT ON;
    SET FMTONLY OFF;
    SET DATEFORMAT DMY;

   SELECT
      LedgerCode       = L_CODE
    , LedgerName       = L_NAME
    , LedgerAcCode     = L_AC_CODE
    , LedgerDbBsplHead = L_DB_BSPL_HEAD
    , LedgerCrBsplHead = L_CR_BSPL_HEAD
FROM Finance.LEDGER
ORDER BY L_CODE;
END

GO
/****** Object:  StoredProcedure [dbo].[Finance_Ledger_Insert]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 09.July.2026
-- DESCRIPTION  : LEDGER - Insert
-- ======================================================================
CREATE PROCEDURE [dbo].[Finance_Ledger_Insert]
(
      @LedgerCode       NVARCHAR(2)
    , @LedgerName       NVARCHAR(30)   = NULL
    , @LedgerAcCode     NVARCHAR(5)    = NULL
    , @LedgerDbBsplHead NUMERIC(18, 0) = NULL
    , @LedgerCrBsplHead NUMERIC(18, 0) = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY

        IF EXISTS
        (
            SELECT 1
            FROM Finance.LEDGER
            WHERE L_CODE = @LedgerCode
        )
        BEGIN
            SELECT
                  Message = 'Ledger already exists.'
                , Success = 'FALSE'
                , Code    = '409';
            RETURN;
        END

        IF @LedgerAcCode IS NOT NULL AND NOT EXISTS
        (
            SELECT 1
            FROM Finance.ACCOUNTS
            WHERE A_CODE = @LedgerAcCode
        )
        BEGIN
            SELECT
                  Message = 'GL A/c not found.'
                , Success = 'FALSE'
                , Code    = '404';
            RETURN;
        END

        IF @LedgerDbBsplHead IS NOT NULL AND NOT EXISTS
        (
            SELECT 1
            FROM Finance.BSPL_HEADS
            WHERE BS_CODE = @LedgerDbBsplHead
        )
        BEGIN
            SELECT
                  Message = 'BSPL Dr. head not found.'
                , Success = 'FALSE'
                , Code    = '404';
            RETURN;
        END

        IF @LedgerCrBsplHead IS NOT NULL AND NOT EXISTS
        (
            SELECT 1
            FROM Finance.BSPL_HEADS
            WHERE BS_CODE = @LedgerCrBsplHead
        )
        BEGIN
            SELECT
                  Message = 'BSPL Cr. head not found.'
                , Success = 'FALSE'
                , Code    = '404';
            RETURN;
        END

        INSERT INTO Finance.LEDGER
				 (
				       L_CODE
				     , L_NAME
				     , L_AC_CODE
				     , L_DB_BSPL_HEAD
				     , L_CR_BSPL_HEAD
				 )
        VALUES
						(
						      @LedgerCode
						    , @LedgerName
						    , @LedgerAcCode
						    , @LedgerDbBsplHead
						    , @LedgerCrBsplHead
						)

        SELECT
              Message = 'Ledger created successfully.'
            , Success = 'TRUE'
            , Code    = '201';

    END TRY
    BEGIN CATCH
        SELECT
              Message = ERROR_MESSAGE()
            , Success = 'FALSE'
            , Code    = '401';
    END CATCH
END

GO
/****** Object:  StoredProcedure [dbo].[Finance_Ledger_Update]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 09.July.2026
-- DESCRIPTION  : LEDGER - Update
-- ======================================================================
CREATE PROCEDURE [dbo].[Finance_Ledger_Update]
(
      @LedgerCode       NVARCHAR(2)
    , @LedgerName       NVARCHAR(30)   = NULL
    , @LedgerAcCode     NVARCHAR(5)    = NULL
    , @LedgerDbBsplHead NUMERIC(18, 0) = NULL
    , @LedgerCrBsplHead NUMERIC(18, 0) = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY

        IF NOT EXISTS
        (
            SELECT 1
            FROM Finance.LEDGER
            WHERE L_CODE = @LedgerCode
        )
        BEGIN
            SELECT
                  Message = 'Ledger not found.'
                , Success = 'FALSE'
                , Code    = '404';
            RETURN;
        END

        IF @LedgerAcCode IS NOT NULL AND NOT EXISTS
        (
            SELECT 1
            FROM Finance.ACCOUNTS
            WHERE A_CODE = @LedgerAcCode
        )
        BEGIN
            SELECT
                  Message = 'GL A/c not found.'
                , Success = 'FALSE'
                , Code    = '404';
            RETURN;
        END

        IF @LedgerDbBsplHead IS NOT NULL AND NOT EXISTS
        (
            SELECT 1
            FROM Finance.BSPL_HEADS
            WHERE BS_CODE = @LedgerDbBsplHead
        )
        BEGIN
            SELECT
                  Message = 'BSPL Dr. head not found.'
                , Success = 'FALSE'
                , Code    = '404';
            RETURN;
        END

        IF @LedgerCrBsplHead IS NOT NULL AND NOT EXISTS
        (
            SELECT 1
            FROM Finance.BSPL_HEADS
            WHERE BS_CODE = @LedgerCrBsplHead
        )
        BEGIN
            SELECT
                  Message = 'BSPL Cr. head not found.'
                , Success = 'FALSE'
                , Code    = '404';
            RETURN;
        END

        UPDATE Finance.LEDGER
        SET
              L_NAME         = @LedgerName
            , L_AC_CODE      = @LedgerAcCode
            , L_DB_BSPL_HEAD = @LedgerDbBsplHead
            , L_CR_BSPL_HEAD = @LedgerCrBsplHead
        WHERE L_CODE = @LedgerCode

        SELECT
              Message = 'Ledger updated successfully.'
            , Success = 'TRUE'
            , Code    = '202';

    END TRY
    BEGIN CATCH
        SELECT
              Message = ERROR_MESSAGE()
            , Success = 'FALSE'
            , Code    = '402';
    END CATCH
END

GO
/****** Object:  StoredProcedure [dbo].[Finance_MainCostHead_Delete]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 24.June.2026
-- DESCRIPTION  : MAIN_COST_HEAD - Delete
-- ======================================================================
CREATE PROCEDURE [dbo].[Finance_MainCostHead_Delete]
(
    @MainCostHeadCode NVARCHAR(50)
)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY

        IF NOT EXISTS
        (
            SELECT 1
            FROM Finance.MAIN_COST_HEAD
            WHERE MC_CODE = @MainCostHeadCode
        )
        BEGIN
            SELECT
                  Message = 'Main Cost Head not found.'
                , Success = 'FALSE'
                , Code    = '404';
            RETURN;
        END

        DELETE FROM Finance.MAIN_COST_HEAD
        WHERE MC_CODE = @MainCostHeadCode;

        SELECT
              Message = 'Main Cost Head deleted successfully.'
            , Success = 'TRUE'
            , Code    = '203';

    END TRY
    BEGIN CATCH
        SELECT
              Message = ERROR_MESSAGE()
            , Success = 'FALSE'
            , Code    = '403';
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[Finance_MainCostHead_Get]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 24.June.2026
-- DESCRIPTION  : MAIN_COST_HEAD - Get by Code
-- ======================================================================
CREATE PROCEDURE [dbo].[Finance_MainCostHead_Get]
(
    @MainCostHeadCode NVARCHAR(50)
)
AS
BEGIN
    SET NOCOUNT ON;
    SET FMTONLY OFF;
    SET DATEFORMAT DMY;

  SELECT
      MainCostHeadCode      = MC_CODE
    , MainCostHeadName      = MC_NAME
    , MainCostHeadLongName  = MC_LONG_NAME
    , MainCostHeadOldCode   = MC_OLD_CODE
FROM Finance.MAIN_COST_HEAD
    WHERE MC_CODE = @MainCostHeadCode;
END
GO
/****** Object:  StoredProcedure [dbo].[Finance_MainCostHead_GetAll]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 24.June.2026
-- DESCRIPTION  : MAIN_COST_HEAD - Get All
-- ======================================================================
CREATE PROCEDURE [dbo].[Finance_MainCostHead_GetAll]
AS
BEGIN
    SET NOCOUNT ON;
    SET FMTONLY OFF;
    SET DATEFORMAT DMY;

		SELECT
		      MainCostHeadCode      = MC_CODE
		    , MainCostHeadName      = MC_NAME
		    , MainCostHeadLongName  = MC_LONG_NAME
		    , MainCostHeadOldCode   = MC_OLD_CODE
		FROM Finance.MAIN_COST_HEAD
		ORDER BY MC_CODE;
END
GO
/****** Object:  StoredProcedure [dbo].[Finance_MainCostHead_Insert]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


-- ============================================================
--  MAIN COST HEAD
-- ============================================================

-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 24.June.2026
-- DESCRIPTION  : MAIN_COST_HEAD - Insert
-- ======================================================================
CREATE PROCEDURE [dbo].[Finance_MainCostHead_Insert]
(
      @MainCostHeadCode				NVARCHAR(50)
    , @MainCostHeadName				NVARCHAR(100)  = NULL
    ,	@MainCostHeadLongName   NVARCHAR(200)  = NULL
    , @MainCostHeadOldCode		NVARCHAR(50)   = NULL
)

AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY

        IF EXISTS
        (
            SELECT 1
            FROM Finance.MAIN_COST_HEAD
            WHERE MC_CODE = @MainCostHeadCode
        )
        BEGIN
            SELECT
                  Message = 'Main Cost Head already exists.'
                , Success = 'FALSE'
                , Code    = '409';
            RETURN;
        END

        INSERT INTO Finance.MAIN_COST_HEAD
        (
              MC_CODE
            , MC_NAME
            , MC_LONG_NAME
            , mc_old_code
        )
        VALUES
        (
              @MainCostHeadCode			
            , @MainCostHeadName			
            , @MainCostHeadLongName 
            , @MainCostHeadOldCode	
        );

        SELECT
              Message = 'Main Cost Head created successfully.'
            , Success = 'TRUE'
            , Code    = '201';

    END TRY
    BEGIN CATCH
        SELECT
              Message = ERROR_MESSAGE()
            , Success = 'FALSE'
            , Code    = '401';
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[Finance_MainCostHead_Update]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 24.June.2026
-- DESCRIPTION  : MAIN_COST_HEAD - Update
-- ======================================================================
CREATE PROCEDURE [dbo].[Finance_MainCostHead_Update]
(
      @MainCostHeadCode			  NVARCHAR(50)
    , @MainCostHeadName			  NVARCHAR(100)  = NULL
    , @MainCostHeadLongName   NVARCHAR(200)  = NULL
    , @MainCostHeadOldCode	  NVARCHAR(50)   = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY

        IF NOT EXISTS
        (
            SELECT 1
            FROM Finance.MAIN_COST_HEAD
            WHERE MC_CODE = @MainCostHeadCode
        )
        BEGIN
            SELECT
                  Message = 'Main Cost Head not found.'
                , Success = 'FALSE'
                , Code    = '404';
            RETURN;
        END

       UPDATE Finance.MAIN_COST_HEAD
						SET
						    MC_NAME       = @MainCostHeadName
						  , MC_LONG_NAME  = @MainCostHeadLongName
						  , MC_OLD_CODE   = @MainCostHeadOldCode
						WHERE MC_CODE			= @MainCostHeadCode

        SELECT
              Message = 'Main Cost Head updated successfully.'
            , Success = 'TRUE'
            , Code    = '202';

    END TRY
    BEGIN CATCH
        SELECT
              Message = ERROR_MESSAGE()
            , Success = 'FALSE'
            , Code    = '402';
    END CATCH
END
GO
/****** Object:  StoredProcedure [Finance].[Finance_Accounts_Delete]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 09 Jul 2026
-- DESCRIPTION  : IT WILL DELETE ACCOUNTS DATA
-- ======================================================================
CREATE   PROCEDURE [Finance].[Finance_Accounts_Delete]
	@ACode NVARCHAR(10)
AS
BEGIN
	-- SET NOCOUNT ON ADDED TO PREVENT EXTRA RESULT SETS FROM
	-- INTERFERING WITH SELECT STATEMENTS.
	SET NOCOUNT ON;
	SET FMTONLY OFF;
	SET DATEFORMAT DMY;

	-- VALIDATION -------- START


	-- VALIDATION -------- END


	-- INSERT STATEMENTS FOR PROCEDURE HERE
	BEGIN TRY
		IF NOT EXISTS
		(
			SELECT 1
				FROM [Finance].[ACCOUNTS]
				WHERE [A_CODE] = @ACode
		)
		BEGIN
			SELECT
			  Message  = 'ACCOUNTS not found.'
			, Success  = 'FALSE'
			, Code     = '404';
			RETURN;
		END
			DELETE FROM [Finance].[ACCOUNTS]
			WHERE [A_CODE] = @ACode;
		SELECT
			  Message = 'ACCOUNTS deleted successfully.'
			, Success = 'TRUE'
			, Code    = '203';
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [Finance].[Finance_Accounts_Get]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 09 Jul 2026
-- DESCRIPTION  : IT WILL GET ACCOUNTS DATA BY [Finance].[Finance_Accounts_Get]
-- ======================================================================
CREATE   PROCEDURE [Finance].[Finance_Accounts_Get]
    @ACode NVARCHAR(10)
AS
BEGIN
	-- SET NOCOUNT ON ADDED TO PREVENT EXTRA RESULT SETS FROM
	-- INTERFERING WITH SELECT STATEMENTS.
	SET NOCOUNT ON;
	SET FMTONLY OFF;
	SET DATEFORMAT DMY;

	-- VALIDATION -------- START


	-- VALIDATION -------- END


	-- INSERT STATEMENTS FOR PROCEDURE HERE
	BEGIN TRY
			SELECT [A_CODE] AS [ACode], [A_NAME] AS [AName], [A_LEDGER] AS [ALedger], [A_COP_CODE] AS [ACopCode], [A_COP_RATE] AS [ACopRate], [A_OP_BAL] AS [AOpBal], [A_DB_CR] AS [ADbCr], [A_QUANTITY] AS [AQuantity], [A_OP_QTY] AS [AOpQty], [A_TYPE] AS [AType], [A_PROV_CODE] AS [AProvCode], [A_DB_BSPL_HEAD] AS [ADbBsplHead], [A_CR_BSPL_HEAD] AS [ACrBsplHead], [A_AUTO_REF] AS [AAutoRef], [A_ALIAS] AS [AAlias], [A_LOCK] AS [ALock], [A_CLUBBED_LEDGER] AS [AClubbedLedger], [A_CR_DATE] AS [ACrDate], [A_OLD_CODE] AS [AOldCode], [a_last_clos] AS [ALastClos], [a_last_db_cr] AS [ALastDbCr], [A_LAST_CLOS_QTY] AS [ALastClosQty], [A_LAST_DB_BSPL_HEAD] AS [ALastDbBsplHead], [A_LAST_CR_BSPL_HEAD] AS [ALastCrBsplHead], [A_CLOSING_BAL] AS [AClosingBal], [A_TRIAL_SERIAL] AS [ATrialSerial], [S_OLD_CODE] AS [SOldCode], [A_CC_MANDATORY] AS [ACcMandatory], [A_AcGroup] AS [AAcGroup], [A_Dont_Take_CC] AS [ADontTakeCc], [A_UCode] AS [AUCode], [A_DateTime] AS [ADateTime], [A_TAG_OPENING] AS [ATagOpening], [A_SHEETNAME] AS [ASheetname], [A_Dr_CELLNAME] AS [ADrCellname], [A_Cr_CELLNAME] AS [ACrCellname], [A_PrintQty] AS [APrintQty], [A_NATURE] AS [ANature], [A_RCM_APPLICABLE] AS [ARcmApplicable]
			FROM [Finance].[ACCOUNTS]
			WHERE [A_CODE] = @ACode;
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [Finance].[Finance_Accounts_GetAll]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 09 Jul 2026
-- DESCRIPTION  : IT WILL GET ALL ACCOUNTS DATA 
-- ======================================================================
CREATE   PROCEDURE [Finance].[Finance_Accounts_GetAll]
AS
BEGIN
	-- SET NOCOUNT ON ADDED TO PREVENT EXTRA RESULT SETS FROM
	-- INTERFERING WITH SELECT STATEMENTS.
	SET NOCOUNT ON;
	SET FMTONLY OFF;
	SET DATEFORMAT DMY;

	-- VALIDATION -------- START


	-- VALIDATION -------- END


	-- INSERT STATEMENTS FOR PROCEDURE HERE
	BEGIN TRY
			SELECT [A_CODE] AS [ACode], [A_NAME] AS [AName], [A_LEDGER] AS [ALedger], [A_COP_CODE] AS [ACopCode], [A_COP_RATE] AS [ACopRate], [A_OP_BAL] AS [AOpBal], [A_DB_CR] AS [ADbCr], [A_QUANTITY] AS [AQuantity], [A_OP_QTY] AS [AOpQty], [A_TYPE] AS [AType], [A_PROV_CODE] AS [AProvCode], [A_DB_BSPL_HEAD] AS [ADbBsplHead], [A_CR_BSPL_HEAD] AS [ACrBsplHead], [A_AUTO_REF] AS [AAutoRef], [A_ALIAS] AS [AAlias], [A_LOCK] AS [ALock], [A_CLUBBED_LEDGER] AS [AClubbedLedger], [A_CR_DATE] AS [ACrDate], [A_OLD_CODE] AS [AOldCode], [a_last_clos] AS [ALastClos], [a_last_db_cr] AS [ALastDbCr], [A_LAST_CLOS_QTY] AS [ALastClosQty], [A_LAST_DB_BSPL_HEAD] AS [ALastDbBsplHead], [A_LAST_CR_BSPL_HEAD] AS [ALastCrBsplHead], [A_CLOSING_BAL] AS [AClosingBal], [A_TRIAL_SERIAL] AS [ATrialSerial], [S_OLD_CODE] AS [SOldCode], [A_CC_MANDATORY] AS [ACcMandatory], [A_AcGroup] AS [AAcGroup], [A_Dont_Take_CC] AS [ADontTakeCc], [A_UCode] AS [AUCode], [A_DateTime] AS [ADateTime], [A_TAG_OPENING] AS [ATagOpening], [A_SHEETNAME] AS [ASheetname], [A_Dr_CELLNAME] AS [ADrCellname], [A_Cr_CELLNAME] AS [ACrCellname], [A_PrintQty] AS [APrintQty], [A_NATURE] AS [ANature], [A_RCM_APPLICABLE] AS [ARcmApplicable]
			FROM [Finance].[ACCOUNTS]
			ORDER BY [A_CODE] DESC;
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [Finance].[Finance_Accounts_Insert]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 09 Jul 2026
-- DESCRIPTION  : IT WILL INSERT ACCOUNTS DATA
-- ======================================================================
CREATE   PROCEDURE  [Finance].[Finance_Accounts_Insert]
    @ACode NVARCHAR(10),
    @AName NVARCHAR(510) = NULL,
    @ALedger NVARCHAR(4) = NULL,
    @ACopCode SMALLINT = NULL,
    @ACopRate DECIMAL(18,4) = NULL,
    @AOpBal DECIMAL(18,4) = NULL,
    @ADbCr BIT = NULL,
    @AQuantity BIT = NULL,
    @AOpQty DECIMAL(18,4) = NULL,
    @AType SMALLINT = NULL,
    @AProvCode NVARCHAR(10) = NULL,
    @ADbBsplHead DECIMAL(18,4) = NULL,
    @ACrBsplHead DECIMAL(18,4) = NULL,
    @AAutoRef BIT = NULL,
    @AAlias NVARCHAR(24) = NULL,
    @ALock BIT = NULL,
    @AClubbedLedger BIT = NULL,
    @ACrDate DATETIME = NULL,
    @AOldCode NVARCHAR(20) = NULL,
    @ALastClos DECIMAL(18,4) = NULL,
    @ALastDbCr BIT = NULL,
    @ALastClosQty DECIMAL(18,4) = NULL,
    @ALastDbBsplHead DECIMAL(18,4) = NULL,
    @ALastCrBsplHead DECIMAL(18,4) = NULL,
    @AClosingBal DECIMAL(18,4) = NULL,
    @ATrialSerial NVARCHAR(10) = NULL,
    @SOldCode NVARCHAR(40) = NULL,
    @ACcMandatory BIT = NULL,
    @AAcGroup NVARCHAR(20) = NULL,
    @ADontTakeCc BIT = NULL,
    @AUCode NVARCHAR(6) = NULL,
    @ADateTime DATETIME = NULL,
    @ATagOpening DECIMAL(18,4) = NULL,
    @ASheetname NVARCHAR(40) = NULL,
    @ADrCellname NVARCHAR(20) = NULL,
    @ACrCellname NVARCHAR(20) = NULL,
    @APrintQty BIT = NULL,
    @ANature TINYINT = NULL,
    @ARcmApplicable BIT = NULL
AS
BEGIN
	-- SET NOCOUNT ON ADDED TO PREVENT EXTRA RESULT SETS FROM
	-- INTERFERING WITH SELECT STATEMENTS.
	SET NOCOUNT ON;
	SET FMTONLY OFF;
	SET DATEFORMAT DMY;

	-- VALIDATION -------- START


	-- VALIDATION -------- END


	-- INSERT STATEMENTS FOR PROCEDURE HERE
	BEGIN TRY
			INSERT INTO [Finance].[ACCOUNTS] ([A_CODE], [A_NAME], [A_LEDGER], [A_COP_CODE], [A_COP_RATE], [A_OP_BAL], [A_DB_CR], [A_QUANTITY], [A_OP_QTY], [A_TYPE], [A_PROV_CODE], [A_DB_BSPL_HEAD], [A_CR_BSPL_HEAD], [A_AUTO_REF], [A_ALIAS], [A_LOCK], [A_CLUBBED_LEDGER], [A_CR_DATE], [A_OLD_CODE], [a_last_clos], [a_last_db_cr], [A_LAST_CLOS_QTY], [A_LAST_DB_BSPL_HEAD], [A_LAST_CR_BSPL_HEAD], [A_CLOSING_BAL], [A_TRIAL_SERIAL], [S_OLD_CODE], [A_CC_MANDATORY], [A_AcGroup], [A_Dont_Take_CC], [A_UCode], [A_DateTime], [A_TAG_OPENING], [A_SHEETNAME], [A_Dr_CELLNAME], [A_Cr_CELLNAME], [A_PrintQty], [A_NATURE], [A_RCM_APPLICABLE])
			VALUES (@ACode, @AName, @ALedger, @ACopCode, @ACopRate, @AOpBal, @ADbCr, @AQuantity, @AOpQty, @AType, @AProvCode, @ADbBsplHead, @ACrBsplHead, @AAutoRef, @AAlias, @ALock, @AClubbedLedger, @ACrDate, @AOldCode, @ALastClos, @ALastDbCr, @ALastClosQty, @ALastDbBsplHead, @ALastCrBsplHead, @AClosingBal, @ATrialSerial, @SOldCode, @ACcMandatory, @AAcGroup, @ADontTakeCc, @AUCode, @ADateTime, @ATagOpening, @ASheetname, @ADrCellname, @ACrCellname, @APrintQty, @ANature, @ARcmApplicable);
		SELECT
			  Message = 'ACCOUNTS saved successfully.'
			, Success = 'TRUE'
			, Code    = '201';
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [Finance].[Finance_Accounts_Update]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA 
-- DESCRIPTION  : IT WILL UPDATE ACCOUNTS DATA
-- ======================================================================
CREATE   PROCEDURE [Finance].[Finance_Accounts_Update]
    @ACode				 NVARCHAR(10),
    @AName				 NVARCHAR(510) = NULL,
    @ALedger				 NVARCHAR(4) = NULL,
    @ACopCode				 SMALLINT = NULL,
    @ACopRate				 DECIMAL(18,4) = NULL,
    @AOpBal				 DECIMAL(18,4) = NULL,
    @ADbCr				 BIT = NULL,
    @AQuantity				 BIT = NULL,
    @AOpQty				 DECIMAL(18,4) = NULL,
    @AType				 SMALLINT = NULL,
    @AProvCode				 NVARCHAR(10) = NULL,
    @ADbBsplHead				 DECIMAL(18,4) = NULL,
    @ACrBsplHead				 DECIMAL(18,4) = NULL,
    @AAutoRef				 BIT = NULL,
    @AAlias				 NVARCHAR(24) = NULL,
    @ALock				 BIT = NULL,
    @AClubbedLedger				 BIT = NULL,
    @ACrDate				 DATETIME = NULL,
    @AOldCode				 NVARCHAR(20) = NULL,
    @ALastClos				 DECIMAL(18,4) = NULL,
    @ALastDbCr				 BIT = NULL,
    @ALastClosQty				 DECIMAL(18,4) = NULL,
    @ALastDbBsplHead				 DECIMAL(18,4) = NULL,
    @ALastCrBsplHead				 DECIMAL(18,4) = NULL,
    @AClosingBal				 DECIMAL(18,4) = NULL,
    @ATrialSerial				 NVARCHAR(10) = NULL,
    @SOldCode				 NVARCHAR(40) = NULL,
    @ACcMandatory				 BIT = NULL,
    @AAcGroup				 NVARCHAR(20) = NULL,
    @ADontTakeCc				 BIT = NULL,
    @AUCode				 NVARCHAR(6) = NULL,
    @ADateTime				 DATETIME = NULL,
    @ATagOpening				 DECIMAL(18,4) = NULL,
    @ASheetname				 NVARCHAR(40) = NULL,
    @ADrCellname				 NVARCHAR(20) = NULL,
    @ACrCellname				 NVARCHAR(20) = NULL,
    @APrintQty				 BIT = NULL,
    @ANature				 TINYINT = NULL,
    @ARcmApplicable				 BIT = NULL
AS
BEGIN
	SET NOCOUNT ON;
	SET FMTONLY OFF;
	SET DATEFORMAT DMY;

	BEGIN TRY
		IF NOT EXISTS
		(
			SELECT 1
			FROM [Finance].[ACCOUNTS]
			WHERE [A_CODE] = @ACode
		)
		BEGIN
			SELECT
			  Message  = 'ACCOUNTS not found.'
			, Success  = 'FALSE'
			, Code     = '404';
			RETURN;
		END
			UPDATE [Finance].[ACCOUNTS]
			SET
           [A_LEDGER]		 = @ALedger,
           [A_COP_CODE]		 = @ACopCode,
           [A_COP_RATE]		 = @ACopRate,
           [A_OP_BAL]		 = @AOpBal,
           [A_DB_CR]		 = @ADbCr,
           [A_QUANTITY]		 = @AQuantity,
           [A_OP_QTY]		 = @AOpQty,
           [A_TYPE]		 = @AType,
           [A_PROV_CODE]		 = @AProvCode,
           [A_DB_BSPL_HEAD]		 = @ADbBsplHead,
           [A_CR_BSPL_HEAD]		 = @ACrBsplHead,
           [A_AUTO_REF]		 = @AAutoRef,
           [A_ALIAS]		 = @AAlias,
           [A_LOCK]		 = @ALock,
           [A_CLUBBED_LEDGER]		 = @AClubbedLedger,
           [A_CR_DATE]		 = @ACrDate,
           [A_OLD_CODE]		 = @AOldCode,
           [a_last_clos]		 = @ALastClos,
           [a_last_db_cr]		 = @ALastDbCr,
           [A_LAST_CLOS_QTY]		 = @ALastClosQty,
           [A_LAST_DB_BSPL_HEAD]		 = @ALastDbBsplHead,
           [A_LAST_CR_BSPL_HEAD]		 = @ALastCrBsplHead,
           [A_CLOSING_BAL]		 = @AClosingBal,
           [A_TRIAL_SERIAL]		 = @ATrialSerial,
           [S_OLD_CODE]		 = @SOldCode,
           [A_CC_MANDATORY]		 = @ACcMandatory,
           [A_AcGroup]		 = @AAcGroup,
           [A_Dont_Take_CC]		 = @ADontTakeCc,
           [A_UCode]		 = @AUCode,
           [A_DateTime]		 = @ADateTime,
           [A_TAG_OPENING]		 = @ATagOpening,
           [A_SHEETNAME]		 = @ASheetname,
           [A_Dr_CELLNAME]		 = @ADrCellname,
           [A_Cr_CELLNAME]		 = @ACrCellname,
           [A_PrintQty]		 = @APrintQty,
           [A_NATURE]		 = @ANature,
           [A_RCM_APPLICABLE]		 = @ARcmApplicable
			WHERE [A_CODE] = @ACode;
		SELECT
			  Message = 'ACCOUNTS updated successfully.'
			, Success = 'TRUE'
			, Code    = '202';
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END

GO
/****** Object:  StoredProcedure [Finance].[Finance_Bank_Delete]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 10 Jul 2026
-- DESCRIPTION  : IT WILL DELETE BANK DATA
-- ======================================================================
CREATE   PROCEDURE [Finance].[Finance_Bank_Delete]
	@BCode INT
AS
BEGIN
	-- SET NOCOUNT ON ADDED TO PREVENT EXTRA RESULT SETS FROM
	-- INTERFERING WITH SELECT STATEMENTS.
	SET NOCOUNT ON;
	SET FMTONLY OFF;
	SET DATEFORMAT DMY;

	-- VALIDATION -------- START


	-- VALIDATION -------- END


	-- INSERT STATEMENTS FOR PROCEDURE HERE
	BEGIN TRY
		IF NOT EXISTS
		(
			SELECT 1
				FROM [Finance].[BANK]
				WHERE [B_CODE] = @BCode
		)
		BEGIN
			SELECT
			  Message  = 'BANK not found.'
			, Success  = 'FALSE'
			, Code     = '404';
			RETURN;
		END
			DELETE FROM [Finance].[BANK]
			WHERE [B_CODE] = @BCode;
		SELECT
			  Message = 'BANK deleted successfully.'
			, Success = 'TRUE'
			, Code    = '203';
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [Finance].[Finance_Bank_Get]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 10 Jul 2026
-- DESCRIPTION  : IT WILL GET BANK DATA BY [Finance].[Finance_Bank_Get]
-- ======================================================================
CREATE   PROCEDURE [Finance].[Finance_Bank_Get]
    @BCode INT
AS
BEGIN
	-- SET NOCOUNT ON ADDED TO PREVENT EXTRA RESULT SETS FROM
	-- INTERFERING WITH SELECT STATEMENTS.
	SET NOCOUNT ON;
	SET FMTONLY OFF;
	SET DATEFORMAT DMY;

	-- VALIDATION -------- START


	-- VALIDATION -------- END


	-- INSERT STATEMENTS FOR PROCEDURE HERE
	BEGIN TRY
			SELECT [B_CODE] AS [BCode], [B_NAME] AS [BName], [B_AC_CODE] AS [BAcCode], [B_CC_ACCOUNT] AS [BCcAccount], [B_CC_LIMIT] AS [BCcLimit], [B_LOCK] AS [BLock], [B_OP_BAL] AS [BOpBal], [B_DB_CR] AS [BDbCr], [B_Cheque_Name_Top] AS [BChequeNameTop], [B_Cheque_Name_Left] AS [BChequeNameLeft], [B_Cheque_Name_Length] AS [BChequeNameLength], [B_Cheque_Date_Top] AS [BChequeDateTop], [B_Cheque_Date_Left] AS [BChequeDateLeft], [B_Cheque_Date_Length] AS [BChequeDateLength], [B_Cheque_Amt_Top] AS [BChequeAmtTop], [B_Cheque_Amt_Left] AS [BChequeAmtLeft], [B_Cheque_Amt_Length] AS [BChequeAmtLength], [B_Cheque_AmtWords_Top] AS [BChequeAmtWordsTop], [B_Cheque_AmtWords_Left] AS [BChequeAmtWordsLeft], [B_Cheque_AmtWords_Length] AS [BChequeAmtWordsLength], [b_acpayee_top] AS [BAcpayeeTop], [b_acpayee_left] AS [BAcpayeeLeft], [b_ac_payee_left] AS [BAcPayeeLeft2], [B_AcCode_top] AS [BAcCodeTop], [B_AcCode_Left] AS [BAcCodeLeft], [B_AcCode_Len] AS [BAcCodeLen], [B_Ftr1_top] AS [BFtr1Top], [B_Ftr1_Left] AS [BFtr1Left], [B_Ftr1_Len] AS [BFtr1Len], [B_Ftr2_top] AS [BFtr2Top], [B_Ftr2_Left] AS [BFtr2Left], [B_Ftr2_Len] AS [BFtr2Len], [B_Ftr3_top] AS [BFtr3Top], [B_Ftr3_Left] AS [BFtr3Left], [B_Ftr3_Len] AS [BFtr3Len], [b_Acnumber] AS [BAcnumber], [B_RTGS_DEBIT_AC_CODE] AS [BRtgsDebitAcCode], [B_Address1] AS [BAddress1], [B_Address2] AS [BAddress2], [B_Address3] AS [BAddress3], [B_CHQDATE_GAP] AS [BChqdateGap]
			FROM [Finance].[BANK]
			WHERE [B_CODE] = @BCode;
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [Finance].[Finance_Bank_GetAll]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 10 Jul 2026
-- DESCRIPTION  : IT WILL GET ALL BANK DATA 
-- ======================================================================
CREATE   PROCEDURE [Finance].[Finance_Bank_GetAll]
AS
BEGIN
	-- SET NOCOUNT ON ADDED TO PREVENT EXTRA RESULT SETS FROM
	-- INTERFERING WITH SELECT STATEMENTS.
	SET NOCOUNT ON;
	SET FMTONLY OFF;
	SET DATEFORMAT DMY;

	-- VALIDATION -------- START


	-- VALIDATION -------- END


	-- INSERT STATEMENTS FOR PROCEDURE HERE
	BEGIN TRY
			SELECT [B_CODE] AS [BCode], [B_NAME] AS [BName]
			, [B_AC_CODE] AS [BAcCode], [B_CC_ACCOUNT] AS [BCcAccount], [B_CC_LIMIT] AS [BCcLimit], [B_LOCK] AS [BLock], [B_OP_BAL] AS [BOpBal], [B_DB_CR] AS [BDbCr], [B_Cheque_Name_Top] AS [BChequeNameTop], [B_Cheque_Name_Left] AS [BChequeNameLeft], [B_Cheque_Name_Length] AS [BChequeNameLength], [B_Cheque_Date_Top] AS [BChequeDateTop], [B_Cheque_Date_Left] AS [BChequeDateLeft], [B_Cheque_Date_Length] AS [BChequeDateLength], [B_Cheque_Amt_Top] AS [BChequeAmtTop], [B_Cheque_Amt_Left] AS [BChequeAmtLeft], [B_Cheque_Amt_Length] AS [BChequeAmtLength], [B_Cheque_AmtWords_Top] AS [BChequeAmtWordsTop], [B_Cheque_AmtWords_Left] AS [BChequeAmtWordsLeft], [B_Cheque_AmtWords_Length] AS [BChequeAmtWordsLength], [b_acpayee_top] AS [BAcpayeeTop]
			, [b_acpayee_left] AS [BAcpayeeLeft], [b_ac_payee_left] AS [BAcPayeeLeft2], [B_AcCode_top] AS [BAcCodeTop], [B_AcCode_Left] AS [BAcCodeLeft], [B_AcCode_Len] AS [BAcCodeLen], [B_Ftr1_top] AS [BFtr1Top], [B_Ftr1_Left] AS [BFtr1Left], [B_Ftr1_Len] AS [BFtr1Len], [B_Ftr2_top] AS [BFtr2Top], [B_Ftr2_Left] AS [BFtr2Left], [B_Ftr2_Len] AS [BFtr2Len], [B_Ftr3_top] AS [BFtr3Top], [B_Ftr3_Left] AS [BFtr3Left], [B_Ftr3_Len] AS [BFtr3Len], [b_Acnumber] AS [BAcnumber], [B_RTGS_DEBIT_AC_CODE] AS [BRtgsDebitAcCode], [B_Address1] AS [BAddress1], [B_Address2] AS [BAddress2], [B_Address3] AS [BAddress3], [B_CHQDATE_GAP] AS [BChqdateGap]
			FROM [Finance].[BANK]
			ORDER BY [B_CODE] DESC;
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [Finance].[Finance_Bank_Insert]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 10 Jul 2026
-- DESCRIPTION  : IT WILL INSERT BANK DATA
-- ======================================================================
CREATE   PROCEDURE  [Finance].[Finance_Bank_Insert]
    @BCode INT,
    @BName NVARCHAR(80),
    @BAcCode NVARCHAR(10) = NULL,
    @BCcAccount BIT = NULL,
    @BCcLimit DECIMAL(18,4) = NULL,
    @BLock BIT = NULL,
    @BOpBal DECIMAL(18,4) = NULL,
    @BDbCr BIT = NULL,
    @BChequeNameTop INT = NULL,
    @BChequeNameLeft INT = NULL,
    @BChequeNameLength INT = NULL,
    @BChequeDateTop INT = NULL,
    @BChequeDateLeft INT = NULL,
    @BChequeDateLength INT = NULL,
    @BChequeAmtTop INT = NULL,
    @BChequeAmtLeft INT = NULL,
    @BChequeAmtLength INT = NULL,
    @BChequeAmtWordsTop INT = NULL,
    @BChequeAmtWordsLeft INT = NULL,
    @BChequeAmtWordsLength INT = NULL,
    @BAcpayeeTop INT = NULL,
    @BAcpayeeLeft INT = NULL,
    @BAcPayeeLeft2 INT = NULL,
    @BAcCodeTop INT = NULL,
    @BAcCodeLeft INT = NULL,
    @BAcCodeLen INT = NULL,
    @BFtr1Top INT = NULL,
    @BFtr1Left INT = NULL,
    @BFtr1Len INT = NULL,
    @BFtr2Top INT = NULL,
    @BFtr2Left INT = NULL,
    @BFtr2Len INT = NULL,
    @BFtr3Top INT = NULL,
    @BFtr3Left INT = NULL,
    @BFtr3Len INT = NULL,
    @BAcnumber NVARCHAR(40) = NULL,
    @BRtgsDebitAcCode NVARCHAR(40) = NULL,
    @BAddress1 NVARCHAR(100) = NULL,
    @BAddress2 NVARCHAR(100) = NULL,
    @BAddress3 NVARCHAR(100) = NULL,
    @BChqdateGap INT = NULL
AS
BEGIN
	-- SET NOCOUNT ON ADDED TO PREVENT EXTRA RESULT SETS FROM
	-- INTERFERING WITH SELECT STATEMENTS.
	SET NOCOUNT ON;
	SET FMTONLY OFF;
	SET DATEFORMAT DMY;

	-- VALIDATION -------- START


	-- VALIDATION -------- END


	-- INSERT STATEMENTS FOR PROCEDURE HERE
	BEGIN TRY
			INSERT INTO [Finance].[BANK] ([B_CODE], [B_NAME], [B_AC_CODE], [B_CC_ACCOUNT], [B_CC_LIMIT], [B_LOCK], [B_OP_BAL], [B_DB_CR], [B_Cheque_Name_Top], [B_Cheque_Name_Left], [B_Cheque_Name_Length], [B_Cheque_Date_Top], [B_Cheque_Date_Left], [B_Cheque_Date_Length], [B_Cheque_Amt_Top], [B_Cheque_Amt_Left], [B_Cheque_Amt_Length], [B_Cheque_AmtWords_Top], [B_Cheque_AmtWords_Left], [B_Cheque_AmtWords_Length], [b_acpayee_top], [b_acpayee_left], [b_ac_payee_left], [B_AcCode_top], [B_AcCode_Left], [B_AcCode_Len], [B_Ftr1_top], [B_Ftr1_Left], [B_Ftr1_Len], [B_Ftr2_top], [B_Ftr2_Left], [B_Ftr2_Len], [B_Ftr3_top], [B_Ftr3_Left], [B_Ftr3_Len], [b_Acnumber], [B_RTGS_DEBIT_AC_CODE], [B_Address1], [B_Address2], [B_Address3], [B_CHQDATE_GAP])
			VALUES (@BCode, @BName, @BAcCode, @BCcAccount, @BCcLimit, @BLock, @BOpBal, @BDbCr, @BChequeNameTop, @BChequeNameLeft, @BChequeNameLength, @BChequeDateTop, @BChequeDateLeft, @BChequeDateLength, @BChequeAmtTop, @BChequeAmtLeft, @BChequeAmtLength, @BChequeAmtWordsTop, @BChequeAmtWordsLeft, @BChequeAmtWordsLength, @BAcpayeeTop
			, @BAcpayeeLeft, @BAcPayeeLeft2, @BAcCodeTop, @BAcCodeLeft, @BAcCodeLen, @BFtr1Top, @BFtr1Left, @BFtr1Len, @BFtr2Top, @BFtr2Left, @BFtr2Len, @BFtr3Top, @BFtr3Left, @BFtr3Len, @BAcnumber, @BRtgsDebitAcCode, @BAddress1, @BAddress2, @BAddress3, @BChqdateGap);
		SELECT
			  Message = 'BANK saved successfully.'
			, Success = 'TRUE'
			, Code    = '201';
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [Finance].[Finance_Bank_Update]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 10 Jul 2026
-- DESCRIPTION  : IT WILL UPDATE BANK DATA
-- ======================================================================
CREATE   PROCEDURE [Finance].[Finance_Bank_Update]
    @BCode INT,
    @BName				 NVARCHAR(80),
    @BAcCode				 NVARCHAR(10) = NULL,
    @BCcAccount				 BIT = NULL,
    @BCcLimit				 DECIMAL(18,4) = NULL,
    @BLock				 BIT = NULL,
    @BOpBal				 DECIMAL(18,4) = NULL,
    @BDbCr				 BIT = NULL,
    @BChequeNameTop				 INT = NULL,
    @BChequeNameLeft				 INT = NULL,
    @BChequeNameLength				 INT = NULL,
    @BChequeDateTop				 INT = NULL,
    @BChequeDateLeft				 INT = NULL,
    @BChequeDateLength				 INT = NULL,
    @BChequeAmtTop				 INT = NULL,
    @BChequeAmtLeft				 INT = NULL,
    @BChequeAmtLength				 INT = NULL,
    @BChequeAmtWordsTop				 INT = NULL,
    @BChequeAmtWordsLeft				 INT = NULL,
    @BChequeAmtWordsLength				 INT = NULL,
    @BAcpayeeTop				 INT = NULL,
    @BAcpayeeLeft				 INT = NULL,
    @BAcPayeeLeft2				 INT = NULL,
    @BAcCodeTop				 INT = NULL,
    @BAcCodeLeft				 INT = NULL,
    @BAcCodeLen				 INT = NULL,
    @BFtr1Top				 INT = NULL,
    @BFtr1Left				 INT = NULL,
    @BFtr1Len				 INT = NULL,
    @BFtr2Top				 INT = NULL,
    @BFtr2Left				 INT = NULL,
    @BFtr2Len				 INT = NULL,
    @BFtr3Top				 INT = NULL,
    @BFtr3Left				 INT = NULL,
    @BFtr3Len				 INT = NULL,
    @BAcnumber				 NVARCHAR(40) = NULL,
    @BRtgsDebitAcCode				 NVARCHAR(40) = NULL,
    @BAddress1				 NVARCHAR(100) = NULL,
    @BAddress2				 NVARCHAR(100) = NULL,
    @BAddress3				 NVARCHAR(100) = NULL,
    @BChqdateGap				 INT = NULL
AS
BEGIN
	-- SET NOCOUNT ON ADDED TO PREVENT EXTRA RESULT SETS FROM
	-- INTERFERING WITH SELECT STATEMENTS.
	SET NOCOUNT ON;
	SET FMTONLY OFF;
	SET DATEFORMAT DMY;

	-- VALIDATION -------- START


	-- VALIDATION -------- END


	-- INSERT STATEMENTS FOR PROCEDURE HERE
	BEGIN TRY
		IF NOT EXISTS
		(
			SELECT 1
			FROM [Finance].[BANK]
			WHERE [B_CODE] = @BCode
		)
		BEGIN
			SELECT
			  Message  = 'BANK not found.'
			, Success  = 'FALSE'
			, Code     = '404';
			RETURN;
		END
			UPDATE [Finance].[BANK]
			SET
			[B_NAME]		 = @BName,
           [B_AC_CODE]		 = @BAcCode,
           [B_CC_ACCOUNT]		 = @BCcAccount,
           [B_CC_LIMIT]		 = @BCcLimit,
           [B_LOCK]		 = @BLock,
           [B_OP_BAL]		 = @BOpBal,
           [B_DB_CR]		 = @BDbCr,
           [B_Cheque_Name_Top]		 = @BChequeNameTop,
           [B_Cheque_Name_Left]		 = @BChequeNameLeft,
           [B_Cheque_Name_Length]		 = @BChequeNameLength,
           [B_Cheque_Date_Top]		 = @BChequeDateTop,
           [B_Cheque_Date_Left]		 = @BChequeDateLeft,
           [B_Cheque_Date_Length]		 = @BChequeDateLength,
           [B_Cheque_Amt_Top]		 = @BChequeAmtTop,
           [B_Cheque_Amt_Left]		 = @BChequeAmtLeft,
           [B_Cheque_Amt_Length]		 = @BChequeAmtLength,
           [B_Cheque_AmtWords_Top]		 = @BChequeAmtWordsTop,
           [B_Cheque_AmtWords_Left]		 = @BChequeAmtWordsLeft,
           [B_Cheque_AmtWords_Length]		 = @BChequeAmtWordsLength,
           [b_acpayee_top]		 = @BAcpayeeTop,
           [b_acpayee_left]		 = @BAcpayeeLeft,
           [b_ac_payee_left]		 = @BAcPayeeLeft2,
           [B_AcCode_top]		 = @BAcCodeTop,
           [B_AcCode_Left]		 = @BAcCodeLeft,
           [B_AcCode_Len]		 = @BAcCodeLen,
           [B_Ftr1_top]		 = @BFtr1Top,
           [B_Ftr1_Left]		 = @BFtr1Left,
           [B_Ftr1_Len]		 = @BFtr1Len,
           [B_Ftr2_top]		 = @BFtr2Top,
           [B_Ftr2_Left]		 = @BFtr2Left,
           [B_Ftr2_Len]		 = @BFtr2Len,
           [B_Ftr3_top]		 = @BFtr3Top,
           [B_Ftr3_Left]		 = @BFtr3Left,
           [B_Ftr3_Len]		 = @BFtr3Len,
           [b_Acnumber]		 = @BAcnumber,
           [B_RTGS_DEBIT_AC_CODE]		 = @BRtgsDebitAcCode,
           [B_Address1]		 = @BAddress1,
           [B_Address2]		 = @BAddress2,
           [B_Address3]		 = @BAddress3,
           [B_CHQDATE_GAP]		 = @BChqdateGap
			WHERE [B_CODE] = @BCode;
		SELECT
			  Message = 'BANK updated successfully.'
			, Success = 'TRUE'
			, Code    = '202';
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [Finance].[Finance_Bsheet_Delete]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 10 Jul 2026
-- DESCRIPTION  : IT WILL DELETE BSHEET DATA
-- ======================================================================
CREATE   PROCEDURE [Finance].[Finance_Bsheet_Delete]
	@BhCode INT
AS
BEGIN
	-- SET NOCOUNT ON ADDED TO PREVENT EXTRA RESULT SETS FROM
	-- INTERFERING WITH SELECT STATEMENTS.
	SET NOCOUNT ON;
	SET FMTONLY OFF;
	SET DATEFORMAT DMY;

	-- VALIDATION -------- START


	-- VALIDATION -------- END


	-- INSERT STATEMENTS FOR PROCEDURE HERE
	BEGIN TRY
		IF NOT EXISTS
		(
			SELECT 1
				FROM [Finance].[BSHEET]
				WHERE [BH_CODE] = @BhCode
		)
		BEGIN
			SELECT
			  Message  = 'BSHEET not found.'
			, Success  = 'FALSE'
			, Code     = '404';
			RETURN;
		END
			DELETE FROM [Finance].[BSHEET]
			WHERE [BH_CODE] = @BhCode;
		SELECT
			  Message = 'BSHEET deleted successfully.'
			, Success = 'TRUE'
			, Code    = '203';
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [Finance].[Finance_Bsheet_Get]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 10 Jul 2026
-- DESCRIPTION  : IT WILL GET BSHEET DATA BY [Finance].[Finance_Bsheet_Get]
-- ======================================================================
CREATE   PROCEDURE [Finance].[Finance_Bsheet_Get]
    @BhCode INT
AS
BEGIN
	-- SET NOCOUNT ON ADDED TO PREVENT EXTRA RESULT SETS FROM
	-- INTERFERING WITH SELECT STATEMENTS.
	SET NOCOUNT ON;
	SET FMTONLY OFF;
	SET DATEFORMAT DMY;

	-- VALIDATION -------- START


	-- VALIDATION -------- END


	-- INSERT STATEMENTS FOR PROCEDURE HERE
	BEGIN TRY
			SELECT [BH_CODE] AS [BhCode], [BH_NAME] AS [BhName], [BH_S_DATE] AS [BhSDate], [BH_E_DATE] AS [BhEDate]
			FROM [Finance].[BSHEET]
			WHERE [BH_CODE] = @BhCode;
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [Finance].[Finance_Bsheet_GetAll]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 10 Jul 2026
-- DESCRIPTION  : IT WILL GET ALL BSHEET DATA 
-- ======================================================================
CREATE   PROCEDURE [Finance].[Finance_Bsheet_GetAll]
AS
BEGIN
	-- SET NOCOUNT ON ADDED TO PREVENT EXTRA RESULT SETS FROM
	-- INTERFERING WITH SELECT STATEMENTS.
	SET NOCOUNT ON;
	SET FMTONLY OFF;
	SET DATEFORMAT DMY;

	-- VALIDATION -------- START


	-- VALIDATION -------- END


	-- INSERT STATEMENTS FOR PROCEDURE HERE
	BEGIN TRY
			SELECT [BH_CODE] AS [BhCode], [BH_NAME] AS [BhName], [BH_S_DATE] AS [BhSDate], [BH_E_DATE] AS [BhEDate]
			FROM [Finance].[BSHEET]
			ORDER BY [BH_CODE] DESC;
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [Finance].[Finance_Bsheet_Insert]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 10 Jul 2026
-- DESCRIPTION  : IT WILL INSERT BSHEET DATA
-- ======================================================================
CREATE   PROCEDURE  [Finance].[Finance_Bsheet_Insert]
    @BhCode INT,
    @BhName NVARCHAR(60),
    @BhSDate DATETIME = NULL,
    @BhEDate DATETIME = NULL
AS
BEGIN
	-- SET NOCOUNT ON ADDED TO PREVENT EXTRA RESULT SETS FROM
	-- INTERFERING WITH SELECT STATEMENTS.
	SET NOCOUNT ON;
	SET FMTONLY OFF;
	SET DATEFORMAT DMY;

	-- VALIDATION -------- START


	-- VALIDATION -------- END


	-- INSERT STATEMENTS FOR PROCEDURE HERE
	BEGIN TRY
			INSERT INTO [Finance].[BSHEET] ([BH_CODE], [BH_NAME], [BH_S_DATE], [BH_E_DATE])
			VALUES (@BhCode, @BhName, @BhSDate, @BhEDate);
		SELECT
			  Message = 'BSHEET saved successfully.'
			, Success = 'TRUE'
			, Code    = '201';
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [Finance].[Finance_Bsheet_Update]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 10 Jul 2026
-- DESCRIPTION  : IT WILL UPDATE BSHEET DATA
-- ======================================================================
CREATE   PROCEDURE [Finance].[Finance_Bsheet_Update]
    @BhCode INT,
    @BhName				 NVARCHAR(60),
    @BhSDate				 DATETIME = NULL,
    @BhEDate				 DATETIME = NULL
AS
BEGIN
	-- SET NOCOUNT ON ADDED TO PREVENT EXTRA RESULT SETS FROM
	-- INTERFERING WITH SELECT STATEMENTS.
	SET NOCOUNT ON;
	SET FMTONLY OFF;
	SET DATEFORMAT DMY;

	-- VALIDATION -------- START


	-- VALIDATION -------- END


	-- INSERT STATEMENTS FOR PROCEDURE HERE
	BEGIN TRY
		IF NOT EXISTS
		(
			SELECT 1
			FROM [Finance].[BSHEET]
			WHERE [BH_CODE] = @BhCode
		)
		BEGIN
			SELECT
			  Message  = 'BSHEET not found.'
			, Success  = 'FALSE'
			, Code     = '404';
			RETURN;
		END
			UPDATE [Finance].[BSHEET]
			SET
			[BH_NAME]		 = @BhName,
           [BH_S_DATE]		 = @BhSDate,
           [BH_E_DATE]		 = @BhEDate
			WHERE [BH_CODE] = @BhCode;
		SELECT
			  Message = 'BSHEET updated successfully.'
			, Success = 'TRUE'
			, Code    = '202';
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [Finance].[Finance_FaBlock_Delete]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 10 Jul 2026
-- DESCRIPTION  : IT WILL DELETE FA_BLOCK DATA
-- ======================================================================
CREATE   PROCEDURE [Finance].[Finance_FaBlock_Delete]
	@FbCode TINYINT
AS
BEGIN
	-- SET NOCOUNT ON ADDED TO PREVENT EXTRA RESULT SETS FROM
	-- INTERFERING WITH SELECT STATEMENTS.
	SET NOCOUNT ON;
	SET FMTONLY OFF;
	SET DATEFORMAT DMY;

	-- VALIDATION -------- START


	-- VALIDATION -------- END


	-- INSERT STATEMENTS FOR PROCEDURE HERE
	BEGIN TRY
		IF NOT EXISTS
		(
			SELECT 1
				FROM [Finance].[FA_BLOCK]
				WHERE [FB_CODE] = @FbCode
		)
		BEGIN
			SELECT
			  Message  = 'FA_BLOCK not found.'
			, Success  = 'FALSE'
			, Code     = '404';
			RETURN;
		END
			DELETE FROM [Finance].[FA_BLOCK]
			WHERE [FB_CODE] = @FbCode;
		SELECT
			  Message = 'FA_BLOCK deleted successfully.'
			, Success = 'TRUE'
			, Code    = '203';
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [Finance].[Finance_FaBlock_Get]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 10 Jul 2026
-- DESCRIPTION  : IT WILL GET FA_BLOCK DATA BY [Finance].[Finance_FaBlock_Get]
-- ======================================================================
CREATE   PROCEDURE [Finance].[Finance_FaBlock_Get]
    @FbCode TINYINT
AS
BEGIN
	-- SET NOCOUNT ON ADDED TO PREVENT EXTRA RESULT SETS FROM
	-- INTERFERING WITH SELECT STATEMENTS.
	SET NOCOUNT ON;
	SET FMTONLY OFF;
	SET DATEFORMAT DMY;

	-- VALIDATION -------- START


	-- VALIDATION -------- END


	-- INSERT STATEMENTS FOR PROCEDURE HERE
	BEGIN TRY
			SELECT [FB_CODE] AS [FbCode], [FB_NAME] AS [FbName], [FB_RATE1] AS [FbRate1], [FB_RATE2] AS [FbRate2], [FB_RATE3] AS [FbRate3], [FB_RATE4] AS [FbRate4], [FB_RATE5] AS [FbRate5]
			FROM [Finance].[FA_BLOCK]
			WHERE [FB_CODE] = @FbCode;
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [Finance].[Finance_FaBlock_GetAll]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 10 Jul 2026
-- DESCRIPTION  : IT WILL GET ALL FA_BLOCK DATA 
-- ======================================================================
CREATE   PROCEDURE [Finance].[Finance_FaBlock_GetAll]
AS
BEGIN
	-- SET NOCOUNT ON ADDED TO PREVENT EXTRA RESULT SETS FROM
	-- INTERFERING WITH SELECT STATEMENTS.
	SET NOCOUNT ON;
	SET FMTONLY OFF;
	SET DATEFORMAT DMY;

	-- VALIDATION -------- START


	-- VALIDATION -------- END


	-- INSERT STATEMENTS FOR PROCEDURE HERE
	BEGIN TRY
			SELECT [FB_CODE] AS [FbCode], [FB_NAME] AS [FbName], [FB_RATE1] AS [FbRate1], [FB_RATE2] AS [FbRate2], [FB_RATE3] AS [FbRate3], [FB_RATE4] AS [FbRate4], [FB_RATE5] AS [FbRate5]
			FROM [Finance].[FA_BLOCK]
			ORDER BY [FB_CODE] DESC;
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [Finance].[Finance_FaBlock_Insert]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 10 Jul 2026
-- DESCRIPTION  : IT WILL INSERT FA_BLOCK DATA
-- ======================================================================
CREATE   PROCEDURE  [Finance].[Finance_FaBlock_Insert]
    @FbCode TINYINT,
    @FbName NVARCHAR(60) = NULL,
    @FbRate1 DECIMAL(18,4) = NULL,
    @FbRate2 DECIMAL(18,4) = NULL,
    @FbRate3 DECIMAL(18,4) = NULL,
    @FbRate4 DECIMAL(18,4) = NULL,
    @FbRate5 DECIMAL(18,4) = NULL
AS
BEGIN
	-- SET NOCOUNT ON ADDED TO PREVENT EXTRA RESULT SETS FROM
	-- INTERFERING WITH SELECT STATEMENTS.
	SET NOCOUNT ON;
	SET FMTONLY OFF;
	SET DATEFORMAT DMY;

	-- VALIDATION -------- START


	-- VALIDATION -------- END


	-- INSERT STATEMENTS FOR PROCEDURE HERE
	BEGIN TRY
			INSERT INTO [Finance].[FA_BLOCK] ([FB_CODE], [FB_NAME], [FB_RATE1], [FB_RATE2], [FB_RATE3], [FB_RATE4], [FB_RATE5])
			VALUES (@FbCode, @FbName, @FbRate1, @FbRate2, @FbRate3, @FbRate4, @FbRate5);
		SELECT
			  Message = 'FA_BLOCK saved successfully.'
			, Success = 'TRUE'
			, Code    = '201';
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [Finance].[Finance_FaBlock_Update]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 10 Jul 2026
-- DESCRIPTION  : IT WILL UPDATE FA_BLOCK DATA
-- ======================================================================
CREATE   PROCEDURE [Finance].[Finance_FaBlock_Update]
    @FbCode TINYINT,
    @FbName				 NVARCHAR(60) = NULL,
    @FbRate1				 DECIMAL(18,4) = NULL,
    @FbRate2				 DECIMAL(18,4) = NULL,
    @FbRate3				 DECIMAL(18,4) = NULL,
    @FbRate4				 DECIMAL(18,4) = NULL,
    @FbRate5				 DECIMAL(18,4) = NULL
AS
BEGIN
	-- SET NOCOUNT ON ADDED TO PREVENT EXTRA RESULT SETS FROM
	-- INTERFERING WITH SELECT STATEMENTS.
	SET NOCOUNT ON;
	SET FMTONLY OFF;
	SET DATEFORMAT DMY;

	-- VALIDATION -------- START


	-- VALIDATION -------- END


	-- INSERT STATEMENTS FOR PROCEDURE HERE
	BEGIN TRY
		IF NOT EXISTS
		(
			SELECT 1
			FROM [Finance].[FA_BLOCK]
			WHERE [FB_CODE] = @FbCode
		)
		BEGIN
			SELECT
			  Message  = 'FA_BLOCK not found.'
			, Success  = 'FALSE'
			, Code     = '404';
			RETURN;
		END
			UPDATE [Finance].[FA_BLOCK]
			SET
			[FB_NAME]		 = @FbName,
           [FB_RATE1]		 = @FbRate1,
           [FB_RATE2]		 = @FbRate2,
           [FB_RATE3]		 = @FbRate3,
           [FB_RATE4]		 = @FbRate4,
           [FB_RATE5]		 = @FbRate5
			WHERE [FB_CODE] = @FbCode;
		SELECT
			  Message = 'FA_BLOCK updated successfully.'
			, Success = 'TRUE'
			, Code    = '202';
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [Finance].[Finance_FaLocation_Delete]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 10 Jul 2026
-- DESCRIPTION  : IT WILL DELETE FA_Location DATA
-- ======================================================================
CREATE   PROCEDURE [Finance].[Finance_FaLocation_Delete]
	@LCode TINYINT
AS
BEGIN
	-- SET NOCOUNT ON ADDED TO PREVENT EXTRA RESULT SETS FROM
	-- INTERFERING WITH SELECT STATEMENTS.
	SET NOCOUNT ON;
	SET FMTONLY OFF;
	SET DATEFORMAT DMY;

	-- VALIDATION -------- START


	-- VALIDATION -------- END


	-- INSERT STATEMENTS FOR PROCEDURE HERE
	BEGIN TRY
		IF NOT EXISTS
		(
			SELECT 1
				FROM [Finance].[FA_Location]
				WHERE [L_CODE] = @LCode
		)
		BEGIN
			SELECT
			  Message  = 'FA_Location not found.'
			, Success  = 'FALSE'
			, Code     = '404';
			RETURN;
		END
			DELETE FROM [Finance].[FA_Location]
			WHERE [L_CODE] = @LCode;
		SELECT
			  Message = 'FA_Location deleted successfully.'
			, Success = 'TRUE'
			, Code    = '203';
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [Finance].[Finance_FaLocation_Get]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 10 Jul 2026
-- DESCRIPTION  : IT WILL GET FA_Location DATA BY [Finance].[Finance_FaLocation_Get]
-- ======================================================================
CREATE   PROCEDURE [Finance].[Finance_FaLocation_Get]
    @LCode TINYINT
AS
BEGIN
	-- SET NOCOUNT ON ADDED TO PREVENT EXTRA RESULT SETS FROM
	-- INTERFERING WITH SELECT STATEMENTS.
	SET NOCOUNT ON;
	SET FMTONLY OFF;
	SET DATEFORMAT DMY;

	-- VALIDATION -------- START


	-- VALIDATION -------- END


	-- INSERT STATEMENTS FOR PROCEDURE HERE
	BEGIN TRY
			SELECT [L_CODE] AS [LCode], [L_NAME] AS [LName]
			FROM [Finance].[FA_Location]
			WHERE [L_CODE] = @LCode;
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [Finance].[Finance_FaLocation_GetAll]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 10 Jul 2026
-- DESCRIPTION  : IT WILL GET ALL FA_Location DATA 
-- ======================================================================
CREATE   PROCEDURE [Finance].[Finance_FaLocation_GetAll]
AS
BEGIN
	-- SET NOCOUNT ON ADDED TO PREVENT EXTRA RESULT SETS FROM
	-- INTERFERING WITH SELECT STATEMENTS.
	SET NOCOUNT ON;
	SET FMTONLY OFF;
	SET DATEFORMAT DMY;

	-- VALIDATION -------- START


	-- VALIDATION -------- END


	-- INSERT STATEMENTS FOR PROCEDURE HERE
	BEGIN TRY
			SELECT [L_CODE] AS [LCode], [L_NAME] AS [LName]
			FROM [Finance].[FA_Location]
			ORDER BY [L_CODE] DESC;
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [Finance].[Finance_FaLocation_Insert]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 10 Jul 2026
-- DESCRIPTION  : IT WILL INSERT FA_Location DATA
-- ======================================================================
CREATE   PROCEDURE  [Finance].[Finance_FaLocation_Insert]
    @LCode TINYINT,
    @LName NVARCHAR(100) = NULL
AS
BEGIN
	-- SET NOCOUNT ON ADDED TO PREVENT EXTRA RESULT SETS FROM
	-- INTERFERING WITH SELECT STATEMENTS.
	SET NOCOUNT ON;
	SET FMTONLY OFF;
	SET DATEFORMAT DMY;

	-- VALIDATION -------- START


	-- VALIDATION -------- END


	-- INSERT STATEMENTS FOR PROCEDURE HERE
	BEGIN TRY
			INSERT INTO [Finance].[FA_Location] ([L_CODE], [L_NAME])
			VALUES (@LCode, @LName);
		SELECT
			  Message = 'FA_Location saved successfully.'
			, Success = 'TRUE'
			, Code    = '201';
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [Finance].[Finance_FaLocation_Update]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 10 Jul 2026
-- DESCRIPTION  : IT WILL UPDATE FA_Location DATA
-- ======================================================================
CREATE   PROCEDURE [Finance].[Finance_FaLocation_Update]
    @LCode TINYINT,
    @LName				 NVARCHAR(100) = NULL
AS
BEGIN
	-- SET NOCOUNT ON ADDED TO PREVENT EXTRA RESULT SETS FROM
	-- INTERFERING WITH SELECT STATEMENTS.
	SET NOCOUNT ON;
	SET FMTONLY OFF;
	SET DATEFORMAT DMY;

	-- VALIDATION -------- START


	-- VALIDATION -------- END


	-- INSERT STATEMENTS FOR PROCEDURE HERE
	BEGIN TRY
		IF NOT EXISTS
		(
			SELECT 1
			FROM [Finance].[FA_Location]
			WHERE [L_CODE] = @LCode
		)
		BEGIN
			SELECT
			  Message  = 'FA_Location not found.'
			, Success  = 'FALSE'
			, Code     = '404';
			RETURN;
		END
			UPDATE [Finance].[FA_Location]
			SET
			[L_NAME]		 = @LName
			WHERE [L_CODE] = @LCode;
		SELECT
			  Message = 'FA_Location updated successfully.'
			, Success = 'TRUE'
			, Code    = '202';
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [Finance].[Finance_Narrations_Delete]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 10 Jul 2026
-- DESCRIPTION  : IT WILL DELETE NARRATIONS DATA
-- ======================================================================
CREATE   PROCEDURE [Finance].[Finance_Narrations_Delete]
	@NCode INT
AS
BEGIN
	-- SET NOCOUNT ON ADDED TO PREVENT EXTRA RESULT SETS FROM
	-- INTERFERING WITH SELECT STATEMENTS.
	SET NOCOUNT ON;
	SET FMTONLY OFF;
	SET DATEFORMAT DMY;

	-- VALIDATION -------- START


	-- VALIDATION -------- END


	-- INSERT STATEMENTS FOR PROCEDURE HERE
	BEGIN TRY
		IF NOT EXISTS
		(
			SELECT 1
				FROM [Finance].[NARRATIONS]
				WHERE [N_CODE] = @NCode
		)
		BEGIN
			SELECT
			  Message  = 'NARRATIONS not found.'
			, Success  = 'FALSE'
			, Code     = '404';
			RETURN;
		END
			DELETE FROM [Finance].[NARRATIONS]
			WHERE [N_CODE] = @NCode;
		SELECT
			  Message = 'NARRATIONS deleted successfully.'
			, Success = 'TRUE'
			, Code    = '203';
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [Finance].[Finance_Narrations_Get]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 10 Jul 2026
-- DESCRIPTION  : IT WILL GET NARRATIONS DATA BY [Finance].[Finance_Narrations_Get]
-- ======================================================================
CREATE   PROCEDURE [Finance].[Finance_Narrations_Get]
    @NCode INT
AS
BEGIN
	-- SET NOCOUNT ON ADDED TO PREVENT EXTRA RESULT SETS FROM
	-- INTERFERING WITH SELECT STATEMENTS.
	SET NOCOUNT ON;
	SET FMTONLY OFF;
	SET DATEFORMAT DMY;

	-- VALIDATION -------- START


	-- VALIDATION -------- END


	-- INSERT STATEMENTS FOR PROCEDURE HERE
	BEGIN TRY
			SELECT [N_CODE] AS [NCode], [N_AC_CODE] AS [NAcCode], [N_C_DETAIL] AS [NCDetail], [N_C_CODE] AS [NCCode], [N_TEXT1] AS [NText1], [N_TEXT2] AS [NText2], [N_TEXT3] AS [NText3], [N_DB_CR] AS [NDbCr], [n_op_bal] AS [NOpBal], [n_op_qty] AS [NOpQty], [N_ESTIMATE] AS [NEstimate]
			FROM [Finance].[NARRATIONS]
			WHERE [N_CODE] = @NCode;
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [Finance].[Finance_Narrations_GetAll]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 10 Jul 2026
-- DESCRIPTION  : IT WILL GET ALL NARRATIONS DATA 
-- ======================================================================
CREATE   PROCEDURE [Finance].[Finance_Narrations_GetAll]
AS
BEGIN
	-- SET NOCOUNT ON ADDED TO PREVENT EXTRA RESULT SETS FROM
	-- INTERFERING WITH SELECT STATEMENTS.
	SET NOCOUNT ON;
	SET FMTONLY OFF;
	SET DATEFORMAT DMY;

	-- VALIDATION -------- START


	-- VALIDATION -------- END


	-- INSERT STATEMENTS FOR PROCEDURE HERE
	BEGIN TRY
			SELECT [N_CODE] AS [NCode], [N_AC_CODE] AS [NAcCode], [N_C_DETAIL] AS [NCDetail], [N_C_CODE] AS [NCCode], [N_TEXT1] AS [NText1], [N_TEXT2] AS [NText2], [N_TEXT3] AS [NText3], [N_DB_CR] AS [NDbCr], [n_op_bal] AS [NOpBal], [n_op_qty] AS [NOpQty], [N_ESTIMATE] AS [NEstimate]
			FROM [Finance].[NARRATIONS]
			ORDER BY [N_CODE] DESC;
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [Finance].[Finance_Narrations_Insert]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 10 Jul 2026
-- DESCRIPTION  : IT WILL INSERT NARRATIONS DATA
-- ======================================================================
CREATE   PROCEDURE  [Finance].[Finance_Narrations_Insert]
    @NCode INT,
    @NAcCode NVARCHAR(10) = NULL,
    @NCDetail NVARCHAR(6) = NULL,
    @NCCode SMALLINT = NULL,
    @NText1 NVARCHAR(100) = NULL,
    @NText2 NVARCHAR(100) = NULL,
    @NText3 NVARCHAR(100) = NULL,
    @NDbCr BIT = NULL,
    @NOpBal DECIMAL(18,4) = NULL,
    @NOpQty DECIMAL(18,4) = NULL,
    @NEstimate DECIMAL(18,4) = NULL
AS
BEGIN
	-- SET NOCOUNT ON ADDED TO PREVENT EXTRA RESULT SETS FROM
	-- INTERFERING WITH SELECT STATEMENTS.
	SET NOCOUNT ON;
	SET FMTONLY OFF;
	SET DATEFORMAT DMY;

	-- VALIDATION -------- START


	-- VALIDATION -------- END


	-- INSERT STATEMENTS FOR PROCEDURE HERE
	BEGIN TRY
			INSERT INTO [Finance].[NARRATIONS] ([N_CODE], [N_AC_CODE], [N_C_DETAIL], [N_C_CODE], [N_TEXT1], [N_TEXT2], [N_TEXT3], [N_DB_CR], [n_op_bal], [n_op_qty], [N_ESTIMATE])
			VALUES (@NCode, @NAcCode, @NCDetail, @NCCode, @NText1, @NText2, @NText3, @NDbCr, @NOpBal, @NOpQty, @NEstimate);
		SELECT
			  Message = 'NARRATIONS saved successfully.'
			, Success = 'TRUE'
			, Code    = '201';
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [Finance].[Finance_Narrations_Update]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 10 Jul 2026
-- DESCRIPTION  : IT WILL UPDATE NARRATIONS DATA
-- ======================================================================
CREATE   PROCEDURE [Finance].[Finance_Narrations_Update]
    @NCode INT,
    @NAcCode				 NVARCHAR(10) = NULL,
    @NCDetail				 NVARCHAR(6) = NULL,
    @NCCode				 SMALLINT = NULL,
    @NText1				 NVARCHAR(100) = NULL,
    @NText2				 NVARCHAR(100) = NULL,
    @NText3				 NVARCHAR(100) = NULL,
    @NDbCr				 BIT = NULL,
    @NOpBal				 DECIMAL(18,4) = NULL,
    @NOpQty				 DECIMAL(18,4) = NULL,
    @NEstimate				 DECIMAL(18,4) = NULL
AS
BEGIN
	-- SET NOCOUNT ON ADDED TO PREVENT EXTRA RESULT SETS FROM
	-- INTERFERING WITH SELECT STATEMENTS.
	SET NOCOUNT ON;
	SET FMTONLY OFF;
	SET DATEFORMAT DMY;

	-- VALIDATION -------- START


	-- VALIDATION -------- END


	-- INSERT STATEMENTS FOR PROCEDURE HERE
	BEGIN TRY
		IF NOT EXISTS
		(
			SELECT 1
			FROM [Finance].[NARRATIONS]
			WHERE [N_CODE] = @NCode
		)
		BEGIN
			SELECT
			  Message  = 'NARRATIONS not found.'
			, Success  = 'FALSE'
			, Code     = '404';
			RETURN;
		END
			UPDATE [Finance].[NARRATIONS]
			SET
			[N_AC_CODE]		 = @NAcCode,
           [N_C_DETAIL]		 = @NCDetail,
           [N_C_CODE]		 = @NCCode,
           [N_TEXT1]		 = @NText1,
           [N_TEXT2]		 = @NText2,
           [N_TEXT3]		 = @NText3,
           [N_DB_CR]		 = @NDbCr,
           [n_op_bal]		 = @NOpBal,
           [n_op_qty]		 = @NOpQty,
           [N_ESTIMATE]		 = @NEstimate
			WHERE [N_CODE] = @NCode;
		SELECT
			  Message = 'NARRATIONS updated successfully.'
			, Success = 'TRUE'
			, Code    = '202';
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [Finance].[Finance_PartyType_Delete]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 10 Jul 2026
-- DESCRIPTION  : IT WILL DELETE PARTY_TYPE DATA
-- ======================================================================
CREATE   PROCEDURE [Finance].[Finance_PartyType_Delete]
	@PtCode NVARCHAR(2)
AS
BEGIN
	-- SET NOCOUNT ON ADDED TO PREVENT EXTRA RESULT SETS FROM
	-- INTERFERING WITH SELECT STATEMENTS.
	SET NOCOUNT ON;
	SET FMTONLY OFF;
	SET DATEFORMAT DMY;

	-- VALIDATION -------- START


	-- VALIDATION -------- END


	-- INSERT STATEMENTS FOR PROCEDURE HERE
	BEGIN TRY
		IF NOT EXISTS
		(
			SELECT 1
				FROM [Finance].[PARTY_TYPE]
				WHERE [PT_CODE] = @PtCode
		)
		BEGIN
			SELECT
			  Message  = 'PARTY_TYPE not found.'
			, Success  = 'FALSE'
			, Code     = '404';
			RETURN;
		END
			DELETE FROM [Finance].[PARTY_TYPE]
			WHERE [PT_CODE] = @PtCode;
		SELECT
			  Message = 'PARTY_TYPE deleted successfully.'
			, Success = 'TRUE'
			, Code    = '203';
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [Finance].[Finance_PartyType_Get]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 10 Jul 2026
-- DESCRIPTION  : IT WILL GET PARTY_TYPE DATA BY [Finance].[Finance_PartyType_Get]
-- ======================================================================
CREATE   PROCEDURE [Finance].[Finance_PartyType_Get]
    @PtCode NVARCHAR(2)
AS
BEGIN
	-- SET NOCOUNT ON ADDED TO PREVENT EXTRA RESULT SETS FROM
	-- INTERFERING WITH SELECT STATEMENTS.
	SET NOCOUNT ON;
	SET FMTONLY OFF;
	SET DATEFORMAT DMY;

	-- VALIDATION -------- START


	-- VALIDATION -------- END


	-- INSERT STATEMENTS FOR PROCEDURE HERE
	BEGIN TRY
			SELECT [PT_CODE] AS [PtCode], [PT_NAME] AS [PtName], [PT_C_TDS] AS [PtCTds], [PT_I_TDS] AS [PtITds], [PT_C_SC] AS [PtCSc], [PT_I_SC] AS [PtISc], [PT_TAX_DEDUCTION_ACCOUNT] AS [PtTaxDeductionAccount], [PT_C_EC] AS [PtCEc], [PT_I_EC] AS [PtIEc], [PT_SECTION] AS [PtSection], [PT_C_SH_EDUCATION_CESS] AS [PtCShEducationCess], [PT_I_SH_EDUCATION_CESS] AS [PtIShEducationCess]
			FROM [Finance].[PARTY_TYPE]
			WHERE [PT_CODE] = @PtCode;
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [Finance].[Finance_PartyType_GetAll]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 10 Jul 2026
-- DESCRIPTION  : IT WILL GET ALL PARTY_TYPE DATA 
-- ======================================================================
CREATE   PROCEDURE [Finance].[Finance_PartyType_GetAll]
AS
BEGIN
	-- SET NOCOUNT ON ADDED TO PREVENT EXTRA RESULT SETS FROM
	-- INTERFERING WITH SELECT STATEMENTS.
	SET NOCOUNT ON;
	SET FMTONLY OFF;
	SET DATEFORMAT DMY;

	-- VALIDATION -------- START


	-- VALIDATION -------- END


	-- INSERT STATEMENTS FOR PROCEDURE HERE
	BEGIN TRY
			SELECT [PT_CODE] AS [PtCode], [PT_NAME] AS [PtName], [PT_C_TDS] AS [PtCTds], [PT_I_TDS] AS [PtITds], [PT_C_SC] AS [PtCSc], [PT_I_SC] AS [PtISc], [PT_TAX_DEDUCTION_ACCOUNT] AS [PtTaxDeductionAccount], [PT_C_EC] AS [PtCEc], [PT_I_EC] AS [PtIEc], [PT_SECTION] AS [PtSection], [PT_C_SH_EDUCATION_CESS] AS [PtCShEducationCess], [PT_I_SH_EDUCATION_CESS] AS [PtIShEducationCess]
			FROM [Finance].[PARTY_TYPE]
			ORDER BY [PT_CODE] DESC;
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [Finance].[Finance_PartyType_Insert]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 10 Jul 2026
-- DESCRIPTION  : IT WILL INSERT PARTY_TYPE DATA
-- ======================================================================
CREATE   PROCEDURE  [Finance].[Finance_PartyType_Insert]
    @PtCode NVARCHAR(2),
    @PtName NVARCHAR(60),
    @PtCTds DECIMAL(18,4) = NULL,
    @PtITds DECIMAL(18,4) = NULL,
    @PtCSc DECIMAL(18,4) = NULL,
    @PtISc DECIMAL(18,4) = NULL,
    @PtTaxDeductionAccount NVARCHAR(50) = NULL,
    @PtCEc DECIMAL(18,4) = NULL,
    @PtIEc DECIMAL(18,4) = NULL,
    @PtSection NVARCHAR(20) = NULL,
    @PtCShEducationCess DECIMAL(18,4) = NULL,
    @PtIShEducationCess DECIMAL(18,4) = NULL
AS
BEGIN
	-- SET NOCOUNT ON ADDED TO PREVENT EXTRA RESULT SETS FROM
	-- INTERFERING WITH SELECT STATEMENTS.
	SET NOCOUNT ON;
	SET FMTONLY OFF;
	SET DATEFORMAT DMY;

	-- VALIDATION -------- START


	-- VALIDATION -------- END


	-- INSERT STATEMENTS FOR PROCEDURE HERE
	BEGIN TRY
			INSERT INTO [Finance].[PARTY_TYPE] ([PT_CODE], [PT_NAME], [PT_C_TDS], [PT_I_TDS], [PT_C_SC], [PT_I_SC], [PT_TAX_DEDUCTION_ACCOUNT], [PT_C_EC], [PT_I_EC], [PT_SECTION], [PT_C_SH_EDUCATION_CESS], [PT_I_SH_EDUCATION_CESS])
			VALUES (@PtCode, @PtName, @PtCTds, @PtITds, @PtCSc, @PtISc, @PtTaxDeductionAccount, @PtCEc, @PtIEc, @PtSection, @PtCShEducationCess, @PtIShEducationCess);
		SELECT
			  Message = 'PARTY_TYPE saved successfully.'
			, Success = 'TRUE'
			, Code    = '201';
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [Finance].[Finance_PartyType_Update]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 10 Jul 2026
-- DESCRIPTION  : IT WILL UPDATE PARTY_TYPE DATA
-- ======================================================================
CREATE   PROCEDURE [Finance].[Finance_PartyType_Update]
    @PtCode NVARCHAR(2),
    @PtName				 NVARCHAR(60),
    @PtCTds				 DECIMAL(18,4) = NULL,
    @PtITds				 DECIMAL(18,4) = NULL,
    @PtCSc				 DECIMAL(18,4) = NULL,
    @PtISc				 DECIMAL(18,4) = NULL,
    @PtTaxDeductionAccount				 NVARCHAR(50) = NULL,
    @PtCEc				 DECIMAL(18,4) = NULL,
    @PtIEc				 DECIMAL(18,4) = NULL,
    @PtSection				 NVARCHAR(20) = NULL,
    @PtCShEducationCess				 DECIMAL(18,4) = NULL,
    @PtIShEducationCess				 DECIMAL(18,4) = NULL
AS
BEGIN
	-- SET NOCOUNT ON ADDED TO PREVENT EXTRA RESULT SETS FROM
	-- INTERFERING WITH SELECT STATEMENTS.
	SET NOCOUNT ON;
	SET FMTONLY OFF;
	SET DATEFORMAT DMY;

	-- VALIDATION -------- START


	-- VALIDATION -------- END


	-- INSERT STATEMENTS FOR PROCEDURE HERE
	BEGIN TRY
		IF NOT EXISTS
		(
			SELECT 1
			FROM [Finance].[PARTY_TYPE]
			WHERE [PT_CODE] = @PtCode
		)
		BEGIN
			SELECT
			  Message  = 'PARTY_TYPE not found.'
			, Success  = 'FALSE'
			, Code     = '404';
			RETURN;
		END
			UPDATE [Finance].[PARTY_TYPE]
			SET
			[PT_NAME]		 = @PtName,
           [PT_C_TDS]		 = @PtCTds,
           [PT_I_TDS]		 = @PtITds,
           [PT_C_SC]		 = @PtCSc,
           [PT_I_SC]		 = @PtISc,
           [PT_TAX_DEDUCTION_ACCOUNT]		 = @PtTaxDeductionAccount,
           [PT_C_EC]		 = @PtCEc,
           [PT_I_EC]		 = @PtIEc,
           [PT_SECTION]		 = @PtSection,
           [PT_C_SH_EDUCATION_CESS]		 = @PtCShEducationCess,
           [PT_I_SH_EDUCATION_CESS]		 = @PtIShEducationCess
			WHERE [PT_CODE] = @PtCode;
		SELECT
			  Message = 'PARTY_TYPE updated successfully.'
			, Success = 'TRUE'
			, Code    = '202';
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [Finance].[Finance_TransactionType_Delete]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 10 Jul 2026
-- DESCRIPTION  : IT WILL DELETE TRANSACTION_TYPE DATA
-- ======================================================================
CREATE   PROCEDURE [Finance].[Finance_TransactionType_Delete]
	@TtCode INT
AS
BEGIN
	-- SET NOCOUNT ON ADDED TO PREVENT EXTRA RESULT SETS FROM
	-- INTERFERING WITH SELECT STATEMENTS.
	SET NOCOUNT ON;
	SET FMTONLY OFF;
	SET DATEFORMAT DMY;

	-- VALIDATION -------- START


	-- VALIDATION -------- END


	-- INSERT STATEMENTS FOR PROCEDURE HERE
	BEGIN TRY
		IF NOT EXISTS
		(
			SELECT 1
				FROM [Finance].[TRANSACTION_TYPE]
				WHERE [TT_CODE] = @TtCode
		)
		BEGIN
			SELECT
			  Message  = 'TRANSACTION_TYPE not found.'
			, Success  = 'FALSE'
			, Code     = '404';
			RETURN;
		END
			DELETE FROM [Finance].[TRANSACTION_TYPE]
			WHERE [TT_CODE] = @TtCode;
		SELECT
			  Message = 'TRANSACTION_TYPE deleted successfully.'
			, Success = 'TRUE'
			, Code    = '203';
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [Finance].[Finance_TransactionType_Get]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 10 Jul 2026
-- DESCRIPTION  : IT WILL GET TRANSACTION_TYPE DATA BY [Finance].[Finance_TransactionType_Get]
-- ======================================================================
CREATE   PROCEDURE [Finance].[Finance_TransactionType_Get]
    @TtCode INT
AS
BEGIN
	-- SET NOCOUNT ON ADDED TO PREVENT EXTRA RESULT SETS FROM
	-- INTERFERING WITH SELECT STATEMENTS.
	SET NOCOUNT ON;
	SET FMTONLY OFF;
	SET DATEFORMAT DMY;

	-- VALIDATION -------- START


	-- VALIDATION -------- END


	-- INSERT STATEMENTS FOR PROCEDURE HERE
	BEGIN TRY
			SELECT [TT_CODE] AS [TtCode], [TT_NAME] AS [TtName], [TT_VCH_TYPE] AS [TtVchType], [TT_PYMT_RECPT] AS [TtPymtRecpt]
			FROM [Finance].[TRANSACTION_TYPE]
			WHERE [TT_CODE] = @TtCode;
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [Finance].[Finance_TransactionType_GetAll]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 10 Jul 2026
-- DESCRIPTION  : IT WILL GET ALL TRANSACTION_TYPE DATA 
-- ======================================================================
CREATE   PROCEDURE [Finance].[Finance_TransactionType_GetAll]
AS
BEGIN
	-- SET NOCOUNT ON ADDED TO PREVENT EXTRA RESULT SETS FROM
	-- INTERFERING WITH SELECT STATEMENTS.
	SET NOCOUNT ON;
	SET FMTONLY OFF;
	SET DATEFORMAT DMY;

	-- VALIDATION -------- START


	-- VALIDATION -------- END


	-- INSERT STATEMENTS FOR PROCEDURE HERE
	BEGIN TRY
			SELECT [TT_CODE] AS [TtCode], [TT_NAME] AS [TtName], [TT_VCH_TYPE] AS [TtVchType], [TT_PYMT_RECPT] AS [TtPymtRecpt]
			FROM [Finance].[TRANSACTION_TYPE]
			ORDER BY [TT_CODE] DESC;
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [Finance].[Finance_TransactionType_Insert]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 10 Jul 2026
-- DESCRIPTION  : IT WILL INSERT TRANSACTION_TYPE DATA
-- ======================================================================
CREATE   PROCEDURE  [Finance].[Finance_TransactionType_Insert]
    @TtCode INT,
    @TtName NVARCHAR(60),
    @TtVchType NVARCHAR(4),
    @TtPymtRecpt BIT = NULL
AS
BEGIN
	-- SET NOCOUNT ON ADDED TO PREVENT EXTRA RESULT SETS FROM
	-- INTERFERING WITH SELECT STATEMENTS.
	SET NOCOUNT ON;
	SET FMTONLY OFF;
	SET DATEFORMAT DMY;

	-- VALIDATION -------- START


	-- VALIDATION -------- END


	-- INSERT STATEMENTS FOR PROCEDURE HERE
	BEGIN TRY
			INSERT INTO [Finance].[TRANSACTION_TYPE] ([TT_CODE], [TT_NAME], [TT_VCH_TYPE], [TT_PYMT_RECPT])
			VALUES (@TtCode, @TtName, @TtVchType, @TtPymtRecpt);
		SELECT
			  Message = 'TRANSACTION_TYPE saved successfully.'
			, Success = 'TRUE'
			, Code    = '201';
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [Finance].[Finance_TransactionType_Update]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 10 Jul 2026
-- DESCRIPTION  : IT WILL UPDATE TRANSACTION_TYPE DATA
-- ======================================================================
CREATE   PROCEDURE [Finance].[Finance_TransactionType_Update]
    @TtCode INT,
    @TtName				 NVARCHAR(60),
    @TtVchType				 NVARCHAR(4),
    @TtPymtRecpt				 BIT = NULL
AS
BEGIN
	-- SET NOCOUNT ON ADDED TO PREVENT EXTRA RESULT SETS FROM
	-- INTERFERING WITH SELECT STATEMENTS.
	SET NOCOUNT ON;
	SET FMTONLY OFF;
	SET DATEFORMAT DMY;

	-- VALIDATION -------- START


	-- VALIDATION -------- END


	-- INSERT STATEMENTS FOR PROCEDURE HERE
	BEGIN TRY
		IF NOT EXISTS
		(
			SELECT 1
			FROM [Finance].[TRANSACTION_TYPE]
			WHERE [TT_CODE] = @TtCode
		)
		BEGIN
			SELECT
			  Message  = 'TRANSACTION_TYPE not found.'
			, Success  = 'FALSE'
			, Code     = '404';
			RETURN;
		END
			UPDATE [Finance].[TRANSACTION_TYPE]
			SET
			[TT_NAME]		 = @TtName,
           [TT_VCH_TYPE]		 = @TtVchType,
           [TT_PYMT_RECPT]		 = @TtPymtRecpt
			WHERE [TT_CODE] = @TtCode;
		SELECT
			  Message = 'TRANSACTION_TYPE updated successfully.'
			, Success = 'TRUE'
			, Code    = '202';
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [Finance].[Finance_VoucherType_Delete]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 10 Jul 2026
-- DESCRIPTION  : IT WILL DELETE VOUCHER_TYPE DATA
-- ======================================================================
CREATE   PROCEDURE [Finance].[Finance_VoucherType_Delete]
	@VtCode NVARCHAR(4)
AS
BEGIN
	-- SET NOCOUNT ON ADDED TO PREVENT EXTRA RESULT SETS FROM
	-- INTERFERING WITH SELECT STATEMENTS.
	SET NOCOUNT ON;
	SET FMTONLY OFF;
	SET DATEFORMAT DMY;

	-- VALIDATION -------- START


	-- VALIDATION -------- END


	-- INSERT STATEMENTS FOR PROCEDURE HERE
	BEGIN TRY
		IF NOT EXISTS
		(
			SELECT 1
				FROM [Finance].[VOUCHER_TYPE]
				WHERE [VT_CODE] = @VtCode
		)
		BEGIN
			SELECT
			  Message  = 'VOUCHER_TYPE not found.'
			, Success  = 'FALSE'
			, Code     = '404';
			RETURN;
		END
			DELETE FROM [Finance].[VOUCHER_TYPE]
			WHERE [VT_CODE] = @VtCode;
		SELECT
			  Message = 'VOUCHER_TYPE deleted successfully.'
			, Success = 'TRUE'
			, Code    = '203';
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [Finance].[Finance_VoucherType_Get]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 10 Jul 2026
-- DESCRIPTION  : IT WILL GET VOUCHER_TYPE DATA BY [Finance].[Finance_VoucherType_Get]
-- ======================================================================
CREATE   PROCEDURE [Finance].[Finance_VoucherType_Get]
    @VtCode NVARCHAR(4)
AS
BEGIN
	-- SET NOCOUNT ON ADDED TO PREVENT EXTRA RESULT SETS FROM
	-- INTERFERING WITH SELECT STATEMENTS.
	SET NOCOUNT ON;
	SET FMTONLY OFF;
	SET DATEFORMAT DMY;

	-- VALIDATION -------- START


	-- VALIDATION -------- END


	-- INSERT STATEMENTS FOR PROCEDURE HERE
	BEGIN TRY
			SELECT [VT_CODE] AS [VtCode], [VT_NAME] AS [VtName], [VT_L_NUMBER] AS [VtLNumber], [VT_NATURE] AS [VtNature], [VT_MONTHLY_NUMBER] AS [VtMonthlyNumber], [VT_DATEWISE_NUMBER] AS [VtDatewiseNumber]
			FROM [Finance].[VOUCHER_TYPE]
			WHERE [VT_CODE] = @VtCode;
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [Finance].[Finance_VoucherType_GetAll]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 10 Jul 2026
-- DESCRIPTION  : IT WILL GET ALL VOUCHER_TYPE DATA 
-- ======================================================================
CREATE   PROCEDURE [Finance].[Finance_VoucherType_GetAll]
AS
BEGIN
	-- SET NOCOUNT ON ADDED TO PREVENT EXTRA RESULT SETS FROM
	-- INTERFERING WITH SELECT STATEMENTS.
	SET NOCOUNT ON;
	SET FMTONLY OFF;
	SET DATEFORMAT DMY;

	-- VALIDATION -------- START


	-- VALIDATION -------- END


	-- INSERT STATEMENTS FOR PROCEDURE HERE
	BEGIN TRY
			SELECT [VT_CODE] AS [VtCode], [VT_NAME] AS [VtName], [VT_L_NUMBER] AS [VtLNumber], [VT_NATURE] AS [VtNature], [VT_MONTHLY_NUMBER] AS [VtMonthlyNumber], [VT_DATEWISE_NUMBER] AS [VtDatewiseNumber]
			FROM [Finance].[VOUCHER_TYPE]
			ORDER BY [VT_CODE] DESC;
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [Finance].[Finance_VoucherType_Insert]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 10 Jul 2026
-- DESCRIPTION  : IT WILL INSERT VOUCHER_TYPE DATA
-- ======================================================================
CREATE   PROCEDURE  [Finance].[Finance_VoucherType_Insert]
    @VtCode NVARCHAR(4),
    @VtName NVARCHAR(60),
    @VtLNumber INT = NULL,
    @VtNature TINYINT = NULL,
    @VtMonthlyNumber BIT = NULL,
    @VtDatewiseNumber BIT = NULL
AS
BEGIN
	-- SET NOCOUNT ON ADDED TO PREVENT EXTRA RESULT SETS FROM
	-- INTERFERING WITH SELECT STATEMENTS.
	SET NOCOUNT ON;
	SET FMTONLY OFF;
	SET DATEFORMAT DMY;

	-- VALIDATION -------- START


	-- VALIDATION -------- END


	-- INSERT STATEMENTS FOR PROCEDURE HERE
	BEGIN TRY
			INSERT INTO [Finance].[VOUCHER_TYPE] ([VT_CODE], [VT_NAME], [VT_L_NUMBER], [VT_NATURE], [VT_MONTHLY_NUMBER], [VT_DATEWISE_NUMBER])
			VALUES (@VtCode, @VtName, @VtLNumber, @VtNature, @VtMonthlyNumber, @VtDatewiseNumber);
		SELECT
			  Message = 'VOUCHER_TYPE saved successfully.'
			, Success = 'TRUE'
			, Code    = '201';
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [Finance].[Finance_VoucherType_Update]    Script Date: 13/07/2026 11:15:30 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 10 Jul 2026
-- DESCRIPTION  : IT WILL UPDATE VOUCHER_TYPE DATA
-- ======================================================================
CREATE   PROCEDURE [Finance].[Finance_VoucherType_Update]
    @VtCode NVARCHAR(4),
    @VtName				 NVARCHAR(60),
    @VtLNumber				 INT = NULL,
    @VtNature				 TINYINT = NULL,
    @VtMonthlyNumber				 BIT = NULL,
    @VtDatewiseNumber				 BIT = NULL
AS
BEGIN
	-- SET NOCOUNT ON ADDED TO PREVENT EXTRA RESULT SETS FROM
	-- INTERFERING WITH SELECT STATEMENTS.
	SET NOCOUNT ON;
	SET FMTONLY OFF;
	SET DATEFORMAT DMY;

	-- VALIDATION -------- START


	-- VALIDATION -------- END


	-- INSERT STATEMENTS FOR PROCEDURE HERE
	BEGIN TRY
		IF NOT EXISTS
		(
			SELECT 1
			FROM [Finance].[VOUCHER_TYPE]
			WHERE [VT_CODE] = @VtCode
		)
		BEGIN
			SELECT
			  Message  = 'VOUCHER_TYPE not found.'
			, Success  = 'FALSE'
			, Code     = '404';
			RETURN;
		END
			UPDATE [Finance].[VOUCHER_TYPE]
			SET
			[VT_NAME]		 = @VtName,
           [VT_L_NUMBER]		 = @VtLNumber,
           [VT_NATURE]		 = @VtNature,
           [VT_MONTHLY_NUMBER]		 = @VtMonthlyNumber,
           [VT_DATEWISE_NUMBER]		 = @VtDatewiseNumber
			WHERE [VT_CODE] = @VtCode;
		SELECT
			  Message = 'VOUCHER_TYPE updated successfully.'
			, Success = 'TRUE'
			, Code    = '202';
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
