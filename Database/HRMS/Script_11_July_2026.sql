USE [DigisureERP]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Shift_Update]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_Shift_Update]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_Shift_Update]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Shift_Insert]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_Shift_Insert]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_Shift_Insert]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Shift_GetAll]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_Shift_GetAll]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_Shift_GetAll]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Shift_Get]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_Shift_Get]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_Shift_Get]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Shift_Delete]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_Shift_Delete]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_Shift_Delete]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_SHeads_Update]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_SHeads_Update]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_SHeads_Update]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_SHeads_Insert]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_SHeads_Insert]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_SHeads_Insert]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_SHeads_GetAll]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_SHeads_GetAll]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_SHeads_GetAll]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_SHeads_Get]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_SHeads_Get]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_SHeads_Get]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_SHeads_Delete]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_SHeads_Delete]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_SHeads_Delete]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Section_Update]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_Section_Update]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_Section_Update]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Section_Insert]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_Section_Insert]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_Section_Insert]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Section_GetAll]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_Section_GetAll]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_Section_GetAll]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Section_Get]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_Section_Get]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_Section_Get]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Section_Delete]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_Section_Delete]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_Section_Delete]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_PrintSalaryHeads_Update]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_PrintSalaryHeads_Update]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_PrintSalaryHeads_Update]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_PrintSalaryHeads_Insert]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_PrintSalaryHeads_Insert]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_PrintSalaryHeads_Insert]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_PrintSalaryHeads_GetAll]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_PrintSalaryHeads_GetAll]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_PrintSalaryHeads_GetAll]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_PrintSalaryHeads_Get]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_PrintSalaryHeads_Get]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_PrintSalaryHeads_Get]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_PrintSalaryHeads_Delete]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_PrintSalaryHeads_Delete]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_PrintSalaryHeads_Delete]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_MiscMaster_Update]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_MiscMaster_Update]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_MiscMaster_Update]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_MiscMaster_Insert]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_MiscMaster_Insert]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_MiscMaster_Insert]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_MiscMaster_GetAll]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_MiscMaster_GetAll]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_MiscMaster_GetAll]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_MiscMaster_Get]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_MiscMaster_Get]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_MiscMaster_Get]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_MiscMaster_Delete]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_MiscMaster_Delete]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_MiscMaster_Delete]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Location_Update]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_Location_Update]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_Location_Update]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Location_Insert]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_Location_Insert]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_Location_Insert]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Location_GetAll]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_Location_GetAll]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_Location_GetAll]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Location_Get]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_Location_Get]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_Location_Get]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Location_Delete]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_Location_Delete]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_Location_Delete]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_LoanType_Update]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_LoanType_Update]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_LoanType_Update]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_LoanType_Insert]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_LoanType_Insert]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_LoanType_Insert]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_LoanType_GetAll]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_LoanType_GetAll]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_LoanType_GetAll]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_LoanType_Get]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_LoanType_Get]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_LoanType_Get]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_LoanType_Delete]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_LoanType_Delete]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_LoanType_Delete]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_LHeads_Update]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_LHeads_Update]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_LHeads_Update]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_LHeads_Insert]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_LHeads_Insert]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_LHeads_Insert]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_LHeads_GetAll]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_LHeads_GetAll]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_LHeads_GetAll]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_LHeads_Get]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_LHeads_Get]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_LHeads_Get]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_LHeads_Delete]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_LHeads_Delete]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_LHeads_Delete]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_LeavingReason_Update]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_LeavingReason_Update]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_LeavingReason_Update]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_LeavingReason_Insert]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_LeavingReason_Insert]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_LeavingReason_Insert]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_LeavingReason_GetAll]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_LeavingReason_GetAll]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_LeavingReason_GetAll]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_LeavingReason_Get]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_LeavingReason_Get]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_LeavingReason_Get]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_LeavingReason_Delete]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_LeavingReason_Delete]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_LeavingReason_Delete]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_LeaveRules_Update]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_LeaveRules_Update]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_LeaveRules_Update]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_LeaveRules_Insert]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_LeaveRules_Insert]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_LeaveRules_Insert]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_LeaveRules_GetAll]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_LeaveRules_GetAll]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_LeaveRules_GetAll]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_LeaveRules_Get]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_LeaveRules_Get]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_LeaveRules_Get]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_LeaveRules_Delete]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_LeaveRules_Delete]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_LeaveRules_Delete]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_LeaveCategory_Update]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_LeaveCategory_Update]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_LeaveCategory_Update]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_LeaveCategory_Insert]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_LeaveCategory_Insert]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_LeaveCategory_Insert]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_LeaveCategory_GetAll]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_LeaveCategory_GetAll]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_LeaveCategory_GetAll]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_LeaveCategory_Get]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_LeaveCategory_Get]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_LeaveCategory_Get]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_LeaveCategory_Delete]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_LeaveCategory_Delete]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_LeaveCategory_Delete]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Holiday_Update]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_Holiday_Update]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_Holiday_Update]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Holiday_Insert]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_Holiday_Insert]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_Holiday_Insert]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Holiday_GetAll]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_Holiday_GetAll]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_Holiday_GetAll]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Holiday_Get]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_Holiday_Get]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_Holiday_Get]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Holiday_Delete]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_Holiday_Delete]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_Holiday_Delete]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Grade_Update]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_Grade_Update]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_Grade_Update]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Grade_Insert]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_Grade_Insert]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_Grade_Insert]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Grade_GetAll]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_Grade_GetAll]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_Grade_GetAll]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Grade_Get]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_Grade_Get]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_Grade_Get]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Grade_Delete]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_Grade_Delete]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_Grade_Delete]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Employee_Update]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_Employee_Update]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_Employee_Update]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Employee_Insert]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_Employee_Insert]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_Employee_Insert]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Employee_GetAll]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_Employee_GetAll]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_Employee_GetAll]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Employee_Get]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_Employee_Get]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_Employee_Get]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Employee_Delete]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_Employee_Delete]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_Employee_Delete]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Designation_Update]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_Designation_Update]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_Designation_Update]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Designation_Insert]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_Designation_Insert]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_Designation_Insert]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Designation_GetAll]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_Designation_GetAll]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_Designation_GetAll]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Designation_Get]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_Designation_Get]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_Designation_Get]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Designation_Delete]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_Designation_Delete]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_Designation_Delete]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Department_Update]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_Department_Update]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_Department_Update]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Department_Insert]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_Department_Insert]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_Department_Insert]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Department_GetAll]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_Department_GetAll]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_Department_GetAll]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Department_Get]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_Department_Get]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_Department_Get]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Department_Delete]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_Department_Delete]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_Department_Delete]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Class_Update]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_Class_Update]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_Class_Update]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Class_Insert]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_Class_Insert]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_Class_Insert]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Class_GetAll]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_Class_GetAll]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_Class_GetAll]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Class_Get]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_Class_Get]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_Class_Get]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Class_Delete]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_Class_Delete]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_Class_Delete]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Category_Update]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_Category_Update]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_Category_Update]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Category_Insert]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_Category_Insert]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_Category_Insert]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Category_GetAll]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_Category_GetAll]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_Category_GetAll]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Category_Get]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_Category_Get]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_Category_Get]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Category_Delete]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_Category_Delete]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_Category_Delete]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Bank_Update]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_Bank_Update]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_Bank_Update]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Bank_Insert]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_Bank_Insert]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_Bank_Insert]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Bank_GetAll]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_Bank_GetAll]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_Bank_GetAll]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Bank_Get]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_Bank_Get]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_Bank_Get]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Bank_Delete]    Script Date: 13/07/2026 11:09:22 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[HRMS_Bank_Delete]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[HRMS_Bank_Delete]
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Bank_Delete]    Script Date: 13/07/2026 11:09:22 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 29 Jun 2026
-- DESCRIPTION  : IT WILL DELETE BANK DATA
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_Bank_Delete]
	@BCode SMALLINT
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
				FROM [HRMS].[BANK]
				WHERE [B_CODE] = @BCode
		)
		BEGIN
			SELECT
			  Message  = 'BANK not found.'
			, Success  = 'FALSE'
			, Code     = '404';
			RETURN;
		END
			DELETE FROM [HRMS].[BANK]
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
/****** Object:  StoredProcedure [HRMS].[HRMS_Bank_Get]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 29 Jun 2026
-- DESCRIPTION  : IT WILL GET BANK DATA BY [HRMS].[HRMS_Bank_Get]
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_Bank_Get]
    @BCode SMALLINT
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
			SELECT [B_CODE] AS [BCode], [B_NAME] AS [BName], [B_Address_Line1] AS [BAddressLine1], [B_Address_Line2] AS [BAddressLine2], [B_Account_No] AS [BAccountNo], [B_Branch_Code] AS [BBranchCode], [B_Ref_CODE] AS [BRefCode], [B_Description] AS [BDescription], [B_Pay_Identifier] AS [BPayIdentifier], [B_Debit_AC_NO] AS [BDebitAcNo]
			FROM [HRMS].[BANK]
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
/****** Object:  StoredProcedure [HRMS].[HRMS_Bank_GetAll]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 29 Jun 2026
-- DESCRIPTION  : IT WILL GET ALL BANK DATA 
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_Bank_GetAll]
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
			SELECT [B_CODE] AS [BCode], [B_NAME] AS [BName], [B_Address_Line1] AS [BAddressLine1], [B_Address_Line2] AS [BAddressLine2], [B_Account_No] AS [BAccountNo], [B_Branch_Code] AS [BBranchCode], [B_Ref_CODE] AS [BRefCode], [B_Description] AS [BDescription], [B_Pay_Identifier] AS [BPayIdentifier], [B_Debit_AC_NO] AS [BDebitAcNo]
			FROM [HRMS].[BANK]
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
/****** Object:  StoredProcedure [HRMS].[HRMS_Bank_Insert]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 29 Jun 2026
-- DESCRIPTION  : IT WILL INSERT BANK DATA
-- ======================================================================
CREATE   PROCEDURE  [HRMS].[HRMS_Bank_Insert]
    @BCode SMALLINT,
    @BName NVARCHAR(60),
    @BAddressLine1 NVARCHAR(160) = NULL,
    @BAddressLine2 NVARCHAR(160) = NULL,
    @BAccountNo NVARCHAR(60) = NULL,
    @BBranchCode NVARCHAR(40) = NULL,
    @BRefCode NVARCHAR(40) = NULL,
    @BDescription NVARCHAR(100) = NULL,
    @BPayIdentifier NVARCHAR(40) = NULL,
    @BDebitAcNo NVARCHAR(30) = NULL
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
			INSERT INTO [HRMS].[BANK] ([B_CODE], [B_NAME], [B_Address_Line1], [B_Address_Line2], [B_Account_No], [B_Branch_Code], [B_Ref_CODE], [B_Description], [B_Pay_Identifier], [B_Debit_AC_NO])
			VALUES (@BCode, @BName, @BAddressLine1, @BAddressLine2, @BAccountNo, @BBranchCode, @BRefCode, @BDescription, @BPayIdentifier, @BDebitAcNo);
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
/****** Object:  StoredProcedure [HRMS].[HRMS_Bank_Update]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 29 Jun 2026
-- DESCRIPTION  : IT WILL UPDATE BANK DATA
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_Bank_Update]
    @BCode SMALLINT,
    @BName				 NVARCHAR(60),
    @BAddressLine1				 NVARCHAR(160) = NULL,
    @BAddressLine2				 NVARCHAR(160) = NULL,
    @BAccountNo				 NVARCHAR(60) = NULL,
    @BBranchCode				 NVARCHAR(40) = NULL,
    @BRefCode				 NVARCHAR(40) = NULL,
    @BDescription				 NVARCHAR(100) = NULL,
    @BPayIdentifier				 NVARCHAR(40) = NULL,
    @BDebitAcNo				 NVARCHAR(30) = NULL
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
			FROM [HRMS].[BANK]
			WHERE [B_CODE] = @BCode
		)
		BEGIN
			SELECT
			  Message  = 'BANK not found.'
			, Success  = 'FALSE'
			, Code     = '404';
			RETURN;
		END
			UPDATE [HRMS].[BANK]
			SET
			[B_NAME]		 = @BName,
           [B_Address_Line1]		 = @BAddressLine1,
           [B_Address_Line2]		 = @BAddressLine2,
           [B_Account_No]		 = @BAccountNo,
           [B_Branch_Code]		 = @BBranchCode,
           [B_Ref_CODE]		 = @BRefCode,
           [B_Description]		 = @BDescription,
           [B_Pay_Identifier]		 = @BPayIdentifier,
           [B_Debit_AC_NO]		 = @BDebitAcNo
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
/****** Object:  StoredProcedure [HRMS].[HRMS_Category_Delete]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 27 Jun 2026
-- DESCRIPTION  : IT WILL DELETE CATEGORY DATA
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_Category_Delete]
	@CCode NVARCHAR(12)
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
				FROM [HRMS].[CATEGORY]
				WHERE [C_CODE] = @CCode
		)
		BEGIN
			SELECT
			  Message  = 'CATEGORY not found.'
			, Success  = 'FALSE'
			, Code     = '404';
			RETURN;
		END
			DELETE FROM [HRMS].[CATEGORY]
			WHERE [C_CODE] = @CCode;
		SELECT
			  Message = 'CATEGORY deleted successfully.'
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
/****** Object:  StoredProcedure [HRMS].[HRMS_Category_Get]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 27 Jun 2026
-- DESCRIPTION  : IT WILL GET CATEGORY DATA BY [HRMS].[HRMS_Category_Get]
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_Category_Get]
    @CCode NVARCHAR(12)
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
			SELECT [C_CODE] AS [CCode], [C_NAME] AS [CName], [C_MANPOWER] AS [CManpower], [C_EXP_MIN] AS [CExpMin], [C_EXP_IDEAL] AS [CExpIdeal], [C_EXP_PREF] AS [CExpPref], [C_PfLimit_Flag] AS [CPfLimitFlag], [c_daily_paid] AS [CDailyPaid], [c_daily_paid_rate] AS [CDailyPaidRate], [c_no_holiday_onRest] AS [CNoHolidayOnRest], [c_PF_AMOUNT] AS [CPfAmount], [C_Bonus_Percent] AS [CBonusPercent]
			FROM [HRMS].[CATEGORY]
			WHERE [C_CODE] = @CCode;
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Category_GetAll]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 27 Jun 2026
-- DESCRIPTION  : IT WILL GET ALL CATEGORY DATA 
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_Category_GetAll]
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
			SELECT [C_CODE] AS [CCode], [C_NAME] AS [CName], [C_MANPOWER] AS [CManpower], [C_EXP_MIN] AS [CExpMin], [C_EXP_IDEAL] AS [CExpIdeal], [C_EXP_PREF] AS [CExpPref], [C_PfLimit_Flag] AS [CPfLimitFlag], [c_daily_paid] AS [CDailyPaid], [c_daily_paid_rate] AS [CDailyPaidRate], [c_no_holiday_onRest] AS [CNoHolidayOnRest], [c_PF_AMOUNT] AS [CPfAmount], [C_Bonus_Percent] AS [CBonusPercent]
			FROM [HRMS].[CATEGORY]
			ORDER BY [C_CODE] DESC;
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Category_Insert]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 27 Jun 2026
-- DESCRIPTION  : IT WILL INSERT CATEGORY DATA
-- ======================================================================
CREATE   PROCEDURE  [HRMS].[HRMS_Category_Insert]
    @CCode NVARCHAR(12),
    @CName NVARCHAR(60) = NULL,
    @CManpower INT = NULL,
    @CExpMin TINYINT = NULL,
    @CExpIdeal TINYINT = NULL,
    @CExpPref TINYINT = NULL,
    @CPfLimitFlag BIT = NULL,
    @CDailyPaid BIT = NULL,
    @CDailyPaidRate DECIMAL(18,4) = NULL,
    @CNoHolidayOnRest BIT = NULL,
    @CPfAmount DECIMAL(18,4) = NULL,
    @CBonusPercent DECIMAL(18,4) = NULL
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
			INSERT INTO [HRMS].[CATEGORY] ([C_CODE], [C_NAME], [C_MANPOWER], [C_EXP_MIN], [C_EXP_IDEAL], [C_EXP_PREF], [C_PfLimit_Flag], [c_daily_paid], [c_daily_paid_rate], [c_no_holiday_onRest], [c_PF_AMOUNT], [C_Bonus_Percent])
			VALUES (@CCode, @CName, @CManpower, @CExpMin, @CExpIdeal, @CExpPref, @CPfLimitFlag, @CDailyPaid, @CDailyPaidRate, @CNoHolidayOnRest, @CPfAmount, @CBonusPercent);
		SELECT
			  Message = 'CATEGORY saved successfully.'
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
/****** Object:  StoredProcedure [HRMS].[HRMS_Category_Update]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 27 Jun 2026
-- DESCRIPTION  : IT WILL UPDATE CATEGORY DATA
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_Category_Update]
    @CCode NVARCHAR(12),
    @CName				 NVARCHAR(60) = NULL,
    @CManpower				 INT = NULL,
    @CExpMin				 TINYINT = NULL,
    @CExpIdeal				 TINYINT = NULL,
    @CExpPref				 TINYINT = NULL,
    @CPfLimitFlag				 BIT = NULL,
    @CDailyPaid				 BIT = NULL,
    @CDailyPaidRate				 DECIMAL(18,4) = NULL,
    @CNoHolidayOnRest				 BIT = NULL,
    @CPfAmount				 DECIMAL(18,4) = NULL,
    @CBonusPercent				 DECIMAL(18,4) = NULL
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
			FROM [HRMS].[CATEGORY]
			WHERE [C_CODE] = @CCode
		)
		BEGIN
			SELECT
			  Message  = 'CATEGORY not found.'
			, Success  = 'FALSE'
			, Code     = '404';
			RETURN;
		END
			UPDATE [HRMS].[CATEGORY]
			SET
			[C_NAME]		 = @CName,
           [C_MANPOWER]		 = @CManpower,
           [C_EXP_MIN]		 = @CExpMin,
           [C_EXP_IDEAL]		 = @CExpIdeal,
           [C_EXP_PREF]		 = @CExpPref,
           [C_PfLimit_Flag]		 = @CPfLimitFlag,
           [c_daily_paid]		 = @CDailyPaid,
           [c_daily_paid_rate]		 = @CDailyPaidRate,
           [c_no_holiday_onRest]		 = @CNoHolidayOnRest,
           [c_PF_AMOUNT]		 = @CPfAmount,
           [C_Bonus_Percent]		 = @CBonusPercent
			WHERE [C_CODE] = @CCode;
		SELECT
			  Message = 'CATEGORY updated successfully.'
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
/****** Object:  StoredProcedure [HRMS].[HRMS_Class_Delete]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 29 Jun 2026
-- DESCRIPTION  : IT WILL DELETE CLASS DATA
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_Class_Delete]
	@ClCode NVARCHAR(12)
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
				FROM [HRMS].[CLASS]
				WHERE [CL_CODE] = @ClCode
		)
		BEGIN
			SELECT
			  Message  = 'CLASS not found.'
			, Success  = 'FALSE'
			, Code     = '404';
			RETURN;
		END
			DELETE FROM [HRMS].[CLASS]
			WHERE [CL_CODE] = @ClCode;
		SELECT
			  Message = 'CLASS deleted successfully.'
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
/****** Object:  StoredProcedure [HRMS].[HRMS_Class_Get]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 29 Jun 2026
-- DESCRIPTION  : IT WILL GET CLASS DATA BY [HRMS].[HRMS_Class_Get]
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_Class_Get]
    @ClCode NVARCHAR(12)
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
			SELECT [CL_CODE] AS [ClCode], [CL_NAME] AS [ClName], [CL_SALARY_PAYABLE_AC_CODE] AS [ClSalaryPayableAcCode], [CL_SALARY_ROUNDING_AC_CODE] AS [ClSalaryRoundingAcCode]
			FROM [HRMS].[CLASS]
			WHERE [CL_CODE] = @ClCode;
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Class_GetAll]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 29 Jun 2026
-- DESCRIPTION  : IT WILL GET ALL CLASS DATA 
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_Class_GetAll]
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
			SELECT [CL_CODE] AS [ClCode], [CL_NAME] AS [ClName], [CL_SALARY_PAYABLE_AC_CODE] AS [ClSalaryPayableAcCode], [CL_SALARY_ROUNDING_AC_CODE] AS [ClSalaryRoundingAcCode]
			FROM [HRMS].[CLASS]
			ORDER BY [CL_CODE] DESC;
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Class_Insert]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 29 Jun 2026
-- DESCRIPTION  : IT WILL INSERT CLASS DATA
-- ======================================================================
CREATE   PROCEDURE  [HRMS].[HRMS_Class_Insert]
    @ClCode NVARCHAR(12),
    @ClName NVARCHAR(40),
    @ClSalaryPayableAcCode NVARCHAR(10) = NULL,
    @ClSalaryRoundingAcCode NVARCHAR(10) = NULL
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
			INSERT INTO [HRMS].[CLASS] ([CL_CODE], [CL_NAME], [CL_SALARY_PAYABLE_AC_CODE], [CL_SALARY_ROUNDING_AC_CODE])
			VALUES (@ClCode, @ClName, @ClSalaryPayableAcCode, @ClSalaryRoundingAcCode);
		SELECT
			  Message = 'CLASS saved successfully.'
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
/****** Object:  StoredProcedure [HRMS].[HRMS_Class_Update]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 29 Jun 2026
-- DESCRIPTION  : IT WILL UPDATE CLASS DATA
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_Class_Update]
    @ClCode NVARCHAR(12),
    @ClName				 NVARCHAR(40),
    @ClSalaryPayableAcCode				 NVARCHAR(10) = NULL,
    @ClSalaryRoundingAcCode				 NVARCHAR(10) = NULL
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
			FROM [HRMS].[CLASS]
			WHERE [CL_CODE] = @ClCode
		)
		BEGIN
			SELECT
			  Message  = 'CLASS not found.'
			, Success  = 'FALSE'
			, Code     = '404';
			RETURN;
		END
			UPDATE [HRMS].[CLASS]
			SET
			[CL_NAME]		 = @ClName,
           [CL_SALARY_PAYABLE_AC_CODE]		 = @ClSalaryPayableAcCode,
           [CL_SALARY_ROUNDING_AC_CODE]		 = @ClSalaryRoundingAcCode
			WHERE [CL_CODE] = @ClCode;
		SELECT
			  Message = 'CLASS updated successfully.'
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
/****** Object:  StoredProcedure [HRMS].[HRMS_Department_Delete]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 27 Jun 2026
-- DESCRIPTION  : IT WILL DELETE DEPARTMENT DATA
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_Department_Delete]
(
	@DCode NVARCHAR(12)
)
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
				FROM [HRMS].[DEPARTMENT]
				WHERE [D_CODE] = @DCode
		)
		BEGIN
			SELECT
			  Message  = 'DEPARTMENT not found.'
			, Success  = 'FALSE'
			, Code     = '404';
			RETURN;
		END
			DELETE FROM [HRMS].[DEPARTMENT]
			WHERE [D_CODE] = @DCode;
		SELECT
			  Message = 'DEPARTMENT deleted successfully.'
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
/****** Object:  StoredProcedure [HRMS].[HRMS_Department_Get]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 27 Jun 2026
-- DESCRIPTION  : IT WILL GET DEPARTMENT DATA BY [HRMS].[HRMS_Department_Get]
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_Department_Get]
(
	@DCode NVARCHAR(12)
)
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
			SELECT 
				  [D_CODE] AS [DCode]
				, [D_NAME] AS [DName]
				, [D_MANPOWER] AS [DManpower]
				, [D_HEAD] AS [DHead]
				, [D_LOCATION] AS [DLocation]
				, [D_AC_CODE] AS [DAcCode]
				, [D_DC_HEAD] AS [DDcHead]
				, [D_CC_CODE] AS [DCcCode]
				, [D_PF_DEBIT] AS [DPfDebit]
				, [D_Finance_DC_HEAD] AS [DFinanceDcHead]
			FROM [HRMS].[DEPARTMENT]
			WHERE [D_CODE] = @DCode;
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Department_GetAll]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 27 Jun 2026
-- DESCRIPTION  : IT WILL GET ALL DEPARTMENT DATA 
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_Department_GetAll]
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
			SELECT 
				  [D_CODE] AS [DCode]
				, [D_NAME] AS [DName]
				, [D_MANPOWER] AS [DManpower]
				, [D_HEAD] AS [DHead]
				, [D_LOCATION] AS [DLocation]
				, [D_AC_CODE] AS [DAcCode]
				, [D_DC_HEAD] AS [DDcHead]
				, [D_CC_CODE] AS [DCcCode]
				, [D_PF_DEBIT] AS [DPfDebit]
				, [D_Finance_DC_HEAD] AS [DFinanceDcHead]
				, L.[L_CODE] AS [LocationCode]
				, L.[L_NAME] AS [LocationName]
			FROM [HRMS].[DEPARTMENT] D
			LEFT OUTER JOIN [HRMS].[LOCATION] L ON L.L_CODE = D.D_LOCATION
			ORDER BY [D_CODE] DESC;
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Department_Insert]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 27 Jun 2026
-- DESCRIPTION  : IT WILL INSERT DEPARTMENT DATA
-- ======================================================================
CREATE   PROCEDURE  [HRMS].[HRMS_Department_Insert]
(
      @DCode		NVARCHAR(12)
    , @DName		NVARCHAR(60)
    , @DManpower	INT				= NULL
    , @DHead		NVARCHAR(12)	= NULL
    , @DLocation	TINYINT			= NULL
    , @DAcCode		NVARCHAR(10)	= NULL
    , @DDcHead		NVARCHAR(6)		= NULL
    , @DCcCode		SMALLINT		= NULL
    , @DPfDebit		BIT				= NULL
    , @DFinanceDcHead NVARCHAR(6)	= NULL
)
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
			INSERT INTO [HRMS].[DEPARTMENT] 
			(
				  [D_CODE]
				, [D_NAME]
				, [D_MANPOWER]
				, [D_HEAD]
				, [D_LOCATION]
				, [D_AC_CODE]
				, [D_DC_HEAD]
				, [D_CC_CODE]
				, [D_PF_DEBIT]
				, [D_Finance_DC_HEAD]
			)
			VALUES 
			(
				  @DCode
				, @DName
				, @DManpower
				, @DHead
				, @DLocation
				, @DAcCode
				, @DDcHead
				, @DCcCode
				, @DPfDebit
				, @DFinanceDcHead
			);
		SELECT
			  Message = 'DEPARTMENT saved successfully.'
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
/****** Object:  StoredProcedure [HRMS].[HRMS_Department_Update]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 27 Jun 2026
-- DESCRIPTION  : IT WILL UPDATE DEPARTMENT DATA
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_Department_Update]
(
      @DCode				NVARCHAR(12)
    , @DName				NVARCHAR(60)
    , @DManpower			INT			= NULL
    , @DHead				NVARCHAR(12)= NULL
    , @DLocation			TINYINT		= NULL
    , @DAcCode				NVARCHAR(10)= NULL
    , @DDcHead				NVARCHAR(6) = NULL
    , @DCcCode				SMALLINT	= NULL
    , @DPfDebit				BIT			= NULL
    , @DFinanceDcHead		NVARCHAR(6) = NULL
	--, @LocationName			NVARCHAR(6) = NULL
)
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
			FROM [HRMS].[DEPARTMENT]
			WHERE [D_CODE] = @DCode
		)
		BEGIN
			SELECT
			  Message  = 'DEPARTMENT not found.'
			, Success  = 'FALSE'
			, Code     = '404';
			RETURN;
		END
		UPDATE [HRMS].[DEPARTMENT]
		SET
			[D_NAME]			= @DName,
			[D_MANPOWER]		= @DManpower,
			[D_HEAD]			= @DHead,
			[D_LOCATION]		= @DLocation,
			[D_AC_CODE]			= @DAcCode,
			[D_DC_HEAD]			= @DDcHead,
			[D_CC_CODE]			= @DCcCode,
			[D_PF_DEBIT]		= @DPfDebit,
			[D_Finance_DC_HEAD]	= @DFinanceDcHead
		WHERE [D_CODE] = @DCode;

		SELECT
			  Message = 'DEPARTMENT updated successfully.'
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
/****** Object:  StoredProcedure [HRMS].[HRMS_Designation_Delete]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 27 Jun 2026
-- DESCRIPTION  : IT WILL DELETE DESIGNATION DATA
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_Designation_Delete]
	@DgCode NVARCHAR(12)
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
				FROM [HRMS].[DESIGNATION]
				WHERE [DG_CODE] = @DgCode
		)
		BEGIN
			SELECT
			  Message  = 'DESIGNATION not found.'
			, Success  = 'FALSE'
			, Code     = '404';
			RETURN;
		END
			DELETE FROM [HRMS].[DESIGNATION]
			WHERE [DG_CODE] = @DgCode;
		SELECT
			  Message = 'DESIGNATION deleted successfully.'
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
/****** Object:  StoredProcedure [HRMS].[HRMS_Designation_Get]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 27 Jun 2026
-- DESCRIPTION  : IT WILL GET DESIGNATION DATA BY [HRMS].[HRMS_Designation_Get]
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_Designation_Get]
    @DgCode NVARCHAR(12)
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
			SELECT [DG_CODE] AS [DgCode], [DG_NAME] AS [DgName], [DG_CLASS] AS [DgClass], [DG_MANPOWER] AS [DgManpower], [DG_EXP_MIN] AS [DgExpMin], [DG_EXP_IDEAL] AS [DgExpIdeal], [DG_EXP_PREF] AS [DgExpPref]
			FROM [HRMS].[DESIGNATION]
			WHERE [DG_CODE] = @DgCode;
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Designation_GetAll]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 27 Jun 2026
-- DESCRIPTION  : IT WILL GET ALL DESIGNATION DATA 
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_Designation_GetAll]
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
			SELECT [DG_CODE] AS [DgCode], [DG_NAME] AS [DgName], [DG_CLASS] AS [DgClass], [DG_MANPOWER] AS [DgManpower], [DG_EXP_MIN] AS [DgExpMin], [DG_EXP_IDEAL] AS [DgExpIdeal], [DG_EXP_PREF] AS [DgExpPref]
			FROM [HRMS].[DESIGNATION]
			ORDER BY [DG_CODE] DESC;
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Designation_Insert]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 27 Jun 2026
-- DESCRIPTION  : IT WILL INSERT DESIGNATION DATA
-- ======================================================================
CREATE   PROCEDURE  [HRMS].[HRMS_Designation_Insert]
    @DgCode NVARCHAR(12),
    @DgName NVARCHAR(60),
    @DgClass TINYINT = NULL,
    @DgManpower SMALLINT = NULL,
    @DgExpMin TINYINT = NULL,
    @DgExpIdeal TINYINT = NULL,
    @DgExpPref TINYINT = NULL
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
			INSERT INTO [HRMS].[DESIGNATION] ([DG_CODE], [DG_NAME], [DG_CLASS], [DG_MANPOWER], [DG_EXP_MIN], [DG_EXP_IDEAL], [DG_EXP_PREF])
			VALUES (@DgCode, @DgName, @DgClass, @DgManpower, @DgExpMin, @DgExpIdeal, @DgExpPref);
		SELECT
			  Message = 'DESIGNATION saved successfully.'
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
/****** Object:  StoredProcedure [HRMS].[HRMS_Designation_Update]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 27 Jun 2026
-- DESCRIPTION  : IT WILL UPDATE DESIGNATION DATA
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_Designation_Update]
    @DgCode NVARCHAR(12),
    @DgName				 NVARCHAR(60),
    @DgClass				 TINYINT = NULL,
    @DgManpower				 SMALLINT = NULL,
    @DgExpMin				 TINYINT = NULL,
    @DgExpIdeal				 TINYINT = NULL,
    @DgExpPref				 TINYINT = NULL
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
			FROM [HRMS].[DESIGNATION]
			WHERE [DG_CODE] = @DgCode
		)
		BEGIN
			SELECT
			  Message  = 'DESIGNATION not found.'
			, Success  = 'FALSE'
			, Code     = '404';
			RETURN;
		END
			UPDATE [HRMS].[DESIGNATION]
			SET
			[DG_NAME]		 = @DgName,
           [DG_CLASS]		 = @DgClass,
           [DG_MANPOWER]		 = @DgManpower,
           [DG_EXP_MIN]		 = @DgExpMin,
           [DG_EXP_IDEAL]		 = @DgExpIdeal,
           [DG_EXP_PREF]		 = @DgExpPref
			WHERE [DG_CODE] = @DgCode;
		SELECT
			  Message = 'DESIGNATION updated successfully.'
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
/****** Object:  StoredProcedure [HRMS].[HRMS_Employee_Delete]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 29 Jun 2026
-- DESCRIPTION  : IT WILL DELETE EMPLOYEE DATA
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_Employee_Delete]
	@ECode NVARCHAR(12)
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
				FROM [HRMS].[EMPLOYEE]
				WHERE [E_CODE] = @ECode
		)
		BEGIN
			SELECT
			  Message  = 'EMPLOYEE not found.'
			, Success  = 'FALSE'
			, Code     = '404';
			RETURN;
		END
			DELETE FROM [HRMS].[EMPLOYEE]
			WHERE [E_CODE] = @ECode;
		SELECT
			  Message = 'EMPLOYEE deleted successfully.'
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
/****** Object:  StoredProcedure [HRMS].[HRMS_Employee_Get]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 29 Jun 2026
-- DESCRIPTION  : IT WILL GET EMPLOYEE DATA BY [HRMS].[HRMS_Employee_Get]
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_Employee_Get]
    @ECode NVARCHAR(12)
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
			SELECT [E_CODE] AS [ECode], [E_FIRST_NAME] AS [EFirstName], [E_MIDDLE_NAME] AS [EMiddleName], [E_LAST_NAME] AS [ELastName], [E_FATHER] AS [EFather], [E_MOTHER] AS [EMother], [E_DOB] AS [EDob], [E_DOJ] AS [EDoj], [E_CON_DATE] AS [EConDate], [E_DOR] AS [EDor], [E_PADD] AS [EPadd], [E_CADD] AS [ECadd], [E_SECTION] AS [ESection], [E_GRADE] AS [EGrade], [E_BASIC] AS [EBasic], [E_NOMINEE1] AS [ENominee1], [E_NOMINEE2] AS [ENominee2], [E_RELATIONSHIP1] AS [ERelationship1], [E_RELATIONSHIP2] AS [ERelationship2], [E_PAN_NO] AS [EPanNo], [E_ACCOUNT] AS [EAccount], [E_CATEGORY] AS [ECategory], [E_DESIG] AS [EDesig], [E_PAY_MODE] AS [EPayMode], [E_NOMINEE1_DOB] AS [ENominee1Dob], [E_NOMINEE2_DOB] AS [ENominee2Dob], [E_SHARE1] AS [EShare1], [E_PENSION_MEMBER] AS [EPensionMember], [E_FAMILY_PENSION_NO] AS [EFamilyPensionNo], [E_PF_EMP_OP] AS [EPfEmpOp], [E_PF_ER_OP] AS [EPfErOp], [E_PF_OP_DATE] AS [EPfOpDate], [E_PF_CLOS_DATE] AS [EPfClosDate], [E_SEX] AS [ESex], [E_PLI_NUMBER] AS [EPliNumber], [E_WEEKLY_OFF] AS [EWeeklyOff], [E_OVER_TIME] AS [EOverTime], [E_OVER_TIME_RATE] AS [EOverTimeRate], [E_MARRIED] AS [EMarried], [E_DOM] AS [EDom], [E_PLACE_BIRTH] AS [EPlaceBirth], [E_BLOOD_GROUP] AS [EBloodGroup], [E_RELIGION] AS [EReligion], [E_CASTE] AS [ECaste], [E_CARD_NUMBER] AS [ECardNumber], [E_PHOTO] AS [EPhoto], [E_SEASONAL] AS [ESeasonal], [E_RELIEVER] AS [EReliever], [E_SKILL_TYPE] AS [ESkillType], [E_CLASS] AS [EClass], [E_LOCK] AS [ELock], [E_EXP_DATE] AS [EExpDate], [E_REGISTER_NO] AS [ERegisterNo], [E_GRATUITY_POLICY_NO] AS [EGratuityPolicyNo], [E_SA_AC_CODE] AS [ESaAcCode], [E_LOAN_AC_CODE] AS [ELoanAcCode], [E_DETAIL_HEAD_CODE] AS [EDetailHeadCode], [E_CC_CODE] AS [ECcCode], [E_TDS_AC_CODE] AS [ETdsAcCode], [E_SERVICE_LEAVE_DATE] AS [EServiceLeaveDate], [E_TERMINATION_DATE] AS [ETerminationDate], [E_STATION] AS [EStation], [E_NON_PF] AS [ENonPf], [E_Shift_Start] AS [EShiftStart], [e_name] AS [EName], [e_pfno] AS [EPfno], [e_bank] AS [EBank], [E_OF_Season_Basic] AS [EOfSeasonBasic], [E_Leave_Category] AS [ELeaveCategory], [roll_status] AS [RollStatus], [e_gratuity_lic_id] AS [EGratuityLicId], [e_SUPER_lic_id] AS [ESuperLicId], [E_DEPARTMENT] AS [EDepartment], [E_SubSection_Seasonal] AS [ESubSectionSeasonal], [E_SubSection_OfSeasonal] AS [ESubSectionOfSeasonal], [E_QUARTER_NO] AS [EQuarterNo], [E_Club_Member] AS [EClubMember], [e_retaining_advance] AS [ERetainingAdvance], [e_retaining_interest] AS [ERetainingInterest], [e_retaining_loan] AS [ERetainingLoan], [e_retaining_bipf_loan] AS [ERetainingBipfLoan], [E_Reason_Of_Leaving] AS [EReasonOfLeaving], [E_AbsentDays_OP] AS [EAbsentDaysOp], [E_Guardian_Name] AS [EGuardianName], [E_Guardian_Add] AS [EGuardianAdd], [E_Guardian_Relation] AS [EGuardianRelation], [E_EX_GRATIA_AMOUNT] AS [EExGratiaAmount], [E_DOA_QuarterI] AS [EDoaQuarterI], [E_DOA_QuarterII] AS [EDoaQuarterII], [E_QuarterSize] AS [EQuarterSize], [E_QuarterPlace] AS [EQuarterPlace], [E_Ref_Form_No_GGCA] AS [ERefFormNoGgca], [E_Shift_Start_OffSeason] AS [EShiftStartOffSeason], [E_WEEKLY_OFF_OffSeason] AS [EWeeklyOffOffSeason], [E_LeaveCF_Not_Applicable] AS [ELeaveCFNotApplicable], [E_Dist_Sugar_Qty] AS [EDistSugarQty], [E_Due_Leave_PaidUpto] AS [EDueLeavePaidUpto], [E_Bonus_Not_Payable] AS [EBonusNotPayable], [E_IMP_AC_CODE] AS [EImpAcCode], [E_Mobile_No] AS [EMobileNo], [E_IFSC_CODE] AS [EIfscCode], [E_FH_RELATION] AS [EFhRelation], [E_PEN_CLOS_DATE] AS [EPenClosDate], [E_LEAVING_REASON] AS [ELeavingReason], [E_Card_type] AS [ECardType], [E_Flexible_Timing_Allowed] AS [EFlexibleTimingAllowed], [E_EmailAddress] AS [EEmailAddress], [E_physical] AS [EPhysical], [E_Suspention] AS [ESuspention], [E_UAN_Number] AS [EUanNumber], [E_Aadhar_No] AS [EAadharNo], [E_FIXED_PF] AS [EFixedPf]
			FROM [HRMS].[EMPLOYEE]
			WHERE [E_CODE] = @ECode;
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Employee_GetAll]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 29 Jun 2026
-- DESCRIPTION  : IT WILL GET ALL EMPLOYEE DATA 
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_Employee_GetAll]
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
			SELECT [E_CODE] AS [ECode], [E_FIRST_NAME] AS [EFirstName], [E_MIDDLE_NAME] AS [EMiddleName], [E_LAST_NAME] AS [ELastName], [E_FATHER] AS [EFather], [E_MOTHER] AS [EMother], [E_DOB] AS [EDob], [E_DOJ] AS [EDoj], [E_CON_DATE] AS [EConDate], [E_DOR] AS [EDor], [E_PADD] AS [EPadd], [E_CADD] AS [ECadd], [E_SECTION] AS [ESection], [E_GRADE] AS [EGrade], [E_BASIC] AS [EBasic], [E_NOMINEE1] AS [ENominee1], [E_NOMINEE2] AS [ENominee2], [E_RELATIONSHIP1] AS [ERelationship1], [E_RELATIONSHIP2] AS [ERelationship2], [E_PAN_NO] AS [EPanNo], [E_ACCOUNT] AS [EAccount]
			, [E_CATEGORY] AS [ECategory], [E_DESIG] AS [EDesig], [E_PAY_MODE] AS [EPayMode], [E_NOMINEE1_DOB] AS [ENominee1Dob], [E_NOMINEE2_DOB] AS [ENominee2Dob]
			, [E_SHARE1] AS [EShare1]
			, (100-[E_SHARE1]) AS [EShare2], [E_PENSION_MEMBER] AS [EPensionMember], [E_FAMILY_PENSION_NO] AS [EFamilyPensionNo], [E_PF_EMP_OP] AS [EPfEmpOp], [E_PF_ER_OP] AS [EPfErOp], [E_PF_OP_DATE] AS [EPfOpDate], [E_PF_CLOS_DATE] AS [EPfClosDate], [E_SEX] AS [ESex], [E_PLI_NUMBER] AS [EPliNumber], [E_WEEKLY_OFF] AS [EWeeklyOff], [E_OVER_TIME] AS [EOverTime], [E_OVER_TIME_RATE] AS [EOverTimeRate], [E_MARRIED] AS [EMarried], [E_DOM] AS [EDom], [E_PLACE_BIRTH] AS [EPlaceBirth], [E_BLOOD_GROUP] AS [EBloodGroup], [E_RELIGION] AS [EReligion], [E_CASTE] AS [ECaste], [E_CARD_NUMBER] AS [ECardNumber], [E_PHOTO] AS [EPhoto], [E_SEASONAL] AS [ESeasonal], [E_RELIEVER] AS [EReliever], [E_SKILL_TYPE] AS [ESkillType], [E_CLASS] AS [EClass], [E_LOCK] AS [ELock], [E_EXP_DATE] AS [EExpDate], [E_REGISTER_NO] AS [ERegisterNo], [E_GRATUITY_POLICY_NO] AS [EGratuityPolicyNo], [E_SA_AC_CODE] AS [ESaAcCode], [E_LOAN_AC_CODE] AS [ELoanAcCode], [E_DETAIL_HEAD_CODE] AS [EDetailHeadCode], [E_CC_CODE] AS [ECcCode], [E_TDS_AC_CODE] AS [ETdsAcCode], [E_SERVICE_LEAVE_DATE] AS [EServiceLeaveDate], [E_TERMINATION_DATE] AS [ETerminationDate], [E_STATION] AS [EStation], [E_NON_PF] AS [ENonPf], [E_Shift_Start] AS [EShiftStart], [e_name] AS [EName], [e_pfno] AS [EPfno], [e_bank] AS [EBank], [E_OF_Season_Basic] AS [EOfSeasonBasic], [E_Leave_Category] AS [ELeaveCategory], [roll_status] AS [RollStatus], [e_gratuity_lic_id] AS [EGratuityLicId], [e_SUPER_lic_id] AS [ESuperLicId], [E_DEPARTMENT] AS [EDepartment], [E_SubSection_Seasonal] AS [ESubSectionSeasonal], [E_SubSection_OfSeasonal] AS [ESubSectionOfSeasonal], [E_QUARTER_NO] AS [EQuarterNo], [E_Club_Member] AS [EClubMember], [e_retaining_advance] AS [ERetainingAdvance], [e_retaining_interest] AS [ERetainingInterest], [e_retaining_loan] AS [ERetainingLoan], [e_retaining_bipf_loan] AS [ERetainingBipfLoan], [E_Reason_Of_Leaving] AS [EReasonOfLeaving], [E_AbsentDays_OP] AS [EAbsentDaysOp], [E_Guardian_Name] AS [EGuardianName], [E_Guardian_Add] AS [EGuardianAdd], [E_Guardian_Relation] AS [EGuardianRelation], [E_EX_GRATIA_AMOUNT] AS [EExGratiaAmount], [E_DOA_QuarterI] AS [EDoaQuarterI], [E_DOA_QuarterII] AS [EDoaQuarterII], [E_QuarterSize] AS [EQuarterSize], [E_QuarterPlace] AS [EQuarterPlace], [E_Ref_Form_No_GGCA] AS [ERefFormNoGgca], [E_Shift_Start_OffSeason] AS [EShiftStartOffSeason], [E_WEEKLY_OFF_OffSeason] AS [EWeeklyOffOffSeason], [E_LeaveCF_Not_Applicable] AS [ELeaveCFNotApplicable], [E_Dist_Sugar_Qty] AS [EDistSugarQty], [E_Due_Leave_PaidUpto] AS [EDueLeavePaidUpto], [E_Bonus_Not_Payable] AS [EBonusNotPayable], [E_IMP_AC_CODE] AS [EImpAcCode], [E_Mobile_No] AS [EMobileNo], [E_IFSC_CODE] AS [EIfscCode], [E_FH_RELATION] AS [EFhRelation], [E_PEN_CLOS_DATE] AS [EPenClosDate], [E_LEAVING_REASON] AS [ELeavingReason], [E_Card_type] AS [ECardType], [E_Flexible_Timing_Allowed] AS [EFlexibleTimingAllowed], [E_EmailAddress] AS [EEmailAddress], [E_physical] AS [EPhysical], [E_Suspention] AS [ESuspention], [E_UAN_Number] AS [EUanNumber], [E_Aadhar_No] AS [EAadharNo], [E_FIXED_PF] AS [EFixedPf]

			FROM [HRMS].[EMPLOYEE]
			Where E_Code = '100005'
			ORDER BY [E_CODE] DESC;
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END

GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Employee_Insert]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 29 Jun 2026
-- DESCRIPTION  : IT WILL INSERT EMPLOYEE DATA
-- ======================================================================
CREATE   PROCEDURE  [HRMS].[HRMS_Employee_Insert]
    @ECode NVARCHAR(12),
    @EFirstName NVARCHAR(30) = NULL,
    @EMiddleName NVARCHAR(30) = NULL,
    @ELastName NVARCHAR(40) = NULL,
    @EFather NVARCHAR(60) = NULL,
    @EMother NVARCHAR(60) = NULL,
    @EDob DATETIME = NULL,
    @EDoj DATETIME = NULL,
    @EConDate DATETIME = NULL,
    @EDor DATETIME = NULL,
    @EPadd NVARCHAR(510) = NULL,
    @ECadd NVARCHAR(510) = NULL,
    @ESection NVARCHAR(12) = NULL,
    @EGrade NVARCHAR(12) = NULL,
    @EBasic DECIMAL(18,4) = NULL,
    @ENominee1 NVARCHAR(60) = NULL,
    @ENominee2 NVARCHAR(40) = NULL,
    @ERelationship1 NVARCHAR(60) = NULL,
    @ERelationship2 NVARCHAR(60) = NULL,
    @EPanNo NVARCHAR(20) = NULL,
    @EAccount NVARCHAR(40) = NULL,
    @ECategory NVARCHAR(12) = NULL,
    @EDesig NVARCHAR(12) = NULL,
    @EPayMode TINYINT = NULL,
    @ENominee1Dob DATETIME = NULL,
    @ENominee2Dob DATETIME = NULL,
    @EShare1 TINYINT = NULL,
    @EPensionMember BIT = NULL,
    @EFamilyPensionNo INT = NULL,
    @EPfEmpOp DECIMAL(18,4) = NULL,
    @EPfErOp DECIMAL(18,4) = NULL,
    @EPfOpDate DATETIME = NULL,
    @EPfClosDate DATETIME = NULL,
    @ESex BIT = NULL,
    @EPliNumber NVARCHAR(20) = NULL,
    @EWeeklyOff TINYINT = NULL,
    @EOverTime BIT = NULL,
    @EOverTimeRate DECIMAL(18,4) = NULL,
    @EMarried TINYINT = NULL,
    @EDom DATETIME = NULL,
    @EPlaceBirth NVARCHAR(12) = NULL,
    @EBloodGroup NVARCHAR(6) = NULL,
    @EReligion NVARCHAR(12) = NULL,
    @ECaste NVARCHAR(12) = NULL,
    @ECardNumber INT = NULL,
    @EPhoto VARBINARY(MAX) = NULL,
    @ESeasonal BIT = NULL,
    @EReliever TINYINT = NULL,
    @ESkillType TINYINT = NULL,
    @EClass NVARCHAR(12) = NULL,
    @ELock BIT = NULL,
    @EExpDate DATETIME = NULL,
    @ERegisterNo NVARCHAR(12) = NULL,
    @EGratuityPolicyNo NVARCHAR(20) = NULL,
    @ESaAcCode NVARCHAR(10) = NULL,
    @ELoanAcCode NVARCHAR(10) = NULL,
    @EDetailHeadCode NVARCHAR(6) = NULL,
    @ECcCode SMALLINT = NULL,
    @ETdsAcCode NVARCHAR(10) = NULL,
    @EServiceLeaveDate DATETIME = NULL,
    @ETerminationDate DATETIME = NULL,
    @EStation NVARCHAR(10) = NULL,
    @ENonPf BIT = NULL,
    @EShiftStart NVARCHAR(20) = NULL,
    @EName NVARCHAR(160) = NULL,
    @EPfno NVARCHAR(50) = NULL,
    @EBank NVARCHAR(20) = NULL,
    @EOfSeasonBasic DECIMAL(18,4) = NULL,
    @ELeaveCategory NVARCHAR(12) = NULL,
    @RollStatus INT = NULL,
    @EGratuityLicId NVARCHAR(20) = NULL,
    @ESuperLicId NVARCHAR(20) = NULL,
    @EDepartment NVARCHAR(12) = NULL,
    @ESubSectionSeasonal NVARCHAR(12) = NULL,
    @ESubSectionOfSeasonal NVARCHAR(12) = NULL,
    @EQuarterNo NVARCHAR(20) = NULL,
    @EClubMember BIT = NULL,
    @ERetainingAdvance NVARCHAR(20) = NULL,
    @ERetainingInterest NVARCHAR(20) = NULL,
    @ERetainingLoan DECIMAL(18,4) = NULL,
    @ERetainingBipfLoan DECIMAL(18,4) = NULL,
    @EReasonOfLeaving NVARCHAR(100) = NULL,
    @EAbsentDaysOp DECIMAL(18,4) = NULL,
    @EGuardianName NVARCHAR(50) = NULL,
    @EGuardianAdd NVARCHAR(50) = NULL,
    @EGuardianRelation NVARCHAR(30) = NULL,
    @EExGratiaAmount DECIMAL(18,4) = NULL,
    @EDoaQuarterI DATETIME = NULL,
    @EDoaQuarterII DATETIME = NULL,
    @EQuarterSize DECIMAL(18,4) = NULL,
    @EQuarterPlace NVARCHAR(12) = NULL,
    @ERefFormNoGgca NVARCHAR(80) = NULL,
    @EShiftStartOffSeason NVARCHAR(6) = NULL,
    @EWeeklyOffOffSeason TINYINT = NULL,
    @ELeaveCFNotApplicable BIT = NULL,
    @EDistSugarQty DECIMAL(18,4) = NULL,
    @EDueLeavePaidUpto DATETIME = NULL,
    @EBonusNotPayable BIT = NULL,
    @EImpAcCode NVARCHAR(10) = NULL,
    @EMobileNo NVARCHAR(20) = NULL,
    @EIfscCode NVARCHAR(30) = NULL,
    @EFhRelation NVARCHAR(50) = NULL,
    @EPenClosDate DATE = NULL,
    @ELeavingReason NVARCHAR(160) = NULL,
    @ECardType TINYINT = NULL,
    @EFlexibleTimingAllowed BIT = NULL,
    @EEmailAddress NVARCHAR(40) = NULL,
    @EPhysical BIT = NULL,
    @ESuspention BIT = NULL,
    @EUanNumber NVARCHAR(40) = NULL,
    @EAadharNo NVARCHAR(32) = NULL,
    @EFixedPf BIT = NULL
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
			INSERT INTO [HRMS].[EMPLOYEE] ([E_CODE], [E_FIRST_NAME], [E_MIDDLE_NAME], [E_LAST_NAME], [E_FATHER], [E_MOTHER], [E_DOB], [E_DOJ], [E_CON_DATE], [E_DOR], [E_PADD], [E_CADD], [E_SECTION], [E_GRADE], [E_BASIC], [E_NOMINEE1], [E_NOMINEE2], [E_RELATIONSHIP1], [E_RELATIONSHIP2], [E_PAN_NO], [E_ACCOUNT], [E_CATEGORY], [E_DESIG], [E_PAY_MODE], [E_NOMINEE1_DOB], [E_NOMINEE2_DOB], [E_SHARE1], [E_PENSION_MEMBER], [E_FAMILY_PENSION_NO], [E_PF_EMP_OP], [E_PF_ER_OP], [E_PF_OP_DATE], [E_PF_CLOS_DATE], [E_SEX], [E_PLI_NUMBER], [E_WEEKLY_OFF], [E_OVER_TIME], [E_OVER_TIME_RATE], [E_MARRIED], [E_DOM], [E_PLACE_BIRTH], [E_BLOOD_GROUP], [E_RELIGION], [E_CASTE], [E_CARD_NUMBER], [E_PHOTO], [E_SEASONAL], [E_RELIEVER], [E_SKILL_TYPE], [E_CLASS], [E_LOCK], [E_EXP_DATE], [E_REGISTER_NO], [E_GRATUITY_POLICY_NO], [E_SA_AC_CODE], [E_LOAN_AC_CODE], [E_DETAIL_HEAD_CODE], [E_CC_CODE], [E_TDS_AC_CODE], [E_SERVICE_LEAVE_DATE], [E_TERMINATION_DATE], [E_STATION], [E_NON_PF], [E_Shift_Start], [e_name], [e_pfno], [e_bank], [E_OF_Season_Basic], [E_Leave_Category], [roll_status], [e_gratuity_lic_id], [e_SUPER_lic_id], [E_DEPARTMENT], [E_SubSection_Seasonal], [E_SubSection_OfSeasonal], [E_QUARTER_NO], [E_Club_Member], [e_retaining_advance], [e_retaining_interest], [e_retaining_loan], [e_retaining_bipf_loan], [E_Reason_Of_Leaving], [E_AbsentDays_OP], [E_Guardian_Name], [E_Guardian_Add], [E_Guardian_Relation], [E_EX_GRATIA_AMOUNT], [E_DOA_QuarterI], [E_DOA_QuarterII], [E_QuarterSize], [E_QuarterPlace], [E_Ref_Form_No_GGCA], [E_Shift_Start_OffSeason], [E_WEEKLY_OFF_OffSeason], [E_LeaveCF_Not_Applicable], [E_Dist_Sugar_Qty], [E_Due_Leave_PaidUpto], [E_Bonus_Not_Payable], [E_IMP_AC_CODE], [E_Mobile_No], [E_IFSC_CODE], [E_FH_RELATION], [E_PEN_CLOS_DATE], [E_LEAVING_REASON], [E_Card_type], [E_Flexible_Timing_Allowed], [E_EmailAddress], [E_physical], [E_Suspention], [E_UAN_Number], [E_Aadhar_No], [E_FIXED_PF])
			VALUES (@ECode, @EFirstName, @EMiddleName, @ELastName, @EFather, @EMother, @EDob, @EDoj, @EConDate, @EDor, @EPadd, @ECadd, @ESection, @EGrade, @EBasic, @ENominee1, @ENominee2, @ERelationship1, @ERelationship2, @EPanNo, @EAccount, @ECategory, @EDesig, @EPayMode, @ENominee1Dob, @ENominee2Dob, @EShare1, @EPensionMember, @EFamilyPensionNo, @EPfEmpOp, @EPfErOp, @EPfOpDate, @EPfClosDate, @ESex, @EPliNumber, @EWeeklyOff, @EOverTime, @EOverTimeRate, @EMarried, @EDom, @EPlaceBirth, @EBloodGroup, @EReligion, @ECaste, @ECardNumber, @EPhoto, @ESeasonal, @EReliever, @ESkillType, @EClass, @ELock, @EExpDate, @ERegisterNo, @EGratuityPolicyNo, @ESaAcCode, @ELoanAcCode, @EDetailHeadCode, @ECcCode, @ETdsAcCode, @EServiceLeaveDate, @ETerminationDate, @EStation, @ENonPf, @EShiftStart, @EName, @EPfno, @EBank, @EOfSeasonBasic, @ELeaveCategory, @RollStatus, @EGratuityLicId, @ESuperLicId, @EDepartment, @ESubSectionSeasonal, @ESubSectionOfSeasonal, @EQuarterNo, @EClubMember, @ERetainingAdvance, @ERetainingInterest, @ERetainingLoan, @ERetainingBipfLoan, @EReasonOfLeaving, @EAbsentDaysOp, @EGuardianName, @EGuardianAdd, @EGuardianRelation, @EExGratiaAmount, @EDoaQuarterI, @EDoaQuarterII, @EQuarterSize, @EQuarterPlace, @ERefFormNoGgca, @EShiftStartOffSeason, @EWeeklyOffOffSeason, @ELeaveCFNotApplicable, @EDistSugarQty, @EDueLeavePaidUpto, @EBonusNotPayable, @EImpAcCode, @EMobileNo, @EIfscCode, @EFhRelation, @EPenClosDate, @ELeavingReason, @ECardType, @EFlexibleTimingAllowed, @EEmailAddress, @EPhysical, @ESuspention, @EUanNumber, @EAadharNo, @EFixedPf);
		SELECT
			  Message = 'EMPLOYEE saved successfully.'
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
/****** Object:  StoredProcedure [HRMS].[HRMS_Employee_Update]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 29 Jun 2026
-- DESCRIPTION  : IT WILL UPDATE EMPLOYEE DATA
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_Employee_Update]
    @ECode NVARCHAR(12),
    @EFirstName				 NVARCHAR(30) = NULL,
    @EMiddleName				 NVARCHAR(30) = NULL,
    @ELastName				 NVARCHAR(40) = NULL,
    @EFather				 NVARCHAR(60) = NULL,
    @EMother				 NVARCHAR(60) = NULL,
    @EDob				 DATETIME = NULL,
    @EDoj				 DATETIME = NULL,
    @EConDate				 DATETIME = NULL,
    @EDor				 DATETIME = NULL,
    @EPadd				 NVARCHAR(510) = NULL,
    @ECadd				 NVARCHAR(510) = NULL,
    @ESection				 NVARCHAR(12) = NULL,
    @EGrade				 NVARCHAR(12) = NULL,
    @EBasic				 DECIMAL(18,4) = NULL,
    @ENominee1				 NVARCHAR(60) = NULL,
    @ENominee2				 NVARCHAR(40) = NULL,
    @ERelationship1				 NVARCHAR(60) = NULL,
    @ERelationship2				 NVARCHAR(60) = NULL,
    @EPanNo				 NVARCHAR(20) = NULL,
    @EAccount				 NVARCHAR(40) = NULL,
    @ECategory				 NVARCHAR(12) = NULL,
    @EDesig				 NVARCHAR(12) = NULL,
    @EPayMode				 TINYINT = NULL,
    @ENominee1Dob				 DATETIME = NULL,
    @ENominee2Dob				 DATETIME = NULL,
    @EShare1				 TINYINT = NULL,
    @EPensionMember				 BIT = NULL,
    @EFamilyPensionNo				 INT = NULL,
    @EPfEmpOp				 DECIMAL(18,4) = NULL,
    @EPfErOp				 DECIMAL(18,4) = NULL,
    @EPfOpDate				 DATETIME = NULL,
    @EPfClosDate				 DATETIME = NULL,
    @ESex				 BIT = NULL,
    @EPliNumber				 NVARCHAR(20) = NULL,
    @EWeeklyOff				 TINYINT = NULL,
    @EOverTime				 BIT = NULL,
    @EOverTimeRate				 DECIMAL(18,4) = NULL,
    @EMarried				 TINYINT = NULL,
    @EDom				 DATETIME = NULL,
    @EPlaceBirth				 NVARCHAR(12) = NULL,
    @EBloodGroup				 NVARCHAR(6) = NULL,
    @EReligion				 NVARCHAR(12) = NULL,
    @ECaste				 NVARCHAR(12) = NULL,
    @ECardNumber				 INT = NULL,
    @EPhoto				 VARBINARY(MAX) = NULL,
    @ESeasonal				 BIT = NULL,
    @EReliever				 TINYINT = NULL,
    @ESkillType				 TINYINT = NULL,
    @EClass				 NVARCHAR(12) = NULL,
    @ELock				 BIT = NULL,
    @EExpDate				 DATETIME = NULL,
    @ERegisterNo				 NVARCHAR(12) = NULL,
    @EGratuityPolicyNo				 NVARCHAR(20) = NULL,
    @ESaAcCode				 NVARCHAR(10) = NULL,
    @ELoanAcCode				 NVARCHAR(10) = NULL,
    @EDetailHeadCode				 NVARCHAR(6) = NULL,
    @ECcCode				 SMALLINT = NULL,
    @ETdsAcCode				 NVARCHAR(10) = NULL,
    @EServiceLeaveDate				 DATETIME = NULL,
    @ETerminationDate				 DATETIME = NULL,
    @EStation				 NVARCHAR(10) = NULL,
    @ENonPf				 BIT = NULL,
    @EShiftStart				 NVARCHAR(20) = NULL,
    @EName				 NVARCHAR(160) = NULL,
    @EPfno				 NVARCHAR(50) = NULL,
    @EBank				 NVARCHAR(20) = NULL,
    @EOfSeasonBasic				 DECIMAL(18,4) = NULL,
    @ELeaveCategory				 NVARCHAR(12) = NULL,
    @RollStatus				 INT = NULL,
    @EGratuityLicId				 NVARCHAR(20) = NULL,
    @ESuperLicId				 NVARCHAR(20) = NULL,
    @EDepartment				 NVARCHAR(12) = NULL,
    @ESubSectionSeasonal				 NVARCHAR(12) = NULL,
    @ESubSectionOfSeasonal				 NVARCHAR(12) = NULL,
    @EQuarterNo				 NVARCHAR(20) = NULL,
    @EClubMember				 BIT = NULL,
    @ERetainingAdvance				 NVARCHAR(20) = NULL,
    @ERetainingInterest				 NVARCHAR(20) = NULL,
    @ERetainingLoan				 DECIMAL(18,4) = NULL,
    @ERetainingBipfLoan				 DECIMAL(18,4) = NULL,
    @EReasonOfLeaving				 NVARCHAR(100) = NULL,
    @EAbsentDaysOp				 DECIMAL(18,4) = NULL,
    @EGuardianName				 NVARCHAR(50) = NULL,
    @EGuardianAdd				 NVARCHAR(50) = NULL,
    @EGuardianRelation				 NVARCHAR(30) = NULL,
    @EExGratiaAmount				 DECIMAL(18,4) = NULL,
    @EDoaQuarterI				 DATETIME = NULL,
    @EDoaQuarterII				 DATETIME = NULL,
    @EQuarterSize				 DECIMAL(18,4) = NULL,
    @EQuarterPlace				 NVARCHAR(12) = NULL,
    @ERefFormNoGgca				 NVARCHAR(80) = NULL,
    @EShiftStartOffSeason				 NVARCHAR(6) = NULL,
    @EWeeklyOffOffSeason				 TINYINT = NULL,
    @ELeaveCFNotApplicable				 BIT = NULL,
    @EDistSugarQty				 DECIMAL(18,4) = NULL,
    @EDueLeavePaidUpto				 DATETIME = NULL,
    @EBonusNotPayable				 BIT = NULL,
    @EImpAcCode				 NVARCHAR(10) = NULL,
    @EMobileNo				 NVARCHAR(20) = NULL,
    @EIfscCode				 NVARCHAR(30) = NULL,
    @EFhRelation				 NVARCHAR(50) = NULL,
    @EPenClosDate				 DATE = NULL,
    @ELeavingReason				 NVARCHAR(160) = NULL,
    @ECardType				 TINYINT = NULL,
    @EFlexibleTimingAllowed				 BIT = NULL,
    @EEmailAddress				 NVARCHAR(40) = NULL,
    @EPhysical				 BIT = NULL,
    @ESuspention				 BIT = NULL,
    @EUanNumber				 NVARCHAR(40) = NULL,
    @EAadharNo				 NVARCHAR(32) = NULL,
    @EFixedPf				 BIT = NULL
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
			FROM [HRMS].[EMPLOYEE]
			WHERE [E_CODE] = @ECode
		)
		BEGIN
			SELECT
			  Message  = 'EMPLOYEE not found.'
			, Success  = 'FALSE'
			, Code     = '404';
			RETURN;
		END
			UPDATE [HRMS].[EMPLOYEE]
			SET
			[E_FIRST_NAME]		 = @EFirstName,
           [E_MIDDLE_NAME]		 = @EMiddleName,
           [E_LAST_NAME]		 = @ELastName,
           [E_FATHER]		 = @EFather,
           [E_MOTHER]		 = @EMother,
           [E_DOB]		 = @EDob,
           [E_DOJ]		 = @EDoj,
           [E_CON_DATE]		 = @EConDate,
           [E_DOR]		 = @EDor,
           [E_PADD]		 = @EPadd,
           [E_CADD]		 = @ECadd,
           [E_SECTION]		 = @ESection,
           [E_GRADE]		 = @EGrade,
           [E_BASIC]		 = @EBasic,
           [E_NOMINEE1]		 = @ENominee1,
           [E_NOMINEE2]		 = @ENominee2,
           [E_RELATIONSHIP1]		 = @ERelationship1,
           [E_RELATIONSHIP2]		 = @ERelationship2,
           [E_PAN_NO]		 = @EPanNo,
           [E_ACCOUNT]		 = @EAccount,
           [E_CATEGORY]		 = @ECategory,
           [E_DESIG]		 = @EDesig,
           [E_PAY_MODE]		 = @EPayMode,
           [E_NOMINEE1_DOB]		 = @ENominee1Dob,
           [E_NOMINEE2_DOB]		 = @ENominee2Dob,
           [E_SHARE1]		 = @EShare1,
           [E_PENSION_MEMBER]		 = @EPensionMember,
           [E_FAMILY_PENSION_NO]		 = @EFamilyPensionNo,
           [E_PF_EMP_OP]		 = @EPfEmpOp,
           [E_PF_ER_OP]		 = @EPfErOp,
           [E_PF_OP_DATE]		 = @EPfOpDate,
           [E_PF_CLOS_DATE]		 = @EPfClosDate,
           [E_SEX]		 = @ESex,
           [E_PLI_NUMBER]		 = @EPliNumber,
           [E_WEEKLY_OFF]		 = @EWeeklyOff,
           [E_OVER_TIME]		 = @EOverTime,
           [E_OVER_TIME_RATE]		 = @EOverTimeRate,
           [E_MARRIED]		 = @EMarried,
           [E_DOM]		 = @EDom,
           [E_PLACE_BIRTH]		 = @EPlaceBirth,
           [E_BLOOD_GROUP]		 = @EBloodGroup,
           [E_RELIGION]		 = @EReligion,
           [E_CASTE]		 = @ECaste,
           [E_CARD_NUMBER]		 = @ECardNumber,
           [E_PHOTO]		 = @EPhoto,
           [E_SEASONAL]		 = @ESeasonal,
           [E_RELIEVER]		 = @EReliever,
           [E_SKILL_TYPE]		 = @ESkillType,
           [E_CLASS]		 = @EClass,
           [E_LOCK]		 = @ELock,
           [E_EXP_DATE]		 = @EExpDate,
           [E_REGISTER_NO]		 = @ERegisterNo,
           [E_GRATUITY_POLICY_NO]		 = @EGratuityPolicyNo,
           [E_SA_AC_CODE]		 = @ESaAcCode,
           [E_LOAN_AC_CODE]		 = @ELoanAcCode,
           [E_DETAIL_HEAD_CODE]		 = @EDetailHeadCode,
           [E_CC_CODE]		 = @ECcCode,
           [E_TDS_AC_CODE]		 = @ETdsAcCode,
           [E_SERVICE_LEAVE_DATE]		 = @EServiceLeaveDate,
           [E_TERMINATION_DATE]		 = @ETerminationDate,
           [E_STATION]		 = @EStation,
           [E_NON_PF]		 = @ENonPf,
           [E_Shift_Start]		 = @EShiftStart,
           [e_name]		 = @EName,
           [e_pfno]		 = @EPfno,
           [e_bank]		 = @EBank,
           [E_OF_Season_Basic]		 = @EOfSeasonBasic,
           [E_Leave_Category]		 = @ELeaveCategory,
           [roll_status]		 = @RollStatus,
           [e_gratuity_lic_id]		 = @EGratuityLicId,
           [e_SUPER_lic_id]		 = @ESuperLicId,
           [E_DEPARTMENT]		 = @EDepartment,
           [E_SubSection_Seasonal]		 = @ESubSectionSeasonal,
           [E_SubSection_OfSeasonal]		 = @ESubSectionOfSeasonal,
           [E_QUARTER_NO]		 = @EQuarterNo,
           [E_Club_Member]		 = @EClubMember,
           [e_retaining_advance]		 = @ERetainingAdvance,
           [e_retaining_interest]		 = @ERetainingInterest,
           [e_retaining_loan]		 = @ERetainingLoan,
           [e_retaining_bipf_loan]		 = @ERetainingBipfLoan,
           [E_Reason_Of_Leaving]		 = @EReasonOfLeaving,
           [E_AbsentDays_OP]		 = @EAbsentDaysOp,
           [E_Guardian_Name]		 = @EGuardianName,
           [E_Guardian_Add]		 = @EGuardianAdd,
           [E_Guardian_Relation]		 = @EGuardianRelation,
           [E_EX_GRATIA_AMOUNT]		 = @EExGratiaAmount,
           [E_DOA_QuarterI]		 = @EDoaQuarterI,
           [E_DOA_QuarterII]		 = @EDoaQuarterII,
           [E_QuarterSize]		 = @EQuarterSize,
           [E_QuarterPlace]		 = @EQuarterPlace,
           [E_Ref_Form_No_GGCA]		 = @ERefFormNoGgca,
           [E_Shift_Start_OffSeason]		 = @EShiftStartOffSeason,
           [E_WEEKLY_OFF_OffSeason]		 = @EWeeklyOffOffSeason,
           [E_LeaveCF_Not_Applicable]		 = @ELeaveCFNotApplicable,
           [E_Dist_Sugar_Qty]		 = @EDistSugarQty,
           [E_Due_Leave_PaidUpto]		 = @EDueLeavePaidUpto,
           [E_Bonus_Not_Payable]		 = @EBonusNotPayable,
           [E_IMP_AC_CODE]		 = @EImpAcCode,
           [E_Mobile_No]		 = @EMobileNo,
           [E_IFSC_CODE]		 = @EIfscCode,
           [E_FH_RELATION]		 = @EFhRelation,
           [E_PEN_CLOS_DATE]		 = @EPenClosDate,
           [E_LEAVING_REASON]		 = @ELeavingReason,
           [E_Card_type]		 = @ECardType,
           [E_Flexible_Timing_Allowed]		 = @EFlexibleTimingAllowed,
           [E_EmailAddress]		 = @EEmailAddress,
           [E_physical]		 = @EPhysical,
           [E_Suspention]		 = @ESuspention,
           [E_UAN_Number]		 = @EUanNumber,
           [E_Aadhar_No]		 = @EAadharNo,
           [E_FIXED_PF]		 = @EFixedPf
			WHERE [E_CODE] = @ECode;
		SELECT
			  Message = 'EMPLOYEE updated successfully.'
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
/****** Object:  StoredProcedure [HRMS].[HRMS_Grade_Delete]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 26 Jun 2026
-- DESCRIPTION  : IT WILL DELETE GRADE DATA
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_Grade_Delete]
(
	@GCode NVARCHAR(12)
)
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
				FROM [HRMS].[GRADE]
				WHERE [G_CODE] = @GCode
		)
		BEGIN
			SELECT
			  Message  = 'GRADE not found.'
			, Success  = 'FALSE'
			, Code     = '404';
			RETURN;
		END
			DELETE FROM [HRMS].[GRADE]
			WHERE [G_CODE] = @GCode;
		SELECT
			  Message = 'GRADE deleted successfully.'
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
/****** Object:  StoredProcedure [HRMS].[HRMS_Grade_Get]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 26 Jun 2026
-- DESCRIPTION  : IT WILL GET GRADE DATA BY [HRMS].[HRMS_Grade_Get]
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_Grade_Get]
(
	@GCode NVARCHAR(12)
)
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
			SELECT 
				[G_CODE] AS [GCode]
				, [G_INITIAL] AS [GInitial]
				, [G_1INCR] AS [G1incr]
				, [G_1SAL] AS [G1sal]
				, [G_2INCR] AS [G2incr]
				, [G_2SAL] AS [G2sal]
				, [G_3INCR] AS [G3incr]
				, [G_3SAL] AS [G3sal]
				, [G_NAME] AS [GName]
			FROM [HRMS].[GRADE]
			WHERE [G_CODE] = @GCode;
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Grade_GetAll]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 26 Jun 2026
-- DESCRIPTION  : IT WILL GET ALL GRADE DATA 
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_Grade_GetAll]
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
			SELECT 
				  [G_CODE] AS [GCode]
				, [G_INITIAL] AS [GInitial]
				, [G_1INCR] AS [G1incr]
				, [G_1SAL] AS [G1sal]
				, [G_2INCR] AS [G2incr]
				, [G_2SAL] AS [G2sal]
				, [G_3INCR] AS [G3incr]
				, [G_3SAL] AS [G3sal]
				, [G_NAME] AS [GName]
			FROM [HRMS].[GRADE]
			ORDER BY [G_CODE] DESC;
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Grade_Insert]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 26 Jun 2026
-- DESCRIPTION  : IT WILL INSERT GRADE DATA
-- ======================================================================
CREATE   PROCEDURE  [HRMS].[HRMS_Grade_Insert]
(
      @GCode		NVARCHAR(12)
    , @GInitial		DECIMAL(18,4)
    , @G1incr		DECIMAL(18,4) = NULL
    , @G1sal		DECIMAL(18,4) = NULL
    , @G2incr		DECIMAL(18,4) = NULL
    , @G2sal		DECIMAL(18,4) = NULL
    , @G3incr		DECIMAL(18,4) = NULL
    , @G3sal		DECIMAL(18,4) = NULL
    , @GName		NVARCHAR(60)
)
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
			INSERT INTO [HRMS].[GRADE] 
			(
				  [G_CODE]
				, [G_INITIAL]
				, [G_1INCR]
				, [G_1SAL]
				, [G_2INCR]
				, [G_2SAL]
				, [G_3INCR]
				, [G_3SAL]
				, [G_NAME]
			)
			VALUES 
			(
				  @GCode
				, @GInitial
				, @G1incr
				, @G1sal
				, @G2incr
				, @G2sal
				, @G3incr
				, @G3sal
				, @GName
			);
		SELECT
			  Message = 'GRADE saved successfully.'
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
/****** Object:  StoredProcedure [HRMS].[HRMS_Grade_Update]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 26 Jun 2026
-- DESCRIPTION  : IT WILL UPDATE GRADE DATA
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_Grade_Update]
(
	  @GCode		NVARCHAR(12)
    , @GInitial		DECIMAL(18,4)
    , @G1incr		DECIMAL(18,4) = NULL
    , @G1sal		DECIMAL(18,4) = NULL
    , @G2incr		DECIMAL(18,4) = NULL
    , @G2sal		DECIMAL(18,4) = NULL
    , @G3incr		DECIMAL(18,4) = NULL
    , @G3sal		DECIMAL(18,4) = NULL
    , @GName		NVARCHAR(60)
)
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
			FROM [HRMS].[GRADE]
			WHERE [G_CODE] = @GCode
		)
		BEGIN
			SELECT
			  Message  = 'GRADE not found.'
			, Success  = 'FALSE'
			, Code     = '404';
			RETURN;
		END
			UPDATE [HRMS].[GRADE]
			SET
				[G_INITIAL]		 = @GInitial,
				[G_1INCR]		 = @G1incr,
				[G_1SAL]		 = @G1sal,
				[G_2INCR]		 = @G2incr,
				[G_2SAL]		 = @G2sal,
				[G_3INCR]		 = @G3incr,
				[G_3SAL]		 = @G3sal,
				[G_NAME]		 = @GName
			WHERE [G_CODE] = @GCode;
		SELECT
			  Message = 'GRADE updated successfully.'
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
/****** Object:  StoredProcedure [HRMS].[HRMS_Holiday_Delete]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 29 Jun 2026
-- DESCRIPTION  : IT WILL DELETE HOLIDAY DATA
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_Holiday_Delete]
	@HyDate NVARCHAR(30)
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
				FROM [HRMS].[HOLIDAY]
				WHERE [HY_DATE] = @HyDate
		)
		BEGIN
			SELECT
			  Message  = 'HOLIDAY not found.'
			, Success  = 'FALSE'
			, Code     = '404';
			RETURN;
		END
			DELETE FROM [HRMS].[HOLIDAY]
			WHERE [HY_DATE] = @HyDate;
		SELECT
			  Message = 'HOLIDAY deleted successfully.'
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
/****** Object:  StoredProcedure [HRMS].[HRMS_Holiday_Get]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 29 Jun 2026
-- DESCRIPTION  : IT WILL GET HOLIDAY DATA BY [HRMS].[HRMS_Holiday_Get]
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_Holiday_Get]
    @HyDate DATETIME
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
			SELECT [HY_DATE] AS [HyDate], [HY_REASON] AS [HyReason], [hy_noofdays] AS [HyNoofdays], [hy_gudgetedholiday] AS [HyGudgetedholiday]
			FROM [HRMS].[HOLIDAY]
			WHERE [HY_DATE] = @HyDate;
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Holiday_GetAll]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 29 Jun 2026
-- DESCRIPTION  : IT WILL GET ALL HOLIDAY DATA 
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_Holiday_GetAll]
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
			SELECT [HY_DATE] AS [HyDate], [HY_REASON] AS [HyReason], [hy_noofdays] AS [HyNoofdays], [hy_gudgetedholiday] AS [HyGudgetedholiday]
			FROM [HRMS].[HOLIDAY]
			ORDER BY [HY_DATE] DESC;
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Holiday_Insert]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 29 Jun 2026
-- DESCRIPTION  : IT WILL INSERT HOLIDAY DATA
-- ======================================================================
CREATE   PROCEDURE  [HRMS].[HRMS_Holiday_Insert]
    @HyDate DATETIME,
    @HyReason VARCHAR(50),
    @HyNoofdays NVARCHAR(36) = NULL,
    @HyGudgetedholiday NVARCHAR(36) = NULL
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
			INSERT INTO [HRMS].[HOLIDAY] ([HY_DATE], [HY_REASON], [hy_noofdays], [hy_gudgetedholiday])
			VALUES (@HyDate, @HyReason, @HyNoofdays, @HyGudgetedholiday);
		SELECT
			  Message = 'HOLIDAY saved successfully.'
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
/****** Object:  StoredProcedure [HRMS].[HRMS_Holiday_Update]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 29 Jun 2026
-- DESCRIPTION  : IT WILL UPDATE HOLIDAY DATA
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_Holiday_Update]
    @HyDate					NVARCHAR(30),
    @HyReason				VARCHAR(50),
    @HyNoofdays				NVARCHAR(36) = NULL,
    @HyGudgetedholiday		NVARCHAR(36) = NULL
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
			FROM [HRMS].[HOLIDAY]
			WHERE [HY_DATE] = @HyDate
		)
		BEGIN
			SELECT
			  Message  = 'HOLIDAY not found.'
			, Success  = 'FALSE'
			, Code     = '404';
			RETURN;
		END
			UPDATE [HRMS].[HOLIDAY]
			SET
			[HY_REASON]		 = @HyReason,
			[hy_noofdays]		 = @HyNoofdays,
			[hy_gudgetedholiday]		 = @HyGudgetedholiday
			WHERE [HY_DATE] = @HyDate;
		SELECT
			  Message = 'HOLIDAY updated successfully.'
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
/****** Object:  StoredProcedure [HRMS].[HRMS_LeaveCategory_Delete]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 29 Jun 2026
-- DESCRIPTION  : IT WILL DELETE LEAVE_CATEGORY DATA
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_LeaveCategory_Delete]
	@LcCode NVARCHAR(12)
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
				FROM [HRMS].[LEAVE_CATEGORY]
				WHERE [LC_CODE] = @LcCode
		)
		BEGIN
			SELECT
			  Message  = 'LEAVE_CATEGORY not found.'
			, Success  = 'FALSE'
			, Code     = '404';
			RETURN;
		END
			DELETE FROM [HRMS].[LEAVE_CATEGORY]
			WHERE [LC_CODE] = @LcCode;
		SELECT
			  Message = 'LEAVE_CATEGORY deleted successfully.'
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
/****** Object:  StoredProcedure [HRMS].[HRMS_LeaveCategory_Get]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 29 Jun 2026
-- DESCRIPTION  : IT WILL GET LEAVE_CATEGORY DATA BY [HRMS].[HRMS_LeaveCategory_Get]
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_LeaveCategory_Get]
    @LcCode NVARCHAR(12)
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
			SELECT [LC_CODE] AS [LcCode], [LC_NAME] AS [LcName], [LC_SL_Not_Allow] AS [LcSlNotAllow]
			FROM [HRMS].[LEAVE_CATEGORY]
			WHERE [LC_CODE] = @LcCode;
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_LeaveCategory_GetAll]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 29 Jun 2026
-- DESCRIPTION  : IT WILL GET ALL LEAVE_CATEGORY DATA 
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_LeaveCategory_GetAll]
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
			SELECT [LC_CODE] AS [LcCode], [LC_NAME] AS [LcName], [LC_SL_Not_Allow] AS [LcSlNotAllow]
			FROM [HRMS].[LEAVE_CATEGORY]
			ORDER BY [LC_CODE] DESC;
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_LeaveCategory_Insert]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 29 Jun 2026
-- DESCRIPTION  : IT WILL INSERT LEAVE_CATEGORY DATA
-- ======================================================================
CREATE   PROCEDURE  [HRMS].[HRMS_LeaveCategory_Insert]
    @LcCode NVARCHAR(12),
    @LcName NVARCHAR(60),
    @LcSlNotAllow BIT = NULL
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
			INSERT INTO [HRMS].[LEAVE_CATEGORY] ([LC_CODE], [LC_NAME], [LC_SL_Not_Allow])
			VALUES (@LcCode, @LcName, @LcSlNotAllow);
		SELECT
			  Message = 'LEAVE_CATEGORY saved successfully.'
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
/****** Object:  StoredProcedure [HRMS].[HRMS_LeaveCategory_Update]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 29 Jun 2026
-- DESCRIPTION  : IT WILL UPDATE LEAVE_CATEGORY DATA
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_LeaveCategory_Update]
    @LcCode NVARCHAR(12),
    @LcName				 NVARCHAR(60),
    @LcSlNotAllow				 BIT = NULL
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
			FROM [HRMS].[LEAVE_CATEGORY]
			WHERE [LC_CODE] = @LcCode
		)
		BEGIN
			SELECT
			  Message  = 'LEAVE_CATEGORY not found.'
			, Success  = 'FALSE'
			, Code     = '404';
			RETURN;
		END
			UPDATE [HRMS].[LEAVE_CATEGORY]
			SET
			[LC_NAME]		 = @LcName,
           [LC_SL_Not_Allow]		 = @LcSlNotAllow
			WHERE [LC_CODE] = @LcCode;
		SELECT
			  Message = 'LEAVE_CATEGORY updated successfully.'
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
/****** Object:  StoredProcedure [HRMS].[HRMS_LeaveRules_Delete]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 29 Jun 2026
-- DESCRIPTION  : IT WILL DELETE LEAVE_RULES DATA
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_LeaveRules_Delete]
	@LrCategory NVARCHAR(12),
    @LrLeave NVARCHAR(12)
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
				FROM [HRMS].[LEAVE_RULES]
				WHERE [LR_CATEGORY] = @LrCategory AND [LR_LEAVE] = @LrLeave
		)
		BEGIN
			SELECT
			  Message  = 'LEAVE_RULES not found.'
			, Success  = 'FALSE'
			, Code     = '404';
			RETURN;
		END
			DELETE FROM [HRMS].[LEAVE_RULES]
			WHERE [LR_CATEGORY] = @LrCategory AND [LR_LEAVE] = @LrLeave;
		SELECT
			  Message = 'LEAVE_RULES deleted successfully.'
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
/****** Object:  StoredProcedure [HRMS].[HRMS_LeaveRules_Get]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 29 Jun 2026
-- DESCRIPTION  : IT WILL GET LEAVE_RULES DATA BY [HRMS].[HRMS_LeaveRules_Get]
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_LeaveRules_Get]
    @LrCategory NVARCHAR(12),
    @LrLeave NVARCHAR(12)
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
			SELECT [LR_CATEGORY] AS [LrCategory], [LR_LEAVE] AS [LrLeave], [LR_MAX] AS [LrMax], [LR_INTERVAL] AS [LrInterval], [LR_WORKING] AS [LrWorking], [LR_CARRY] AS [LrCarry], [LR_EXCESS] AS [LrExcess], [LR_ENCASH] AS [LrEncash], [LR_EXP_DATE] AS [LrExpDate], [LR_CR_BEFORE] AS [LrCrBefore], [LR_START_ACTIVE] AS [LrStartActive], [LR_MAX_CF] AS [LrMaxCf]
			FROM [HRMS].[LEAVE_RULES]
			WHERE [LR_CATEGORY] = @LrCategory AND [LR_LEAVE] = @LrLeave;
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_LeaveRules_GetAll]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 29 Jun 2026
-- DESCRIPTION  : IT WILL GET ALL LEAVE_RULES DATA 
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_LeaveRules_GetAll]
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
			SELECT 
				  LR.[LR_CATEGORY] AS [LrCategory]
				, LR.[LR_LEAVE] AS [LrLeave]
				, LR.[LR_MAX] AS [LrMax]
				, LR.[LR_MAX_CF] AS [LrMaxCf]
				, LR.[LR_INTERVAL] AS [LrInterval]
				, LR.[LR_WORKING] AS [LrWorking]
				, LR.[LR_CARRY] AS [LrCarry]
				, LR.[LR_EXCESS] AS [LrExcess]
				, LR.[LR_ENCASH] AS [LrEncash]
				, LR.[LR_CR_BEFORE] AS [LrCrBefore]
				, [LR_START_ACTIVE] AS [LrStartActive]
				, [LR_EXP_DATE] AS [LrExpDate]
				--, CONVERT(NVARCHAR(20),LR.[LR_START_ACTIVE],103) AS [LrStartActive]
				--, CONVERT(NVARCHAR(20),LR.[LR_EXP_DATE],103) AS [LrExpDate]
				, LeaveHeadName = LH.LH_NAME
				, LeaveCategoryName = LC.LC_NAME
			FROM [HRMS].[LEAVE_RULES] LR
			LEFT OUTER JOIN [HRMS].[L_HEADS] LH ON LH.LH_CODE = LR.[LR_LEAVE]
			LEFT OUTER JOIN [HRMS].[LEAVE_CATEGORY] LC ON LC.LC_CODE = LR.[LR_CATEGORY]
			ORDER BY [LR_CATEGORY] DESC;
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_LeaveRules_Insert]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 29 Jun 2026
-- DESCRIPTION  : IT WILL INSERT LEAVE_RULES DATA
-- ======================================================================
CREATE   PROCEDURE  [HRMS].[HRMS_LeaveRules_Insert]
    @LrCategory NVARCHAR(12),
    @LrLeave NVARCHAR(12),
    @LrMax SMALLINT,
    @LrInterval SMALLINT,
    @LrWorking BIT,
    @LrCarry BIT = NULL,
    @LrExcess BIT = NULL,
    @LrEncash BIT = NULL,
    @LrExpDate DATETIME = NULL,
    @LrCrBefore BIT = NULL,
    @LrStartActive DATETIME = NULL,
    @LrMaxCf SMALLINT = NULL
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
			INSERT INTO [HRMS].[LEAVE_RULES] ([LR_CATEGORY], [LR_LEAVE], [LR_MAX], [LR_INTERVAL], [LR_WORKING], [LR_CARRY], [LR_EXCESS], [LR_ENCASH], [LR_EXP_DATE], [LR_CR_BEFORE], [LR_START_ACTIVE], [LR_MAX_CF])
			VALUES (@LrCategory, @LrLeave, @LrMax, @LrInterval, @LrWorking, @LrCarry, @LrExcess, @LrEncash, @LrExpDate, @LrCrBefore, @LrStartActive, @LrMaxCf);
		SELECT
			  Message = 'LEAVE_RULES saved successfully.'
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
/****** Object:  StoredProcedure [HRMS].[HRMS_LeaveRules_Update]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 29 Jun 2026
-- DESCRIPTION  : IT WILL UPDATE LEAVE_RULES DATA
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_LeaveRules_Update]
    @LrCategory NVARCHAR(12),
    @LrLeave NVARCHAR(12),
    @LrMax				 SMALLINT,
    @LrInterval				 SMALLINT,
    @LrWorking				 BIT,
    @LrCarry				 BIT = NULL,
    @LrExcess				 BIT = NULL,
    @LrEncash				 BIT = NULL,
    @LrExpDate				 DATETIME = NULL,
    @LrCrBefore				 BIT = NULL,
    @LrStartActive				 DATETIME = NULL,
    @LrMaxCf				 SMALLINT = NULL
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
			FROM [HRMS].[LEAVE_RULES]
			WHERE [LR_CATEGORY] = @LrCategory AND [LR_LEAVE] = @LrLeave
		)
		BEGIN
			SELECT
			  Message  = 'LEAVE_RULES not found.'
			, Success  = 'FALSE'
			, Code     = '404';
			RETURN;
		END
			UPDATE [HRMS].[LEAVE_RULES]
			SET
			[LR_MAX]		 = @LrMax,
           [LR_INTERVAL]		 = @LrInterval,
           [LR_WORKING]		 = @LrWorking,
           [LR_CARRY]		 = @LrCarry,
           [LR_EXCESS]		 = @LrExcess,
           [LR_ENCASH]		 = @LrEncash,
           [LR_EXP_DATE]		 = @LrExpDate,
           [LR_CR_BEFORE]		 = @LrCrBefore,
           [LR_START_ACTIVE]		 = @LrStartActive,
           [LR_MAX_CF]		 = @LrMaxCf
			WHERE [LR_CATEGORY] = @LrCategory AND [LR_LEAVE] = @LrLeave;
		SELECT
			  Message = 'LEAVE_RULES updated successfully.'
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
/****** Object:  StoredProcedure [HRMS].[HRMS_LeavingReason_Delete]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 29 Jun 2026
-- DESCRIPTION  : IT WILL DELETE Leaving_Reason DATA
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_LeavingReason_Delete]
	@LvCode NVARCHAR(10)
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
				FROM [HRMS].[Leaving_Reason]
				WHERE [LV_Code] = @LvCode
		)
		BEGIN
			SELECT
			  Message  = 'Leaving_Reason not found.'
			, Success  = 'FALSE'
			, Code     = '404';
			RETURN;
		END
			DELETE FROM [HRMS].[Leaving_Reason]
			WHERE [LV_Code] = @LvCode;
		SELECT
			  Message = 'Leaving_Reason deleted successfully.'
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
/****** Object:  StoredProcedure [HRMS].[HRMS_LeavingReason_Get]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 29 Jun 2026
-- DESCRIPTION  : IT WILL GET Leaving_Reason DATA BY [HRMS].[HRMS_LeavingReason_Get]
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_LeavingReason_Get]
    @LvCode NVARCHAR(10)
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
			SELECT [LV_Code] AS [LvCode], [LV_name] AS [LvName]
			FROM [HRMS].[Leaving_Reason]
			WHERE [LV_Code] = @LvCode;
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_LeavingReason_GetAll]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 29 Jun 2026
-- DESCRIPTION  : IT WILL GET ALL Leaving_Reason DATA 
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_LeavingReason_GetAll]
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
			SELECT [LV_Code] AS [LvCode], [LV_name] AS [LvName]
			FROM [HRMS].[Leaving_Reason]
			ORDER BY [LV_Code] DESC;
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_LeavingReason_Insert]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 29 Jun 2026
-- DESCRIPTION  : IT WILL INSERT Leaving_Reason DATA
-- ======================================================================
CREATE   PROCEDURE  [HRMS].[HRMS_LeavingReason_Insert]
    @LvCode NVARCHAR(10),
    @LvName NVARCHAR(60) = NULL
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
			INSERT INTO [HRMS].[Leaving_Reason] ([LV_Code], [LV_name])
			VALUES (@LvCode, @LvName);
		SELECT
			  Message = 'Leaving_Reason saved successfully.'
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
/****** Object:  StoredProcedure [HRMS].[HRMS_LeavingReason_Update]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 29 Jun 2026
-- DESCRIPTION  : IT WILL UPDATE Leaving_Reason DATA
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_LeavingReason_Update]
    @LvCode NVARCHAR(10),
    @LvName				 NVARCHAR(60) = NULL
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
			FROM [HRMS].[Leaving_Reason]
			WHERE [LV_Code] = @LvCode
		)
		BEGIN
			SELECT
			  Message  = 'Leaving_Reason not found.'
			, Success  = 'FALSE'
			, Code     = '404';
			RETURN;
		END
			UPDATE [HRMS].[Leaving_Reason]
			SET
			[LV_name]		 = @LvName
			WHERE [LV_Code] = @LvCode;
		SELECT
			  Message = 'Leaving_Reason updated successfully.'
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
/****** Object:  StoredProcedure [HRMS].[HRMS_LHeads_Delete]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 29 Jun 2026
-- DESCRIPTION  : IT WILL DELETE L_HEADS DATA
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_LHeads_Delete]
	@LhCode NVARCHAR(12)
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
				FROM [HRMS].[L_HEADS]
				WHERE [LH_CODE] = @LhCode
		)
		BEGIN
			SELECT
			  Message  = 'L_HEADS not found.'
			, Success  = 'FALSE'
			, Code     = '404';
			RETURN;
		END
			DELETE FROM [HRMS].[L_HEADS]
			WHERE [LH_CODE] = @LhCode;
		SELECT
			  Message = 'L_HEADS deleted successfully.'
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
/****** Object:  StoredProcedure [HRMS].[HRMS_LHeads_Get]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 29 Jun 2026
-- DESCRIPTION  : IT WILL GET L_HEADS DATA BY [HRMS].[HRMS_LHeads_Get]
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_LHeads_Get]
    @LhCode NVARCHAR(12)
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
			SELECT [LH_CODE] AS [LhCode], [LH_NAME] AS [LhName], [LH_HALF_DAY] AS [LhHalfDay], [lh_mark_rest] AS [LhMarkRest]
			FROM [HRMS].[L_HEADS]
			WHERE [LH_CODE] = @LhCode;
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_LHeads_GetAll]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 29 Jun 2026
-- DESCRIPTION  : IT WILL GET ALL L_HEADS DATA 
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_LHeads_GetAll]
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
			SELECT [LH_CODE] AS [LhCode], [LH_NAME] AS [LhName], [LH_HALF_DAY] AS [LhHalfDay], [lh_mark_rest] AS [LhMarkRest]
			FROM [HRMS].[L_HEADS]
			ORDER BY [LH_CODE] DESC;
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_LHeads_Insert]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 29 Jun 2026
-- DESCRIPTION  : IT WILL INSERT L_HEADS DATA
-- ======================================================================
CREATE   PROCEDURE  [HRMS].[HRMS_LHeads_Insert]
    @LhCode NVARCHAR(12),
    @LhName NVARCHAR(30),
    @LhHalfDay BIT,
    @LhMarkRest BIT = NULL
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
			INSERT INTO [HRMS].[L_HEADS] ([LH_CODE], [LH_NAME], [LH_HALF_DAY], [lh_mark_rest])
			VALUES (@LhCode, @LhName, @LhHalfDay, @LhMarkRest);
		SELECT
			  Message = 'L_HEADS saved successfully.'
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
/****** Object:  StoredProcedure [HRMS].[HRMS_LHeads_Update]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 29 Jun 2026
-- DESCRIPTION  : IT WILL UPDATE L_HEADS DATA
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_LHeads_Update]
    @LhCode NVARCHAR(12),
    @LhName				 NVARCHAR(30),
    @LhHalfDay				 BIT,
    @LhMarkRest				 BIT = NULL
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
			FROM [HRMS].[L_HEADS]
			WHERE [LH_CODE] = @LhCode
		)
		BEGIN
			SELECT
			  Message  = 'L_HEADS not found.'
			, Success  = 'FALSE'
			, Code     = '404';
			RETURN;
		END
			UPDATE [HRMS].[L_HEADS]
			SET
			[LH_NAME]		 = @LhName,
           [LH_HALF_DAY]		 = @LhHalfDay,
           [lh_mark_rest]		 = @LhMarkRest
			WHERE [LH_CODE] = @LhCode;
		SELECT
			  Message = 'L_HEADS updated successfully.'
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
/****** Object:  StoredProcedure [HRMS].[HRMS_LoanType_Delete]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 29 Jun 2026
-- DESCRIPTION  : IT WILL DELETE LOAN_TYPE DATA
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_LoanType_Delete]
	@LtCode NVARCHAR(12)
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
				FROM [HRMS].[LOAN_TYPE]
				WHERE [LT_CODE] = @LtCode
		)
		BEGIN
			SELECT
			  Message  = 'LOAN_TYPE not found.'
			, Success  = 'FALSE'
			, Code     = '404';
			RETURN;
		END
			DELETE FROM [HRMS].[LOAN_TYPE]
			WHERE [LT_CODE] = @LtCode;
		SELECT
			  Message = 'LOAN_TYPE deleted successfully.'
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
/****** Object:  StoredProcedure [HRMS].[HRMS_LoanType_Get]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 29 Jun 2026
-- DESCRIPTION  : IT WILL GET LOAN_TYPE DATA BY [HRMS].[HRMS_LoanType_Get]
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_LoanType_Get]
    @LtCode NVARCHAR(12)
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
			SELECT [LT_CODE] AS [LtCode], [LT_NAME] AS [LtName], [LT_INT_PERCENT] AS [LtIntPercent], [LT_TYPE] AS [LtType], [LT_AC_Code] AS [LtAcCode], [LT_SL_HEAD] AS [LtSlHead], [LT_Ded_Type] AS [LtDedType], [LT_Sequence] AS [LtSequence]
			FROM [HRMS].[LOAN_TYPE]
			WHERE [LT_CODE] = @LtCode;
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_LoanType_GetAll]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 29 Jun 2026
-- DESCRIPTION  : IT WILL GET ALL LOAN_TYPE DATA 
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_LoanType_GetAll]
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
			SELECT [LT_CODE] AS [LtCode], [LT_NAME] AS [LtName], [LT_INT_PERCENT] AS [LtIntPercent], [LT_TYPE] AS [LtType], [LT_AC_Code] AS [LtAcCode], [LT_SL_HEAD] AS [LtSlHead], [LT_Ded_Type] AS [LtDedType], [LT_Sequence] AS [LtSequence]
			FROM [HRMS].[LOAN_TYPE]
			ORDER BY [LT_CODE] DESC;
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_LoanType_Insert]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 29 Jun 2026
-- DESCRIPTION  : IT WILL INSERT LOAN_TYPE DATA
-- ======================================================================
CREATE   PROCEDURE  [HRMS].[HRMS_LoanType_Insert]
    @LtCode NVARCHAR(12),
    @LtName NVARCHAR(60),
    @LtIntPercent DECIMAL(18,4),
    @LtType TINYINT,
    @LtAcCode NVARCHAR(14) = NULL,
    @LtSlHead NVARCHAR(12) = NULL,
    @LtDedType SMALLINT = NULL,
    @LtSequence SMALLINT = NULL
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
			INSERT INTO [HRMS].[LOAN_TYPE] ([LT_CODE], [LT_NAME], [LT_INT_PERCENT], [LT_TYPE], [LT_AC_Code], [LT_SL_HEAD], [LT_Ded_Type], [LT_Sequence])
			VALUES (@LtCode, @LtName, @LtIntPercent, @LtType, @LtAcCode, @LtSlHead, @LtDedType, @LtSequence);
		SELECT
			  Message = 'LOAN_TYPE saved successfully.'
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
/****** Object:  StoredProcedure [HRMS].[HRMS_LoanType_Update]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 29 Jun 2026
-- DESCRIPTION  : IT WILL UPDATE LOAN_TYPE DATA
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_LoanType_Update]
    @LtCode NVARCHAR(12),
    @LtName				 NVARCHAR(60),
    @LtIntPercent				 DECIMAL(18,4),
    @LtType				 TINYINT,
    @LtAcCode				 NVARCHAR(14) = NULL,
    @LtSlHead				 NVARCHAR(12) = NULL,
    @LtDedType				 SMALLINT = NULL,
    @LtSequence				 SMALLINT = NULL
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
			FROM [HRMS].[LOAN_TYPE]
			WHERE [LT_CODE] = @LtCode
		)
		BEGIN
			SELECT
			  Message  = 'LOAN_TYPE not found.'
			, Success  = 'FALSE'
			, Code     = '404';
			RETURN;
		END
			UPDATE [HRMS].[LOAN_TYPE]
			SET
			[LT_NAME]		 = @LtName,
           [LT_INT_PERCENT]		 = @LtIntPercent,
           [LT_TYPE]		 = @LtType,
           [LT_AC_Code]		 = @LtAcCode,
           [LT_SL_HEAD]		 = @LtSlHead,
           [LT_Ded_Type]		 = @LtDedType,
           [LT_Sequence]		 = @LtSequence
			WHERE [LT_CODE] = @LtCode;
		SELECT
			  Message = 'LOAN_TYPE updated successfully.'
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
/****** Object:  StoredProcedure [HRMS].[HRMS_Location_Delete]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 26 Jun 2026
-- DESCRIPTION  : IT WILL DELETE LOCATION DATA
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_Location_Delete]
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
				FROM [HRMS].[LOCATION]
				WHERE [L_CODE] = @LCode
		)
		BEGIN
			SELECT
			  Message  = 'LOCATION not found.'
			, Success  = 'FALSE'
			, Code     = '404';
			RETURN;
		END
			DELETE FROM [HRMS].[LOCATION]
			WHERE [L_CODE] = @LCode;
		SELECT
			  Message = 'LOCATION deleted successfully.'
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
/****** Object:  StoredProcedure [HRMS].[HRMS_Location_Get]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 26 Jun 2026
-- DESCRIPTION  : IT WILL GET LOCATION DATA BY [HRMS].[HRMS_Location_Get]
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_Location_Get]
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
			SELECT 
				  [L_CODE] AS [LCode]
				, [L_NAME] AS [LName]
				, [L_MANPOWER] AS [LManpower]
			FROM [HRMS].[LOCATION]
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
/****** Object:  StoredProcedure [HRMS].[HRMS_Location_GetAll]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 26 Jun 2026
-- DESCRIPTION  : IT WILL GET ALL LOCATION DATA 
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_Location_GetAll]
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
			SELECT 
				  [L_CODE] AS [LCode]
				, [L_NAME] AS [LName]
				, [L_MANPOWER] AS [LManpower]
			FROM [HRMS].[LOCATION]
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
/****** Object:  StoredProcedure [HRMS].[HRMS_Location_Insert]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 26 Jun 2026
-- DESCRIPTION  : IT WILL INSERT LOCATION DATA
-- ======================================================================
CREATE   PROCEDURE  [HRMS].[HRMS_Location_Insert]
    @LCode TINYINT,
    @LName NVARCHAR(60),
    @LManpower INT = NULL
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
			INSERT INTO [HRMS].[LOCATION] 
			(
				  [L_CODE]
				, [L_NAME]
				, [L_MANPOWER]
			)
			VALUES 
			(
				  @LCode
				, @LName
				, @LManpower
			);
		SELECT
			  Message = 'LOCATION saved successfully.'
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
/****** Object:  StoredProcedure [HRMS].[HRMS_Location_Update]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 26 Jun 2026
-- DESCRIPTION  : IT WILL UPDATE LOCATION DATA
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_Location_Update]
    @LCode		TINYINT,
    @LName		NVARCHAR(60),
    @LManpower	INT = NULL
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
			FROM [HRMS].[LOCATION]
			WHERE [L_CODE] = @LCode
		)
		BEGIN
			SELECT
			  Message  = 'LOCATION not found.'
			, Success  = 'FALSE'
			, Code     = '404';
			RETURN;
		END
			UPDATE [HRMS].[LOCATION]
			SET
				[L_NAME]		= @LName,
				[L_MANPOWER]	= @LManpower
			WHERE [L_CODE] = @LCode;
		SELECT
			  Message = 'LOCATION updated successfully.'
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
/****** Object:  StoredProcedure [HRMS].[HRMS_MiscMaster_Delete]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 27 Jun 2026
-- DESCRIPTION  : IT WILL DELETE MISC_MASTER DATA
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_MiscMaster_Delete]
	@MsCode NVARCHAR(12)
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
				FROM [HRMS].[MISC_MASTER]
				WHERE [MS_CODE] = @MsCode
		)
		BEGIN
			SELECT
			  Message  = 'MISC_MASTER not found.'
			, Success  = 'FALSE'
			, Code     = '404';
			RETURN;
		END
			DELETE FROM [HRMS].[MISC_MASTER]
			WHERE [MS_CODE] = @MsCode;
		SELECT
			  Message = 'MISC_MASTER deleted successfully.'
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
/****** Object:  StoredProcedure [HRMS].[HRMS_MiscMaster_Get]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 27 Jun 2026
-- DESCRIPTION  : IT WILL GET MISC_MASTER DATA BY [HRMS].[HRMS_MiscMaster_Get]
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_MiscMaster_Get]
    @MsCode NVARCHAR(12)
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
			SELECT [MS_CODE] AS [MsCode], [MS_NAME] AS [MsName], [MS_TYPE] AS [MsType], [Ms_Fare] AS [MsFare]
			FROM [HRMS].[MISC_MASTER]
			WHERE [MS_CODE] = @MsCode;
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_MiscMaster_GetAll]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 27 Jun 2026
-- DESCRIPTION  : IT WILL GET ALL MISC_MASTER DATA 
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_MiscMaster_GetAll]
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
			SELECT [MS_CODE] AS [MsCode], [MS_NAME] AS [MsName], [MS_TYPE] AS [MsType], [Ms_Fare] AS [MsFare]
			FROM [HRMS].[MISC_MASTER]
			ORDER BY [MS_CODE] DESC;
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_MiscMaster_Insert]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 27 Jun 2026
-- DESCRIPTION  : IT WILL INSERT MISC_MASTER DATA
-- ======================================================================
CREATE   PROCEDURE  [HRMS].[HRMS_MiscMaster_Insert]
    @MsCode NVARCHAR(12),
    @MsName NVARCHAR(60),
    @MsType TINYINT,
    @MsFare DECIMAL(18,4) = NULL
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
			INSERT INTO [HRMS].[MISC_MASTER] ([MS_CODE], [MS_NAME], [MS_TYPE], [Ms_Fare])
			VALUES (@MsCode, @MsName, @MsType, @MsFare);
		SELECT
			  Message = 'MISC_MASTER saved successfully.'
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
/****** Object:  StoredProcedure [HRMS].[HRMS_MiscMaster_Update]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 27 Jun 2026
-- DESCRIPTION  : IT WILL UPDATE MISC_MASTER DATA
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_MiscMaster_Update]
    @MsCode NVARCHAR(12),
    @MsName				 NVARCHAR(60),
    @MsType				 TINYINT,
    @MsFare				 DECIMAL(18,4) = NULL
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
			FROM [HRMS].[MISC_MASTER]
			WHERE [MS_CODE] = @MsCode
		)
		BEGIN
			SELECT
			  Message  = 'MISC_MASTER not found.'
			, Success  = 'FALSE'
			, Code     = '404';
			RETURN;
		END
			UPDATE [HRMS].[MISC_MASTER]
			SET
			[MS_NAME]		 = @MsName,
           [MS_TYPE]		 = @MsType,
           [Ms_Fare]		 = @MsFare
			WHERE [MS_CODE] = @MsCode;
		SELECT
			  Message = 'MISC_MASTER updated successfully.'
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
/****** Object:  StoredProcedure [HRMS].[HRMS_PrintSalaryHeads_Delete]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 29 Jun 2026
-- DESCRIPTION  : IT WILL DELETE PRINT_SALARY_HEADS DATA
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_PrintSalaryHeads_Delete]
	@PsCode TINYINT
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
				FROM [HRMS].[PRINT_SALARY_HEADS]
				WHERE [PS_CODE] = @PsCode
		)
		BEGIN
			SELECT
			  Message  = 'PRINT_SALARY_HEADS not found.'
			, Success  = 'FALSE'
			, Code     = '404';
			RETURN;
		END
			DELETE FROM [HRMS].[PRINT_SALARY_HEADS]
			WHERE [PS_CODE] = @PsCode;
		SELECT
			  Message = 'PRINT_SALARY_HEADS deleted successfully.'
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
/****** Object:  StoredProcedure [HRMS].[HRMS_PrintSalaryHeads_Get]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 29 Jun 2026
-- DESCRIPTION  : IT WILL GET PRINT_SALARY_HEADS DATA BY [HRMS].[HRMS_PrintSalaryHeads_Get]
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_PrintSalaryHeads_Get]
    @PsCode TINYINT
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
			SELECT [PS_CODE] AS [PsCode], [PS_NAME] AS [PsName], [PS_SHORT_NAME] AS [PsShortName], [PS_ADD_HEADS] AS [PsAddHeads], [PS_SUBTRACT_HEADS] AS [PsSubtractHeads], [PS_PRINT_ORDER] AS [PsPrintOrder], [PS_PRINT_STD_VALUE] AS [PsPrintStdValue], [PS_PRINT_DAYS_VALUE] AS [PsPrintDaysValue], [PS_LINE_NUMBER] AS [PsLineNumber], [ps_print_blank] AS [PsPrintBlank]
			FROM [HRMS].[PRINT_SALARY_HEADS]
			WHERE [PS_CODE] = @PsCode;
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_PrintSalaryHeads_GetAll]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 29 Jun 2026
-- DESCRIPTION  : IT WILL GET ALL PRINT_SALARY_HEADS DATA 
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_PrintSalaryHeads_GetAll]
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
			SELECT [PS_CODE] AS [PsCode], [PS_NAME] AS [PsName], [PS_SHORT_NAME] AS [PsShortName], [PS_ADD_HEADS] AS [PsAddHeads], [PS_SUBTRACT_HEADS] AS [PsSubtractHeads], [PS_PRINT_ORDER] AS [PsPrintOrder], [PS_PRINT_STD_VALUE] AS [PsPrintStdValue], [PS_PRINT_DAYS_VALUE] AS [PsPrintDaysValue], [PS_LINE_NUMBER] AS [PsLineNumber], [ps_print_blank] AS [PsPrintBlank]
			FROM [HRMS].[PRINT_SALARY_HEADS]
			ORDER BY [PS_CODE] DESC;
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_PrintSalaryHeads_Insert]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 29 Jun 2026
-- DESCRIPTION  : IT WILL INSERT PRINT_SALARY_HEADS DATA
-- ======================================================================
CREATE   PROCEDURE  [HRMS].[HRMS_PrintSalaryHeads_Insert]
    @PsCode TINYINT,
    @PsName NVARCHAR(60),
    @PsShortName NVARCHAR(20) = NULL,
    @PsAddHeads NVARCHAR(160) = NULL,
    @PsSubtractHeads NVARCHAR(160) = NULL,
    @PsPrintOrder TINYINT = NULL,
    @PsPrintStdValue BIT = NULL,
    @PsPrintDaysValue BIT = NULL,
    @PsLineNumber TINYINT = NULL,
    @PsPrintBlank BIT = NULL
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
			INSERT INTO [HRMS].[PRINT_SALARY_HEADS] ([PS_CODE], [PS_NAME], [PS_SHORT_NAME], [PS_ADD_HEADS], [PS_SUBTRACT_HEADS], [PS_PRINT_ORDER], [PS_PRINT_STD_VALUE], [PS_PRINT_DAYS_VALUE], [PS_LINE_NUMBER], [ps_print_blank])
			VALUES (@PsCode, @PsName, @PsShortName, @PsAddHeads, @PsSubtractHeads, @PsPrintOrder, @PsPrintStdValue, @PsPrintDaysValue, @PsLineNumber, @PsPrintBlank);
		SELECT
			  Message = 'PRINT_SALARY_HEADS saved successfully.'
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
/****** Object:  StoredProcedure [HRMS].[HRMS_PrintSalaryHeads_Update]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 29 Jun 2026
-- DESCRIPTION  : IT WILL UPDATE PRINT_SALARY_HEADS DATA
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_PrintSalaryHeads_Update]
    @PsCode TINYINT,
    @PsName				 NVARCHAR(60),
    @PsShortName				 NVARCHAR(20) = NULL,
    @PsAddHeads				 NVARCHAR(160) = NULL,
    @PsSubtractHeads				 NVARCHAR(160) = NULL,
    @PsPrintOrder				 TINYINT = NULL,
    @PsPrintStdValue				 BIT = NULL,
    @PsPrintDaysValue				 BIT = NULL,
    @PsLineNumber				 TINYINT = NULL,
    @PsPrintBlank				 BIT = NULL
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
			FROM [HRMS].[PRINT_SALARY_HEADS]
			WHERE [PS_CODE] = @PsCode
		)
		BEGIN
			SELECT
			  Message  = 'PRINT_SALARY_HEADS not found.'
			, Success  = 'FALSE'
			, Code     = '404';
			RETURN;
		END
			UPDATE [HRMS].[PRINT_SALARY_HEADS]
			SET
			[PS_NAME]		 = @PsName,
           [PS_SHORT_NAME]		 = @PsShortName,
           [PS_ADD_HEADS]		 = @PsAddHeads,
           [PS_SUBTRACT_HEADS]		 = @PsSubtractHeads,
           [PS_PRINT_ORDER]		 = @PsPrintOrder,
           [PS_PRINT_STD_VALUE]		 = @PsPrintStdValue,
           [PS_PRINT_DAYS_VALUE]		 = @PsPrintDaysValue,
           [PS_LINE_NUMBER]		 = @PsLineNumber,
           [ps_print_blank]		 = @PsPrintBlank
			WHERE [PS_CODE] = @PsCode;
		SELECT
			  Message = 'PRINT_SALARY_HEADS updated successfully.'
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
/****** Object:  StoredProcedure [HRMS].[HRMS_Section_Delete]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 27 Jun 2026
-- DESCRIPTION  : IT WILL DELETE SECTION DATA
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_Section_Delete]
	@SCode NVARCHAR(12)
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
				FROM [HRMS].[SECTION]
				WHERE [S_CODE] = @SCode
		)
		BEGIN
			SELECT
			  Message  = 'SECTION not found.'
			, Success  = 'FALSE'
			, Code     = '404';
			RETURN;
		END
			DELETE FROM [HRMS].[SECTION]
			WHERE [S_CODE] = @SCode;
		SELECT
			  Message = 'SECTION deleted successfully.'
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
/****** Object:  StoredProcedure [HRMS].[HRMS_Section_Get]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 27 Jun 2026
-- DESCRIPTION  : IT WILL GET SECTION DATA BY [HRMS].[HRMS_Section_Get]
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_Section_Get]
    @SCode NVARCHAR(12)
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
			SELECT [S_CODE] AS [SCode], [S_NAME] AS [SName], [S_DEPARTMENT] AS [SDepartment], [S_MANPOWER] AS [SManpower], [S_FESTIVAL_NOT_ALLOWED] AS [SFestivalNotAllowed]
			FROM [HRMS].[SECTION]
			WHERE [S_CODE] = @SCode;
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Section_GetAll]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 27 Jun 2026
-- DESCRIPTION  : IT WILL GET ALL SECTION DATA 
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_Section_GetAll]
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
			SELECT 
				  [S_CODE] AS [SCode]
				, [S_NAME] AS [SName]
				, [S_DEPARTMENT] AS [SDepartment]
				, [S_MANPOWER] AS [SManpower]
				, [S_FESTIVAL_NOT_ALLOWED] AS [SFestivalNotAllowed]
				, D.[D_NAME] AS [DepartmentName]
			FROM [HRMS].[SECTION] S
			LEFT OUTER JOIN [HRMS].[DEPARTMENT] D ON D.D_CODE = S.S_DEPARTMENT
			ORDER BY [S_CODE] DESC;
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Section_Insert]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 27 Jun 2026
-- DESCRIPTION  : IT WILL INSERT SECTION DATA
-- ======================================================================
CREATE   PROCEDURE  [HRMS].[HRMS_Section_Insert]
    @SCode NVARCHAR(12),
    @SName NVARCHAR(300) = NULL,
    @SDepartment NVARCHAR(12) = NULL,
    @SManpower INT = NULL,
    @SFestivalNotAllowed BIT = NULL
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
			INSERT INTO [HRMS].[SECTION] ([S_CODE], [S_NAME], [S_DEPARTMENT], [S_MANPOWER], [S_FESTIVAL_NOT_ALLOWED])
			VALUES (@SCode, @SName, @SDepartment, @SManpower, @SFestivalNotAllowed);
		SELECT
			  Message = 'SECTION saved successfully.'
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
/****** Object:  StoredProcedure [HRMS].[HRMS_Section_Update]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 27 Jun 2026
-- DESCRIPTION  : IT WILL UPDATE SECTION DATA
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_Section_Update]
    @SCode NVARCHAR(12),
    @SName				 NVARCHAR(300) = NULL,
    @SDepartment				 NVARCHAR(12) = NULL,
    @SManpower				 INT = NULL,
    @SFestivalNotAllowed				 BIT = NULL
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
			FROM [HRMS].[SECTION]
			WHERE [S_CODE] = @SCode
		)
		BEGIN
			SELECT
			  Message  = 'SECTION not found.'
			, Success  = 'FALSE'
			, Code     = '404';
			RETURN;
		END
			UPDATE [HRMS].[SECTION]
			SET
			[S_NAME]		 = @SName,
           [S_DEPARTMENT]		 = @SDepartment,
           [S_MANPOWER]		 = @SManpower,
           [S_FESTIVAL_NOT_ALLOWED]		 = @SFestivalNotAllowed
			WHERE [S_CODE] = @SCode;
		SELECT
			  Message = 'SECTION updated successfully.'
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
/****** Object:  StoredProcedure [HRMS].[HRMS_SHeads_Delete]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 29 Jun 2026
-- DESCRIPTION  : IT WILL DELETE S_HEADS DATA
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_SHeads_Delete]
	@ShCode NVARCHAR(12)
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
				FROM [HRMS].[S_HEADS]
				WHERE [SH_CODE] = @ShCode
		)
		BEGIN
			SELECT
			  Message  = 'S_HEADS not found.'
			, Success  = 'FALSE'
			, Code     = '404';
			RETURN;
		END
			DELETE FROM [HRMS].[S_HEADS]
			WHERE [SH_CODE] = @ShCode;
		SELECT
			  Message = 'S_HEADS deleted successfully.'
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
/****** Object:  StoredProcedure [HRMS].[HRMS_SHeads_Get]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 29 Jun 2026
-- DESCRIPTION  : IT WILL GET S_HEADS DATA BY [HRMS].[HRMS_SHeads_Get]
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_SHeads_Get]
    @ShCode NVARCHAR(12)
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
			SELECT [SH_CODE] AS [ShCode], [SH_NAME] AS [ShName], [SH_NATURE] AS [ShNature], [SH_TYPE] AS [ShType], [SH_WORKING_DAYS] AS [ShWorkingDays], [SH_DAYS_ENTRY] AS [ShDaysEntry], [SH_AC_CODE] AS [ShAcCode], [SH_DC_CODE] AS [ShDcCode], [SH_CC_CODE] AS [ShCcCode], [SH_EMP_WISE] AS [ShEmpWise], [SH_SHORT_NAME] AS [ShShortName], [SH_Multi_Factor] AS [ShMultiFactor], [sh_consider_for_Incometax] AS [ShConsiderForIncometax], [SH_CONSIDER_FOR_INCOMTAX] AS [ShConsiderForIncomtax], [Sh_DeductionFromEarning] AS [ShDeductionFromEarning], [SH_Exclude_Leave] AS [ShExcludeLeave], [SH_Applicable_dept] AS [ShApplicableDept], [sh_consider_for_OverTime] AS [ShConsiderForOverTime], [sh_head_Type] AS [ShHeadType], [Sh_Print_Order] AS [ShPrintOrder], [sh_based_on] AS [ShBasedOn]
			FROM [HRMS].[S_HEADS]
			WHERE [SH_CODE] = @ShCode;
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_SHeads_GetAll]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 29 Jun 2026
-- DESCRIPTION  : IT WILL GET ALL S_HEADS DATA 
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_SHeads_GetAll]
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
			SELECT [SH_CODE] AS [ShCode], [SH_NAME] AS [ShName], [SH_NATURE] AS [ShNature], [SH_TYPE] AS [ShType], [SH_WORKING_DAYS] AS [ShWorkingDays], [SH_DAYS_ENTRY] AS [ShDaysEntry], [SH_AC_CODE] AS [ShAcCode], [SH_DC_CODE] AS [ShDcCode], [SH_CC_CODE] AS [ShCcCode], [SH_EMP_WISE] AS [ShEmpWise], [SH_SHORT_NAME] AS [ShShortName], [SH_Multi_Factor] AS [ShMultiFactor], [sh_consider_for_Incometax] AS [ShConsiderForIncometax], [SH_CONSIDER_FOR_INCOMTAX] AS [ShConsiderForIncomtax], [Sh_DeductionFromEarning] AS [ShDeductionFromEarning], [SH_Exclude_Leave] AS [ShExcludeLeave], [SH_Applicable_dept] AS [ShApplicableDept], [sh_consider_for_OverTime] AS [ShConsiderForOverTime], [sh_head_Type] AS [ShHeadType], [Sh_Print_Order] AS [ShPrintOrder], [sh_based_on] AS [ShBasedOn]
			FROM [HRMS].[S_HEADS]
			ORDER BY [SH_CODE] DESC;
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_SHeads_Insert]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 29 Jun 2026
-- DESCRIPTION  : IT WILL INSERT S_HEADS DATA
-- ======================================================================
CREATE   PROCEDURE  [HRMS].[HRMS_SHeads_Insert]
    @ShCode NVARCHAR(12),
    @ShName NVARCHAR(60),
    @ShNature TINYINT,
    @ShType BIT,
    @ShWorkingDays BIT = NULL,
    @ShDaysEntry BIT = NULL,
    @ShAcCode NVARCHAR(10) = NULL,
    @ShDcCode NVARCHAR(6) = NULL,
    @ShCcCode SMALLINT = NULL,
    @ShEmpWise BIT = NULL,
    @ShShortName NVARCHAR(20),
    @ShMultiFactor DECIMAL(18,4) = NULL,
    @ShConsiderForIncometax BIT = NULL,
    @ShConsiderForIncomtax BIT = NULL,
    @ShDeductionFromEarning BIT = NULL,
    @ShExcludeLeave BIT = NULL,
    @ShApplicableDept NVARCHAR(160) = NULL,
    @ShConsiderForOverTime BIT = NULL,
    @ShHeadType TINYINT = NULL,
    @ShPrintOrder TINYINT = NULL,
    @ShBasedOn BIT = NULL
AS
BEGIN
	-- SET NOCOUNT ON ADDED TO PREVENT EXTRA RESULT SETS FROM
	-- INTERFERING WITH SELECT STATEMENTS.
	SET NOCOUNT ON;
	SET FMTONLY OFF;
	SET DATEFORMAT DMY;

	-- VALIDATION -------- START
	IF @ShAcCode = '' SET @ShAcCode = NULL 
	IF @ShDcCode = '' SET @ShDcCode = NULL 
	IF @ShCcCode = '' SET @ShCcCode = NULL 

	-- VALIDATION -------- END


	-- INSERT STATEMENTS FOR PROCEDURE HERE
	BEGIN TRY
			INSERT INTO [HRMS].[S_HEADS] ([SH_CODE], [SH_NAME], [SH_NATURE], [SH_TYPE], [SH_WORKING_DAYS], [SH_DAYS_ENTRY], [SH_AC_CODE], [SH_DC_CODE], [SH_CC_CODE], [SH_EMP_WISE], [SH_SHORT_NAME], [SH_Multi_Factor], [sh_consider_for_Incometax], [SH_CONSIDER_FOR_INCOMTAX], [Sh_DeductionFromEarning], [SH_Exclude_Leave], [SH_Applicable_dept], [sh_consider_for_OverTime], [sh_head_Type], [Sh_Print_Order], [sh_based_on])
			VALUES (@ShCode, @ShName, @ShNature, @ShType, @ShWorkingDays, @ShDaysEntry, @ShAcCode, @ShDcCode, @ShCcCode, @ShEmpWise, @ShShortName, @ShMultiFactor, @ShConsiderForIncometax, @ShConsiderForIncomtax, @ShDeductionFromEarning, @ShExcludeLeave, @ShApplicableDept, @ShConsiderForOverTime, @ShHeadType, @ShPrintOrder, @ShBasedOn);
		SELECT
			  Message = 'S_HEADS saved successfully.'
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
/****** Object:  StoredProcedure [HRMS].[HRMS_SHeads_Update]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 29 Jun 2026
-- DESCRIPTION  : IT WILL UPDATE S_HEADS DATA
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_SHeads_Update]
    @ShCode					NVARCHAR(12),
    @ShName					NVARCHAR(60),
    @ShNature				TINYINT,
    @ShType					BIT,
    @ShWorkingDays			BIT = NULL,
    @ShDaysEntry			BIT = NULL,
    @ShAcCode				NVARCHAR(10) = NULL,
    @ShDcCode				NVARCHAR(6) = NULL,
    @ShCcCode				SMALLINT = NULL,
    @ShEmpWise				BIT = NULL,
    @ShShortName			NVARCHAR(20),
    @ShMultiFactor			DECIMAL(18,4) = NULL,
    @ShConsiderForIncometax	BIT = NULL,
    @ShConsiderForIncomtax	BIT = NULL,
    @ShDeductionFromEarning	BIT = NULL,
    @ShExcludeLeave			BIT = NULL,
    @ShApplicableDept		NVARCHAR(160) = NULL,
    @ShConsiderForOverTime	BIT = NULL,
    @ShHeadType				TINYINT = NULL,
    @ShPrintOrder			TINYINT = NULL,
    @ShBasedOn				BIT = NULL
AS
BEGIN
	-- SET NOCOUNT ON ADDED TO PREVENT EXTRA RESULT SETS FROM
	-- INTERFERING WITH SELECT STATEMENTS.
	SET NOCOUNT ON;
	SET FMTONLY OFF;
	SET DATEFORMAT DMY;

	-- VALIDATION -------- START
	IF @ShAcCode = '' SET @ShAcCode = NULL 
	IF @ShDcCode = '' SET @ShDcCode = NULL 
	IF @ShCcCode = '' SET @ShCcCode = NULL 

	-- VALIDATION -------- END


	-- INSERT STATEMENTS FOR PROCEDURE HERE
	BEGIN TRY
		IF NOT EXISTS
		(
			SELECT 1
			FROM [HRMS].[S_HEADS]
			WHERE [SH_CODE] = @ShCode
		)
		BEGIN
			SELECT
			  Message  = 'S_HEADS not found.'
			, Success  = 'FALSE'
			, Code     = '404';
			RETURN;
		END
			UPDATE [HRMS].[S_HEADS]
			SET
			[SH_NAME]		 = @ShName,
           [SH_NATURE]		 = @ShNature,
           [SH_TYPE]		 = @ShType,
           [SH_WORKING_DAYS]		 = @ShWorkingDays,
           [SH_DAYS_ENTRY]		 = @ShDaysEntry,
           [SH_AC_CODE]		 = @ShAcCode,
           [SH_DC_CODE]		 = @ShDcCode,
           [SH_CC_CODE]		 = @ShCcCode,
           [SH_EMP_WISE]		 = @ShEmpWise,
           [SH_SHORT_NAME]		 = @ShShortName,
           [SH_Multi_Factor]		 = @ShMultiFactor,
           [sh_consider_for_Incometax]		 = @ShConsiderForIncometax,
           [SH_CONSIDER_FOR_INCOMTAX]		 = @ShConsiderForIncomtax,
           [Sh_DeductionFromEarning]		 = @ShDeductionFromEarning,
           [SH_Exclude_Leave]		 = @ShExcludeLeave,
           [SH_Applicable_dept]		 = @ShApplicableDept,
           [sh_consider_for_OverTime]		 = @ShConsiderForOverTime,
           [sh_head_Type]		 = @ShHeadType,
           [Sh_Print_Order]		 = @ShPrintOrder,
           [sh_based_on]		 = @ShBasedOn
			WHERE [SH_CODE] = @ShCode;
		SELECT
			  Message = 'S_HEADS updated successfully.'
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
/****** Object:  StoredProcedure [HRMS].[HRMS_Shift_Delete]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 29 Jun 2026
-- DESCRIPTION  : IT WILL DELETE SHIFT DATA
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_Shift_Delete]
	@StCode NVARCHAR(2)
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
				FROM [HRMS].[SHIFT]
				WHERE [ST_CODE] = @StCode
		)
		BEGIN
			SELECT
			  Message  = 'SHIFT not found.'
			, Success  = 'FALSE'
			, Code     = '404';
			RETURN;
		END
			DELETE FROM [HRMS].[SHIFT]
			WHERE [ST_CODE] = @StCode;
		SELECT
			  Message = 'SHIFT deleted successfully.'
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
/****** Object:  StoredProcedure [HRMS].[HRMS_Shift_Get]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 29 Jun 2026
-- DESCRIPTION  : IT WILL GET SHIFT DATA BY [HRMS].[HRMS_Shift_Get]
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_Shift_Get]
    @StCode NVARCHAR(2)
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
			SELECT [ST_CODE] AS [StCode], [ST_NAME] AS [StName], [ST_START] AS [StStart], [ST_END] AS [StEnd], [ST_BREAK_START] AS [StBreakStart], [ST_BREAK_END] AS [StBreakEnd], [ST_GENERAL_SHIFT] AS [StGeneralShift], [st_next_shift] AS [StNextShift], [ST_Break_Applicable] AS [StBreakApplicable]
			FROM [HRMS].[SHIFT]
			WHERE [ST_CODE] = @StCode;
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Shift_GetAll]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 29 Jun 2026
-- DESCRIPTION  : IT WILL GET ALL SHIFT DATA 
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_Shift_GetAll]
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
			SELECT [ST_CODE] AS [StCode], [ST_NAME] AS [StName], [ST_START] AS [StStart], [ST_END] AS [StEnd], [ST_BREAK_START] AS [StBreakStart], [ST_BREAK_END] AS [StBreakEnd], [ST_GENERAL_SHIFT] AS [StGeneralShift], [st_next_shift] AS [StNextShift], [ST_Break_Applicable] AS [StBreakApplicable]
			FROM [HRMS].[SHIFT]
			ORDER BY [ST_CODE] DESC;
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [HRMS].[HRMS_Shift_Insert]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 29 Jun 2026
-- DESCRIPTION  : IT WILL INSERT SHIFT DATA
-- ======================================================================
CREATE   PROCEDURE  [HRMS].[HRMS_Shift_Insert]
    @StCode NVARCHAR(2),
    @StName NVARCHAR(30),
    @StStart SMALLINT,
    @StEnd SMALLINT,
    @StBreakStart SMALLINT = NULL,
    @StBreakEnd SMALLINT = NULL,
    @StGeneralShift BIT = NULL,
    @StNextShift NVARCHAR(4) = NULL,
    @StBreakApplicable BIT = NULL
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
			INSERT INTO [HRMS].[SHIFT] ([ST_CODE], [ST_NAME], [ST_START], [ST_END], [ST_BREAK_START], [ST_BREAK_END], [ST_GENERAL_SHIFT], [st_next_shift], [ST_Break_Applicable])
			VALUES (@StCode, @StName, @StStart, @StEnd, @StBreakStart, @StBreakEnd, @StGeneralShift, @StNextShift, @StBreakApplicable);
		SELECT
			  Message = 'SHIFT saved successfully.'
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
/****** Object:  StoredProcedure [HRMS].[HRMS_Shift_Update]    Script Date: 13/07/2026 11:09:23 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 29 Jun 2026
-- DESCRIPTION  : IT WILL UPDATE SHIFT DATA
-- ======================================================================
CREATE   PROCEDURE [HRMS].[HRMS_Shift_Update]
    @StCode NVARCHAR(2),
    @StName				 NVARCHAR(30),
    @StStart				 SMALLINT,
    @StEnd				 SMALLINT,
    @StBreakStart				 SMALLINT = NULL,
    @StBreakEnd				 SMALLINT = NULL,
    @StGeneralShift				 BIT = NULL,
    @StNextShift				 NVARCHAR(4) = NULL,
    @StBreakApplicable				 BIT = NULL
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
			FROM [HRMS].[SHIFT]
			WHERE [ST_CODE] = @StCode
		)
		BEGIN
			SELECT
			  Message  = 'SHIFT not found.'
			, Success  = 'FALSE'
			, Code     = '404';
			RETURN;
		END
			UPDATE [HRMS].[SHIFT]
			SET
			[ST_NAME]		 = @StName,
           [ST_START]		 = @StStart,
           [ST_END]		 = @StEnd,
           [ST_BREAK_START]		 = @StBreakStart,
           [ST_BREAK_END]		 = @StBreakEnd,
           [ST_GENERAL_SHIFT]		 = @StGeneralShift,
           [st_next_shift]		 = @StNextShift,
           [ST_Break_Applicable]		 = @StBreakApplicable
			WHERE [ST_CODE] = @StCode;
		SELECT
			  Message = 'SHIFT updated successfully.'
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
