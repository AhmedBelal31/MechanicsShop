using MechanicShop.Domain.Common;
using MechanicShop.Domain.Common.Results;
using MechanicShop.Domain.RepairTasks.Enums;
using MechanicShop.Domain.RepairTasks.Parts;

namespace MechanicShop.Domain.RepairTasks;

public sealed class RepairTask : AuditableEntity
{
    private static readonly object PartMutationKey = new();

    public string Name { get; private set; }
    public decimal TechnicianCost { get; private set; }
    public RepairDurationInMinutes EstimatedDurationInMins { get; private set; }

    private readonly List<Part> _parts = [];
    public IEnumerable<Part> Parts => _parts.AsReadOnly();
    public decimal TotalCost => TechnicianCost + Parts.Sum(p => p.Cost * p.Quantity);

#pragma warning disable CS8618

    private RepairTask()
    { }

#pragma warning restore CS8618

    private RepairTask(Guid id, string name, decimal technicianCost, RepairDurationInMinutes estimatedDurationInMins, List<Part> parts)
        : base(id)
    {
        Name = name;
        TechnicianCost = technicianCost;
        EstimatedDurationInMins = estimatedDurationInMins;
        _parts = parts;
    }

    public static Result<RepairTask> Create(Guid id, string name, decimal technicianCost, RepairDurationInMinutes estimatedDurationInMins, IEnumerable<PartDetails> parts)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return RepairTaskErrors.NameRequired;
        }

        if (technicianCost <= 0)
        {
            return RepairTaskErrors.TechnicianCostInvalid;
        }

        if (!Enum.IsDefined(estimatedDurationInMins))
        {
            return RepairTaskErrors.DurationInvalid;
        }

        var preparedParts = PrepareParts(parts);
        if (preparedParts.IsError)
        {
            return preparedParts.Errors;
        }

        return new RepairTask(id, name.Trim(), technicianCost, estimatedDurationInMins, preparedParts.Value);
    }

    public Result<Updated> UpsertParts(IEnumerable<PartDetails> parts)
    {
        var preparedParts = PrepareParts(parts);
        if (preparedParts.IsError)
        {
            return preparedParts.Errors;
        }

        ApplyPartChanges(preparedParts.Value);
        return Result.Updated;
    }

    public Result<Updated> Update(string name, decimal technicianCost, RepairDurationInMinutes estimatedDurationInMins)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return RepairTaskErrors.NameRequired;
        }

        if (technicianCost <= 0 || technicianCost > 10000)
        {
            return RepairTaskErrors.TechnicianCostInvalid;
        }

        if (!Enum.IsDefined(estimatedDurationInMins))
        {
            return RepairTaskErrors.DurationInvalid;
        }

        Name = name.Trim();
        TechnicianCost = technicianCost;
        EstimatedDurationInMins = estimatedDurationInMins;

        return Result.Updated;
    }

    public Result<Updated> Update(string name, decimal technicianCost, RepairDurationInMinutes estimatedDurationInMins, IEnumerable<PartDetails> parts)
    {
        var preparedParts = PrepareParts(parts);
        if (preparedParts.IsError)
        {
            return preparedParts.Errors;
        }

        var updated = Update(name, technicianCost, estimatedDurationInMins);
        if (updated.IsError)
        {
            return updated.Errors;
        }

        ApplyPartChanges(preparedParts.Value);
        return Result.Updated;
    }

    internal static bool IsPartMutationKey(object key) => ReferenceEquals(key, PartMutationKey);

    private static Result<List<Part>> PrepareParts(IEnumerable<PartDetails> parts)
    {
        var preparedParts = new List<Part>();
        var ids = new HashSet<Guid>();
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var details in parts)
        {
            var result = Part.CreateForRepairTask(details, PartMutationKey);
            if (result.IsError)
            {
                return result.Errors;
            }

            var part = result.Value;
            if (!ids.Add(part.Id))
            {
                return RepairTaskErrors.DuplicatePartId;
            }

            if (!names.Add(part.Name!))
            {
                return RepairTaskErrors.DuplicateName;
            }

            preparedParts.Add(part);
        }

        return preparedParts;
    }

    private void ApplyPartChanges(List<Part> parts)
    {
        var incomingIds = parts.Select(part => part.Id).ToHashSet();
        _parts.RemoveAll(part => !incomingIds.Contains(part.Id));

        foreach (var incoming in parts)
        {
            var existing = _parts.FirstOrDefault(part => part.Id == incoming.Id);
            if (existing is null)
            {
                _parts.Add(incoming);
            }
            else
            {
                existing.ApplyValidatedDetails(incoming, PartMutationKey);
            }
        }
    }
}
