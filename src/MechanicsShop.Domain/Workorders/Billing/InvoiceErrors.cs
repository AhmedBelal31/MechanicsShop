using MechanicShop.Domain.Common.Results;

namespace MechanicShop.Domain.Workorders.Billing;

public static class InvoiceErrors
{
    public static readonly Error WorkOrderIdInvalid = Error.Validation(
        code: "Invoice.WorkOrderIdInvalid",
        description: "WorkOrderId is invalid");

    public static readonly Error LineItemsEmpty = Error.Validation(
        code: "Invoice.LineItemsEmpty",
        description: "Invoice must have line items");

    public static readonly Error InvoiceLocked = Error.Validation(
        code: "Invoice.Locked",
        description: "Invoice is locked");

    public static readonly Error DiscountNegative = Error.Validation(
        code: "Invoice.DiscountNegative",
        description: "Discount cannot be negative");

    public static readonly Error DiscountExceedsSubtotal = Error.Validation(
        code: "Invoice.DiscountExceedsSubtotal",
        description: "Discount exceeds subtotal");
}
