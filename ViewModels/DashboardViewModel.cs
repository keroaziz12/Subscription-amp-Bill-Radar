using test.Models;

namespace test.ViewModels
{
    public class DashboardViewModel
    {
        public List<SubScriptitem> SubScriptitems { get; set; } = new();
        public decimal MonthluEstimatedtotal { get; set; }

        public int ActiveSubscriptionsCount { get; set; }

        public SubScriptitem? NextDueSupscribtion { get; set; }
        public SubScriptitem NewSupscription { get; set; } = new();
        public List<SubScriptitem> Supscriptions { get;  set; } = new();
    }
}
