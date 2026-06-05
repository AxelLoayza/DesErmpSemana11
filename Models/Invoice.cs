namespace semana11.Models

{
    public class Invoice
    {
        public int InvoiceID { get; set; }   


        public int CustomerID { get; set; }
        public Customer Customer { get; set; }

        public DateTime Date { get; set; }
        public string InvoiceNumber { get; set; } = string.Empty;
        public float Total { get; set; }

        public ICollection<Detail> Details { get; set; } = new List<Detail>();
    }

}
