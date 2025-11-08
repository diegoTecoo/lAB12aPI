namespace lAB12aPI.Models
{
    public class Invoice
    {
        public int Id { get; set; }              
        public DateTime Date { get; set; }       
        public decimal Total { get; set; }
        public bool Active { get; set; } = true;


        //FKS
        public int CustomerId { get; set; }
        public Customer Customer { get; set; }

        public int saleswomanId { get; set; }
        public Saleswoman Saleswoman { get; set; }

    }
}
