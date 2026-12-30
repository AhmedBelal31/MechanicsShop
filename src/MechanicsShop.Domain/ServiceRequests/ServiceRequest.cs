using MechanicShop.Domain.Common;
using MechanicShop.Domain.Common.Constants;
using MechanicShop.Domain.Common.Results;
using MechanicShop.Domain.Customers;
using MechanicShop.Domain.Customers.Vehicles;
using MechanicShop.Domain.ServiceRequests.Enums;
using MechanicShop.Domain.Workorders;

namespace MechanicShop.Domain.ServiceRequests;

public sealed class ServiceRequest : AuditableEntity
{
    public Guid CustomerId { get; private set; }
    public Customer? Customer { get; set; }

    public Guid VehicleId { get; private set; }
    public Vehicle? Vehicle { get; set; }

    public Guid? WorkOrderId { get; private set; }
    public WorkOrder? WorkOrder { get; set; }

    public string Concern { get; private set; } = default!;

    public ServiceRequestState State { get; private set; }
    public string? EvaluationNotes { get; private set; }
    public string? RejectionReason { get; private set; }

    private ServiceRequest()
    {
    }

    private ServiceRequest(
        Guid id,
        Guid customerId,
        Guid vehicleId,
        string concern)
        : base(id)
    {
        CustomerId = customerId;
        VehicleId = vehicleId;
        Concern = concern;
        State = ServiceRequestState.Submitted;
    }

    public static Result<ServiceRequest> Create(
        Guid id,
        Guid customerId,
        Guid vehicleId,
        string concern)
    {
        if (id == Guid.Empty)
        {
            return ServiceRequestErrors.IdRequired;
        }

        if (customerId == Guid.Empty)
        {
            return ServiceRequestErrors.CustomerIdRequired;
        }

        if (vehicleId == Guid.Empty)
        {
            return ServiceRequestErrors.VehicleIdRequired;
        }

        if (string.IsNullOrWhiteSpace(concern))
        {
            return ServiceRequestErrors.ConcernRequired;
        }

        concern = concern.Trim();

        if (concern.Length > MechanicShopConstants.MaxConcernLength)
        {
            return ServiceRequestErrors.ConcernTooLong;
        }

        return new ServiceRequest(
            id,
            customerId,
            vehicleId,
            concern);
    }

    public Result<Updated> UpdateConcern(string concern)
    {
        if (State != ServiceRequestState.Submitted)
        {
            return ServiceRequestErrors.CannotBeModified;
        }

        if (string.IsNullOrWhiteSpace(concern))
        {
            return ServiceRequestErrors.ConcernRequired;
        }

        concern = concern.Trim();

        if (concern.Length > MechanicShopConstants.MaxConcernLength)
        {
            return ServiceRequestErrors.ConcernTooLong;
        }

        Concern = concern;

        return Result.Updated;
    }

    public Result<Updated> Schedule(Guid workOrderId)
    {
        if (State != ServiceRequestState.Submitted)
        {
            return ServiceRequestErrors.InvalidStateTransition(State, ServiceRequestState.Accepted);
        }

        if (workOrderId == Guid.Empty)
        {
            return ServiceRequestErrors.WorkOrderIdRequired;
        }

        if (WorkOrderId.HasValue)
        {
            return ServiceRequestErrors.WorkOrderAlreadyLinked;
        }

        WorkOrderId = workOrderId;
        State = ServiceRequestState.Accepted;

        return Result.Updated;
    }

    public Result<Updated> ReopenAfterWorkOrderDeletion(Guid workOrderId)
    {
        if (State != ServiceRequestState.Accepted || WorkOrderId != workOrderId)
        {
            return ServiceRequestErrors.InvalidStateTransition(State, ServiceRequestState.Submitted);
        }

        WorkOrderId = null;
        State = ServiceRequestState.Submitted;

        return Result.Updated;
    }

    public Result<Updated> Reject(string reason)
    {
        if (State != ServiceRequestState.Submitted)
        {
            return ServiceRequestErrors.InvalidStateTransition(
                State,
                ServiceRequestState.Rejected);
        }

        if (string.IsNullOrWhiteSpace(reason))
        {
            return ServiceRequestErrors.RejectionReasonRequired;
        }

        reason = reason.Trim();

        if (reason.Length > MechanicShopConstants.MaxRejectionReasonLength)
        {
            return ServiceRequestErrors.RejectionReasonTooLong;
        }

        RejectionReason = reason;
        State = ServiceRequestState.Rejected;

        return Result.Updated;
    }

    public Result<Updated> Cancel()
    {
        if (State != ServiceRequestState.Submitted)
        {
            return ServiceRequestErrors.CannotBeCancelled;
        }

        State = ServiceRequestState.Cancelled;

        return Result.Updated;
    }
}