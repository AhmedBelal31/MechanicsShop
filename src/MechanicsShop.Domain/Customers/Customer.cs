using System.Net.Mail;
using System.Text.RegularExpressions;

using MechanicShop.Domain.Common;
using MechanicShop.Domain.Common.Results;
using MechanicShop.Domain.Customers.Vehicles;

namespace MechanicShop.Domain.Customers;

public sealed class Customer : AuditableEntity
{
    // Only the aggregate can authorize vehicle creation and updates.
    private static readonly object VehicleMutationKey = new();

    public string? Name { get; private set; }
    public string? PhoneNumber { get; private set; }
    public string? Email { get; private set; }

    /// <summary>
    /// Gets links this customer to their login identity (e.g. ASP.NET Identity user id).
    /// Null for walk-in customers created by staff who have no self-service login.
    /// </summary>
    public string? IdentityId { get; private set; }

    private readonly List<Vehicle> _vehicles = [];
    public IEnumerable<Vehicle> Vehicles => _vehicles.AsReadOnly();

    private Customer()
    { }

    private Customer(Guid id, string name, string? phoneNumber, string email, string? identityId)
        : base(id)
    {
        Name = name;
        PhoneNumber = phoneNumber;
        Email = email;
        IdentityId = identityId;
    }

    /// <summary>
    /// Creates a customer record entered by staff (e.g. walk-in). Requires a phone number
    /// since there's no self-service identity to fall back on for contact purposes.
    /// </summary>
    public static Result<Customer> Create(Guid id, string name, string phoneNumber, string email, IEnumerable<VehicleDetails> vehicles)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return CustomerErrors.NameRequired;
        }

        if (string.IsNullOrWhiteSpace(phoneNumber) || !Regex.IsMatch(phoneNumber, @"^\+?\d{7,15}$"))
        {
            return CustomerErrors.InvalidPhoneNumber;
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            return CustomerErrors.EmailRequired;
        }

        if (!IsValidEmail(email))
        {
            return CustomerErrors.EmailInvalid;
        }

        var customer = new Customer(id, name, phoneNumber, email, identityId: null);
        var initialVehicles = customer.PrepareVehicles(vehicles);
        if (initialVehicles.IsError)
        {
            return initialVehicles.Errors;
        }

        customer._vehicles.AddRange(initialVehicles.Value);

        return customer;
    }

    public static Result<Customer> RegisterFromExternalIdentity(Guid id, string name, string email, string identityId)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return CustomerErrors.NameRequired;
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            return CustomerErrors.EmailRequired;
        }

        if (!IsValidEmail(email))
        {
            return CustomerErrors.EmailInvalid;
        }

        if (string.IsNullOrWhiteSpace(identityId))
        {
            return CustomerErrors.IdentityRequired;
        }

        return new Customer(id, name, phoneNumber: null, email, identityId);
    }

    /// <summary>
    /// Links an existing customer record (typically staff-created) to a login identity,
    /// e.g. when a former walk-in customer signs up with the same email later.
    /// </summary>
    public Result<Updated> LinkIdentity(string identityId)
    {
        if (string.IsNullOrWhiteSpace(identityId))
        {
            return CustomerErrors.IdentityRequired;
        }

        if (IdentityId is not null && IdentityId != identityId)
        {
            return CustomerErrors.AlreadyLinkedToDifferentIdentity;
        }

        IdentityId = identityId;

        return Result.Updated;
    }

    public Result<Updated> Update(string name, string email, string phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return CustomerErrors.NameRequired;
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            return CustomerErrors.EmailRequired;
        }

        if (!IsValidEmail(email))
        {
            return CustomerErrors.EmailInvalid;
        }

        if (string.IsNullOrWhiteSpace(phoneNumber) || !Regex.IsMatch(phoneNumber, @"^\+?\d{7,15}$"))
        {
            return CustomerErrors.InvalidPhoneNumber;
        }

        Name = name;
        Email = email;
        PhoneNumber = phoneNumber;

        return Result.Updated;
    }

    public Result<Updated> Update(string name, string email, string phoneNumber, IEnumerable<VehicleDetails> vehicles)
    {
        var preparedVehicles = PrepareVehicles(vehicles);
        if (preparedVehicles.IsError)
        {
            return preparedVehicles.Errors;
        }

        var result = Update(name, email, phoneNumber);
        if (result.IsError)
        {
            return result.Errors;
        }

        ApplyVehicleChanges(preparedVehicles.Value);
        return Result.Updated;
    }

    public Result<Vehicle> AddVehicle(VehicleDetails details)
    {
        var result = Vehicle.CreateForCustomer(this, details, VehicleMutationKey);
        if (result.IsError)
        {
            return result.Errors;
        }

        var vehicle = result.Value;
        if (_vehicles.Any(existing => existing.Id == vehicle.Id))
        {
            return CustomerErrors.VehicleIdAlreadyExists;
        }

        if (_vehicles.Any(existing =>
                existing.LicensePlate.Equals(
                    vehicle.LicensePlate,
                    StringComparison.OrdinalIgnoreCase)))
        {
            return CustomerErrors.VehicleLicensePlateAlreadyExists;
        }

        _vehicles.Add(vehicle);

        return vehicle;
    }

    public Result<Updated> UpsertParts(IEnumerable<VehicleDetails> vehicles)
    {
        var preparedVehicles = PrepareVehicles(vehicles);
        if (preparedVehicles.IsError)
        {
            return preparedVehicles.Errors;
        }

        ApplyVehicleChanges(preparedVehicles.Value);
        return Result.Updated;
    }

    internal static bool IsVehicleMutationKey(object key) => ReferenceEquals(key, VehicleMutationKey);

    private Result<List<Vehicle>> PrepareVehicles(IEnumerable<VehicleDetails> vehicles)
    {
        var incomingVehicle = new List<Vehicle>();
        var vehicleIds = new HashSet<Guid>();
        var licensePlates = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var details in vehicles)
        {
            var vehicle = Vehicle.CreateForCustomer(this, details, VehicleMutationKey);
            if (vehicle.IsError)
            {
                return vehicle.Errors;
            }

            var candidate = vehicle.Value;
            if (!vehicleIds.Add(candidate.Id))
            {
                return CustomerErrors.VehicleIdAlreadyExists;
            }

            if (!licensePlates.Add(candidate.LicensePlate))
            {
                return CustomerErrors.VehicleLicensePlateAlreadyExists;
            }

            incomingVehicle.Add(candidate);
        }

        return incomingVehicle;
    }

    private void ApplyVehicleChanges(List<Vehicle> incomingVehicle)
    {
        _vehicles.RemoveAll(existing => incomingVehicle.All(v => v.Id != existing.Id));

        foreach (var incoming in incomingVehicle)
        {
            var existing = _vehicles.FirstOrDefault(v => v.Id == incoming.Id);
            if (existing is null)
            {
                _vehicles.Add(incoming);
            }
            else
            {
                existing.ApplyValidatedDetails(incoming, VehicleMutationKey);
            }
        }
    }

    private static bool IsValidEmail(string email)
    {
        try
        {
            _ = new MailAddress(email);
            return true;
        }
        catch
        {
            return false;
        }
    }
}
