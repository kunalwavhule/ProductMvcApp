namespace ProductMvcApp.Models
{
    public class RevenueCardModel
    {
        public decimal TotalRevenue { get; set; }

        public decimal GrowthPercent { get; set; }

        public bool IsPositive { get; set; }
    }
}
