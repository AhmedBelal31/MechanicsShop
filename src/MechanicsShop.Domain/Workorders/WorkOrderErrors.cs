using MechanicShop.Domain.Common.Results;
using MechanicShop.Domain.Workorders.Enums;

namespace MechanicShop.Domain.Workorders;

public static class WorkOrderErrors
{
    public static Error WorkOrderIdRequired => Error.Validation(
        code: "WorkOrders.IdRequired",
        description: "WorkOrder Id is required");

    public static Error VehicleIdRequired => Error.Validation(
        code: "WorkOrders.VehicleRequired",
        description: "Vehicle Id is required");

    public static Error RepairTasksRequired => Error.Validation(
        code: "WorkOrders.RepairTasksRequired",
        description: "At least one repair task is required");

    public static Error TechnicianIdRequired => Error.Validation(
        code: "WorkOrders.TechnicianRequired",
        description: "Technician Id is required");

    public static Error InvalidTiming => Error.Conflict(
        code: "WorkOrders.InvalidTiming",
        description: "End time must be after start time.");

    public static Error SpotInvalid => Error.Validation(
        code: "WorkOrders.SpotInvalid",
        description: "The provided spot is invalid");

    public static Error Readonly => Error.Conflict(
        code: "WorkOrders.Readonly",
        description: "WorkOrder is read-only.");

    public static Error TimingReadonly(string id, WorkOrderState state) => Error.Conflict(
        code: "WorkOrders.TimingReadonly",
        description: $"WorkOrder '{id}': Can't Modify timing when WorkOrder status is '{state}'.");

    public static Error TechnicianIdEmpty(string id) => Error.Validation(
        code: "WorkOrders.TechnicianIdEmpty",
        description: $"WorkOrder '{id}': Technician Id is empty");

    public static Error StateTransitionNotAllowed(DateTimeOffset startAtUtc) => Error.Conflict(
       code: "WorkOrders.StateTransitionNotAllowed",
       description: $"State transition is not allowed before the work order’s scheduled start time {startAtUtc:yyyy-MM-dd HH:mm} UTC.");

    public static Error InvalidStateTransition(WorkOrderState current, WorkOrderState next) => Error.Conflict(
        code: "WorkOrders.InvalidStateTransition",
        description: $"WorkOrder Invalid State transition from '{current}' to '{next}'.");

    public static Error RepairTaskAlreadyAdded => Error.Conflict(
        code: "WorkOrders.RepairTaskAlreadyAdded",
        description: "Repair task already exists.");

    public static Error InvalidStateTransitionTime => Error.Conflict(
        code: "WorkOrders.InvalidStateTransitionTime",
        description: "State transition is not allowed before the work order’s scheduled start time.");
}