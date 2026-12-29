namespace WorkoutService.Domain.Models.Shared;

// EF CORE: keine eigene Tabelle, jede Entity erbt Id und Gleichheit
public abstract class BaseEntity
{
    // --- Id ---

    // EF CORE: die Datenbank vergibt die Id beim Insert, vorher ist sie 0
    public long Id { get; private set; }

    // --- Equality ---

    // EQUALITY: Fassung der IDE, dazu IsTransient, ohne Id ist ein Objekt nur sich selbst gleich
    protected bool Equals(BaseEntity other)
    {
        return !IsTransient() && Id == other.Id;
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((BaseEntity)obj);
    }

    // EQUALITY: der Hash ändert sich beim Speichern, darum keine Entity in ein HashSet
    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }

    // EF CORE: transient, noch nie gespeichert
    private bool IsTransient()
    {
        return Id == 0;
    }
}
