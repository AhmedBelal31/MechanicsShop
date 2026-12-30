using MechanicShop.Domain.Common.Results;

namespace MechanicShop.Domain.Customers.Vehicles;

public static class VehicleErrors
{
    public static Error MakeRequired =>
        Error.Validation("Vehicles.MakeRequired", "Vehicle make is required");

    public static Error ModelRequired =>
        Error.Validation("Vehicles.ModelRequired", "Vehicle model is required");

    public static Error LicensePlateRequired =>
        Error.Validation("Vehicles.LicensePlateRequired", "Vehicle license plate is required");

    public static Error YearInvalid =>
        Error.Validation("Vehicles.YearInvalid", "Year must be between 1886 and next year.");
}