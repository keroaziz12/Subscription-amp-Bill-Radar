namespace test.Models
{
    public class SubScriptitem
    {
        public int id { get; set; }
        public string ServiceName { get; set; } = string.Empty;
         public decimal Amount { get; set; }
        public string BillingCycle { get; set; } = string.Empty;
        public DateTime NextDueDate { get; set; }

        public bool IsActive { get; set; }
    }
}
