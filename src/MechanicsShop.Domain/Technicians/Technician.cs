using MechanicShop.Domain.Common;
using MechanicShop.Domain.Common.Results;
using MechanicShop.Domain.Identity;

namespace MechanicShop.Domain.Technicians;

public sealed class Technician : AuditableEntity
{
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public bool IsActive { get; private set; } = true;
    public string FullName => $"{FirstName} {LastName}";

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.

    private Technician()
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
    { }

    private Technician(Guid id, string firstName, string lastName)
        : base(id)
    {
        FirstName = firstName;
        LastName = lastName;
    }

    public Result<Updated> Rename(string firstName, string lastName)
    {
        if (string.IsNullOrWhiteSpace(firstName))
        {
            return TechnicianErrors.FirstNameRequired;
        }

        if (string.IsNullOrWhiteSpace(lastName))
        {
            return TechnicianErrors.LastNameRequired;
        }

        FirstName = firstName.Trim();
        LastName = lastName.Trim();

        return Result.Updated;
    }

    public Result<Updated> Activate()
    {
        if (IsActive)
        {
            return TechnicianErrors.AlreadyActive;
        }

        IsActive = true;

        return Result.Updated;
    }

    public Result<Updated> Deactivate()
    {
        if (!IsActive)
        {
            return TechnicianErrors.AlreadyInactive;
        }

        IsActive = false;

        return Result.Updated;
    }

    public static Result<Technician> Create(Guid id, string firstName, string lastName)
    {
        if (id == Guid.Empty)
        {
            return TechnicianErrors.IdRequired;
        }

        if (string.IsNullOrWhiteSpace(firstName))
        {
            return TechnicianErrors.FirstNameRequired;
        }

        if (string.IsNullOrWhiteSpace(lastName))
        {
            return TechnicianErrors.LastNameRequired;
        }

        return new Technician(id, firstName.Trim(), lastName.Trim());
    }
}