
namespace Domain.Model.Common;

public abstract class Entity
{
    public Guid Id { get; } = Guid.NewGuid();

    protected Entity() { }

    public override bool Equals(object? obj) => obj is Entity same && Id == same.Id;

    public override int GetHashCode() => Id.GetHashCode();
}

