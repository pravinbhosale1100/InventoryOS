namespace InventoryOS.Domain.Entities
{
    public class Supplier
    {
        public Guid Id { get; private set; }

        public string Name { get; private set; }

        public string? ContactPerson { get; private set; }

        public string? Email { get; private set; }

        public string? PhoneNumber { get; private set; }

        public string? GstNumber { get; private set; }

        public string? Address { get; private set; }

        public bool IsActive { get; private set; }

        public DateTime CreatedAt { get; private set; }

        public DateTime UpdatedAt { get; private set; }

        // Required by EF Core
        private Supplier()
        {
        }

        public Supplier(
            string name,
            string? contactPerson,
            string? email,
            string? phoneNumber,
            string? gstNumber,
            string? address)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Supplier name is required.");

            Id = Guid.NewGuid();
            Name = name.Trim();
            ContactPerson = contactPerson?.Trim();
            Email = email?.Trim();
            PhoneNumber = phoneNumber?.Trim();
            GstNumber = gstNumber?.Trim().ToUpper();
            Address = address?.Trim();

            IsActive = true;
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
        }

        public void UpdateDetails(
            string name,
            string? contactPerson,
            string? email,
            string? phoneNumber,
            string? gstNumber,
            string? address)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Supplier name is required.");

            Name = name.Trim();
            ContactPerson = contactPerson?.Trim();
            Email = email?.Trim();
            PhoneNumber = phoneNumber?.Trim();
            GstNumber = gstNumber?.Trim().ToUpper();
            Address = address?.Trim();

            UpdatedAt = DateTime.UtcNow;
        }

        public void Activate()
        {
            if (IsActive)
                return;

            IsActive = true;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Deactivate()
        {
            if (!IsActive)
                return;

            IsActive = false;
            UpdatedAt = DateTime.UtcNow;
        }

        public void ChangeEmail(string? email)
        {
            Email = email?.Trim();
            UpdatedAt = DateTime.UtcNow;
        }

        public void ChangePhoneNumber(string? phoneNumber)
        {
            PhoneNumber = phoneNumber?.Trim();
            UpdatedAt = DateTime.UtcNow;
        }

        public void ChangeAddress(string? address)
        {
            Address = address?.Trim();
            UpdatedAt = DateTime.UtcNow;
        }
    }
}