using MechanicShop.Domain.Common.Results;

namespace MechanicShop.Domain.Customers;

public static class CustomerErrors
{
    public static Error NameRequired =>
        Error.Validation("Customers.CustomerNameRequired", "Customer name is required");

    public static Error PhoneNumberRequired =>
        Error.Validation("Customers.CustomerPhoneNumberRequired", "Phone number is required");

    public static Error EmailRequired =>
        Error.Validation("Customers.EmailRequired", "Email is required");

    public static Error EmailInvalid =>
      Error.Validation("Customers.EmailInvalid", "Email is invalid");

    public static Error CustomerExists =>
        Error.Conflict("Customers.CustomerExists", "A customer with this email already exists.");

    public static Error IdentityRequired =>
     Error.Validation("Customers.IdentityRequired", "Customer identity is required.");

    public static Error AlreadyLinkedToDifferentIdentity =>
      Error.Conflict("Customers.AlreadyLinkedToDifferentIdentity", "This customer is already linked to a different identity.");

    public static readonly Error VehicleLicensePlateAlreadyExists =
        Error.Conflict(
            "Customers.VehicleLicensePlateAlreadyExists",
            "A vehicle with this license plate already exists.");

    public static readonly Error VehicleIdAlreadyExists =
        Error.Conflict("Customers.VehicleIdAlreadyExists", "A vehicle with this ID already exists.");

    public static readonly Error InvalidPhoneNumber =
        Error.Conflict("Customer.InvalidPhoneNumber", "Phone number must be 7–15 digits and may start with '+'.");

    public static readonly Error CannotDeleteCustomerWithWorkOrders =
        Error.Conflict("Customer.CannotDelete", "Customer cannot be deleted due to existing work orders.");
}
