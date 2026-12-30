using MechanicShop.Domain.Common;

namespace MechanicShop.Domain.Workorders.Events;

public sealed class WorkOrderCollectionModified(
    DateOnly? scheduleDate = null,
    bool invalidateServiceRequests = false) : DomainEvent
{
    public DateOnly? ScheduleDate { get; } = scheduleDate;
    public bool InvalidateServiceRequests { get; } = invalidateServiceRequests;
}
