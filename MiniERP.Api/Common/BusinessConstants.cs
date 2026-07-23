namespace MiniERP.Api.Common;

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
