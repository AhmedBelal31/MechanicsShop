using MechanicShop.Domain.Common.Results;

namespace MechanicShop.Domain.Workorders.Billing;

public static class InvoiceLineItemErrors
{
    public static Error InvoiceIdRequired => Error.Validation(
        code: "InvoiceLineItems.InvoiceIdRequired",
        description: "InvoiceId is required.");

    public static Error LineNumberInvalid => Error.Validation(
        code: "InvoiceLineItems.LineNumberInvalid",
        description: "Line number must be greater than 0.");

    public static Error DescriptionRequired => Error.Validation(
        code: "InvoiceLineItems.DescriptionRequired",
        description: "Description is required.");

    public static Error QuantityInvalid => Error.Validation(
        code: "InvoiceLineItems.QuantityInvalid",
        description: "Quantity must be greater than 0.");

    public static Error UnitPriceInvalid => Error.Validation(
        code: "InvoiceLineItems.UnitPriceInvalid",
        description: "Unit price must be greater than 0.");
}