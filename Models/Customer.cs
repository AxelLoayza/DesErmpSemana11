namespace semana11.Models
{
    public class Customer
    {
        public int CustomerID { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string DocumentNumber { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        
        public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
    }
}
