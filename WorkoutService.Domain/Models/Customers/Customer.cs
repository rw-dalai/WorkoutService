using WorkoutService.Domain.Models.Shared;

namespace WorkoutService.Domain.Models.Customers;

public class Customer : BaseEntity
{
    // --- Properties ---
    
    public string Name { get; private set; }

    // INVARIANT: eindeutig, Unique Index uk_customer_email
    public Email Email { get; private set; }

    
    // --- EF Core Constructor ---

    // EF CORE: baut das Objekt beim Lesen und füllt danach die Properties
#pragma warning disable CS8618
    protected Customer() { }
#pragma warning restore CS8618

    
    // --- Business Constructor ---

    public Customer(string name, Email email)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(email);

        Name = name.Trim();
        Email = email;
    }
}
