using MechanicShop.Domain.Common.Results;

namespace MechanicShop.Domain.Technicians;

public static class TechnicianErrors
{
    public static readonly Error IdRequired =
        Error.Validation("Technicians.IdRequired", "Technician Id is required.");

    public static Error FirstNameRequired =>
        Error.Validation("Technicians.FirstNameRequired", "First name is required.");

    public static Error LastNameRequired =>
        Error.Validation("Technicians.LastNameRequired", "Last name is required.");

    public static Error RoleInvalid =>
        Error.Validation("Technicians.RoleInvalid", "Invalid role assigned to technician.");

    public static readonly Error AlreadyActive =
    Error.Conflict(
        "Technicians.AlreadyActive",
        "The technician is already active.");

    public static readonly Error AlreadyInactive =
        Error.Conflict(
            "Technicians.AlreadyInactive",
            "The technician is already inactive.");

    public static readonly Error HasActiveWorkOrders =
        Error.Conflict(
            "Technicians.HasActiveWorkOrders",
            "The technician cannot be deactivated while assigned to scheduled or in-progress work orders.");
}