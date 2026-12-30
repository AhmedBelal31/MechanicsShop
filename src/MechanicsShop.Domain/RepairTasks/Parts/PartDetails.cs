namespace MechanicShop.Domain.RepairTasks.Parts;

public sealed record PartDetails(Guid Id, string Name, decimal Cost, int Quantity);
