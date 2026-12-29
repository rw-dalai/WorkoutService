using WorkoutService.Domain.Models.Shared;

namespace WorkoutService.Domain.Models.Customers;

// SECURITY: das Passwort kommt mit der Security, bis dahin nur Customer und Rolle
public class UserAccount : BaseEntity
{
    // --- Properties ---

    // RELATION: 1:1 uni, Aggregation, der UserAccount kennt seinen Customer, FK CustomerId, not null, unique
    public Customer Customer { get; private set; }

    public Role Role { get; private set; }

    
    // --- EF Core Constructor ---

    // EF CORE: baut das Objekt beim Lesen und füllt danach die Properties
#pragma warning disable CS8618
    protected UserAccount() { }
#pragma warning restore CS8618

    
    // --- Business Constructor ---

    public UserAccount(Customer customer, Role role)
    {
        ArgumentNullException.ThrowIfNull(customer);

        Customer = customer;
        Role = role;
    }
}
