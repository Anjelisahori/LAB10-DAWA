namespace LAB10.Models
{
    public class Invoice
    {
        public int InvoiceID { get; set; }
        public DateTime Date { get; set; }
        public int CustomerID { get; set; }
        public Customer Customer { get; set; }
        // Relación: Una factura tiene muchos detalles
        public ICollection<Detail> Details { get; set; }
    }
}
