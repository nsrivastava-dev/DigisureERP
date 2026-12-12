USE  DigisureERP_MIR

GO
INSERT INTO Permissions
(
    PermissionCode,
    PermissionName,
    MenuParentId,
    Url,
    Icon,
    Module,
    OrderIndex
)
VALUES
(
    'MANAGE_HRMS_REPORT_EMPLOYEE_REGISTER',
    'Employee Register',
    28,
    '/HRMS/Reports/EmployeeRegisterReport',
    'bi-table',
    'HRMS',
    1
);

GO
INSERT INTO Permissions
(
    PermissionCode,
    PermissionName,
    MenuParentId,
    Url,
    Icon,
    Module,
    OrderIndex
)
VALUES
(
    'MANAGE_HRMS_REPORT_EMPLOYEE_CTC',
    'Employee CTC',
    28,
    '/HRMS/Reports/EmployeeCTCReport',
    'bi-table',
    'HRMS',
    1
);
GO

INSERT INTO Permissions
(
    PermissionCode,
    PermissionName,
    MenuParentId,
    Url,
    Icon,
    Module,
    OrderIndex
)
VALUES
(
    'MANAGE_HRMS_REPORT_SALARY_REGISTER',
    'Salary Register',
    28,
    '/HRMS/Reports/SalaryRegisterReport',
    'bi-table',
    'HRMS',
    1
);
GO

INSERT INTO Permissions
(
    PermissionCode,
    PermissionName,
    MenuParentId,
    Url,
    Icon,
    Module,
    OrderIndex
)
VALUES
(
    'MANAGE_HRMS_REPORT_PROVISIONAL_MONTHLY_SALARY_REGISTER',
    'Provisional Monthly Salary Register',
    28,
    '/HRMS/Reports/ProvisionalMonthlySalaryRegister',
    'bi-table',
    'HRMS',
    1
);
GO
INSERT INTO Permissions
(
    PermissionCode,
    PermissionName,
    MenuParentId,
    Url,
    Icon,
    Module,
    OrderIndex
)
VALUES
(
    'MANAGE_HRMS_REPORT_EMPLOYEE_SHIFT',
    'Employee Shift',
    28,
    '/HRMS/Reports/EmployeeShiftReport',
    'bi-table',
    'HRMS',
    1
);

GO

INSERT INTO Permissions
(
    PermissionCode,
    PermissionName,
    MenuParentId,
    Url,
    Icon,
    Module,
    OrderIndex
)
VALUES
(
    'MANAGE_HRMS_REPORT_EMPLOYEE_BASIC_DETAILS',
    'Employee Basic Details',
    28,
    '/HRMS/Reports/EmployeeBasicDetailsReport',
    'bi-table',
    'HRMS',
    1
);

GO

INSERT INTO Permissions
(
    PermissionCode,
    PermissionName,
    MenuParentId,
    Url,
    Icon,
    Module,
    OrderIndex
)
VALUES
(
    'MANAGE_HRMS_REPORT_EMPLOYEE_ATTENDANCE',
    'Employee Attendance',
    28,
    '/HRMS/Reports/EmployeeAttendanceReport',
    'bi-table',
    'HRMS',
    1
);

