using MechanicShop.Domain.Common;
using MechanicShop.Domain.Common.Results;

namespace MechanicShop.Domain.Customers.Vehicles;

public sealed class Vehicle : AuditableEntity
{
    public Guid CustomerId { get; private set; }
    public string Make { get; private set; }
    public string Model { get; private set; }
    public int Year { get; private set; }
    public string LicensePlate { get; private set; }
    public Customer? Customer { get; private set; }

    public string VehicleInfo => $"{Make} | {Model} | {Year}";

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.

    private Vehicle()
    { }

#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.

    private Vehicle(Customer customer, Guid id, string make, string model, int year, string licensePlate)
        : base(id)
    {
        Customer = customer;
        CustomerId = customer.Id;
        Make = make;
        Model = model;
        Year = year;
        LicensePlate = licensePlate;
    }

    internal void ApplyValidatedDetails(Vehicle vehicle, object mutationKey)
    {
        EnsureCustomerMutation(mutationKey);
        Make = vehicle.Make;
        Model = vehicle.Model;
        Year = vehicle.Year;
        LicensePlate = vehicle.LicensePlate;
    }

    internal static Result<Vehicle> CreateForCustomer(Customer customer, VehicleDetails details, object mutationKey)
    {
        EnsureCustomerMutation(mutationKey);
        return Create(customer, details);
    }

    private static Result<Vehicle> Create(Customer customer, VehicleDetails details)
    {
        var (id, make, model, year, licensePlate) = details;

        if (string.IsNullOrWhiteSpace(make))
        {
            return VehicleErrors.MakeRequired;
        }

        if (string.IsNullOrWhiteSpace(model))
        {
            return VehicleErrors.ModelRequired;
        }

        if (string.IsNullOrWhiteSpace(licensePlate))
        {
            return VehicleErrors.LicensePlateRequired;
        }

        if (year < 1886 || year > DateTime.UtcNow.Year)
        {
            return VehicleErrors.YearInvalid;
        }

        return new Vehicle(customer, id, make, model, year, licensePlate);
    }

    private static void EnsureCustomerMutation(object mutationKey)
    {
        if (!Customer.IsVehicleMutationKey(mutationKey))
        {
            throw new InvalidOperationException("Vehicles must be changed through the customer aggregate.");
        }
    }
}
