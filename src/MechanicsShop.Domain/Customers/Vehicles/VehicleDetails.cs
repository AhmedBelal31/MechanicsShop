namespace MechanicShop.Domain.Customers.Vehicles;

public sealed record VehicleDetails(Guid Id, string Make, string Model, int Year, string LicensePlate);
