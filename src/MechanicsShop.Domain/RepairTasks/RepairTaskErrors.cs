using MechanicShop.Domain.Common.Results;

namespace MechanicShop.Domain.RepairTasks;

public static class RepairTaskErrors
{
    public static Error NameRequired =>
        Error.Validation("RepairTasks.RepairTaskNameRequired", "Name is required.");

    public static Error TechnicianCostInvalid =>
        Error.Validation("RepairTasks.TechnicianCostInvalid", "Technician cost must be between 1 and 10,000.");

    public static Error DurationInvalid =>
        Error.Validation("RepairTasks.DurationInvalid", "Invalid duration selected.");

    public static Error PartsRequired =>
        Error.Validation("RepairTasks.PartsRequired", "At least one part is required.");

    public static Error PartNameRequired =>
        Error.Validation("RepairTasks.PartNamesRequired", "All parts must have a name.");

    public static Error AtLeastOneRepairTaskIsRequired =>
          Error.Validation(
              code: "RepairTask.Required",
              description: "At least one repair task must be specified.");

    public static Error InUse =>
    Error.Conflict("RepairTask.InUse", "Cannot delete a repair task that is used in work orders.");

    public static Error DuplicateName =>

    Error.Conflict("RepairTaskPart.Duplicate", "A part with the same name already exists in this repair task.");

    public static Error DuplicatePartId =>
        Error.Conflict("RepairTaskPart.DuplicateId", "A part with the same ID already exists in this repair task.");
}
