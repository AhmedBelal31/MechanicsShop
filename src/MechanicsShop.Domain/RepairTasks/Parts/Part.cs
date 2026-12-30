using MechanicShop.Domain.Common;
using MechanicShop.Domain.Common.Results;

namespace MechanicShop.Domain.RepairTasks.Parts;

public sealed class Part : AuditableEntity
{
    public string? Name { get; private set; }
    public decimal Cost { get; private set; }
    public int Quantity { get; private set; }

    private Part()
    { }

    private Part(Guid id, string name, decimal cost, int quantity)
        : base(id)
    {
        Name = name;
        Cost = cost;
        Quantity = quantity;
    }

    internal void ApplyValidatedDetails(Part part, object mutationKey)
    {
        EnsureRepairTaskMutation(mutationKey);
        Name = part.Name;
        Cost = part.Cost;
        Quantity = part.Quantity;
    }

    internal static Result<Part> CreateForRepairTask(PartDetails details, object mutationKey)
    {
        EnsureRepairTaskMutation(mutationKey);
        var (id, name, cost, quantity) = details;

        if (string.IsNullOrWhiteSpace(name))
        {
            return PartErrors.NameRequired;
        }

        if (cost <= 0 || cost > 10000)
        {
            return PartErrors.CostInvalid;
        }

        if (quantity <= 0 || quantity > 10)
        {
            return PartErrors.QuantityInvalid;
        }

        return new Part(id, name.Trim(), cost, quantity);
    }

    private static void EnsureRepairTaskMutation(object mutationKey)
    {
        if (!RepairTask.IsPartMutationKey(mutationKey))
        {
            throw new InvalidOperationException("Parts must be changed through the repair task aggregate.");
        }
    }
}
