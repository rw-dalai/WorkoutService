using WorkoutService.Domain.Models.Customers;
using WorkoutService.Domain.Models.Shared;

namespace WorkoutService.Domain.Models.Goals;

// EF CORE: eine Tabelle für alle Ziele, die Spalte type nennt die Kindklasse
public abstract class Goal : BaseEntity
{
    // RELATION: 1:n uni, Aggregation, das Goal kennt seinen Customer, FK CustomerId, not null
    public Customer Customer { get; private set; }

    // INHERITANCE: die Spalte type, EF Core setzt den Wert selbst, darum null! statt eines Werts im Konstruktor
    public string Type { get; private set; } = null!;

    // EF CORE: baut das Objekt beim Lesen und füllt danach die Properties
#pragma warning disable CS8618
    protected Goal() { }
#pragma warning restore CS8618

    protected Goal(Customer customer)
    {
        ArgumentNullException.ThrowIfNull(customer);

        Customer = customer;
    }
}
