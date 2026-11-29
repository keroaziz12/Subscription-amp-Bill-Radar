namespace test.Models
{
    public class SubScriptitem
    {
        public int id { get; set; }
        public string ServiceName { get; set; }
         public decimal Amount { get; set; }
        public string BillingCycle { get; set; }
        public DateTime NextDueDate { get; set; }

        public bool IsActive { get; set; }
    }
}
