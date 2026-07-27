namespace MiniERP.Api.Common;

public static class SystemRoles
{
    public const string Admin = "ADMIN";
    public const string Staff = "STAFF";
    public const string Manager = "MANAGER";
    public const string Accountant = "ACCOUNTANT";

    public static readonly string[] All =
    {
        Admin,
        Staff,
        Manager,
        Accountant
    };
}

public static class AuthorizationPolicies
{
    public const string AdminOnly = "AdminOnly";
    public const string StaffAccess = "StaffAccess";
    public const string ManagerAccess = "ManagerAccess";
    public const string AccountantAccess = "AccountantAccess";
    public const string ReportAccess = "ReportAccess";
    public const string AuthenticatedRoles = "AuthenticatedRoles";
}

public static class OrderStatuses
{
    public const string Pending = "Pending";
    public const string Confirmed = "Confirmed";
    public const string Completed = "Completed";
    public const string Cancelled = "Cancelled";
}

public static class PaymentStatuses
{
    public const string Unpaid = "Unpaid";
    public const string Partial = "Partial";
    public const string Paid = "Paid";
}

public static class StockTransactionTypes
{
    public const string ImportStock = "IMPORT_STOCK";
    public const string ExportStock = "EXPORT_STOCK";
}

public static class StockReferenceTypes
{
    public const string ManualAdjustment = "MANUAL_ADJUSTMENT";
    public const string PurchaseOrder = "PURCHASE_ORDER";
    public const string SalesOrder = "SALES_ORDER";
    public const string OpeningBalance = "OPENING_BALANCE";
}

public static class PaymentMethods
{
    public const string Cash = "Cash";
    public const string BankTransfer = "Bank Transfer";
}

public static class PaginationDefaults
{
    public const int DefaultPage = 1;
    public const int DefaultPageSize = 10;
    public const int MaxPageSize = 100;
}

public static class ReportDefaults
{
    public const int DefaultLowStockThreshold = 10;
    public const string DefaultTimeZoneId = "Asia/Ho_Chi_Minh";
}
