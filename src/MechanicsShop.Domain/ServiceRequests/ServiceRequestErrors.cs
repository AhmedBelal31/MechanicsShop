using MechanicShop.Domain.Common.Constants;
using MechanicShop.Domain.Common.Results;
using MechanicShop.Domain.ServiceRequests.Enums;

namespace MechanicShop.Domain.ServiceRequests;

public static class ServiceRequestErrors
{
    public static readonly Error IdRequired =
        Error.Validation(
            "ServiceRequests.IdRequired",
            "A service request ID is required.");

    public static readonly Error CustomerIdRequired =
        Error.Validation(
            "ServiceRequests.CustomerIdRequired",
            "A customer ID is required.");

    public static readonly Error VehicleIdRequired =
        Error.Validation(
            "ServiceRequests.VehicleIdRequired",
            "A vehicle ID is required.");

    public static readonly Error ConcernRequired =
        Error.Validation(
            "ServiceRequests.ConcernRequired",
            "A description of the vehicle concern is required.");

    public static readonly Error ConcernTooLong =
        Error.Validation(
            "ServiceRequests.ConcernTooLong",
            $"The vehicle concern cannot exceed {MechanicShopConstants.MaxConcernLength} characters.");

    public static readonly Error CannotBeModified =
        Error.Conflict(
            "ServiceRequests.CannotBeModified",
            "Only submitted service requests can be modified.");

    public static readonly Error CannotBeCancelled =
        Error.Conflict(
            "ServiceRequests.CannotBeCancelled",
            "Only submitted service requests can be cancelled.");

    public static readonly Error CannotBeRejected =
        Error.Conflict(
            "ServiceRequests.CannotBeRejected",
            "Only submitted service requests can be rejected.");

    public static readonly Error WorkOrderIdRequired =
        Error.Validation(
            "ServiceRequests.WorkOrderIdRequired",
            "A work order ID is required to schedule the service request.");

    public static readonly Error WorkOrderAlreadyLinked =
        Error.Conflict(
            "ServiceRequests.WorkOrderAlreadyLinked",
            "This service request is already linked to a work order.");

    public static readonly Error RejectionReasonRequired =
        Error.Validation(
            "ServiceRequests.RejectionReasonRequired",
            "A rejection reason is required.");

    public static readonly Error RejectionReasonTooLong =
        Error.Validation(
            "ServiceRequests.RejectionReasonTooLong",
            $"The rejection reason cannot exceed {MechanicShopConstants.MaxRejectionReasonLength} characters.");

    public static Error InvalidStateTransition(
        ServiceRequestState currentState,
        ServiceRequestState requestedState) =>
        Error.Conflict(
            "ServiceRequests.InvalidStateTransition",
            $"The service request cannot transition from '{currentState}' to '{requestedState}'.");
}