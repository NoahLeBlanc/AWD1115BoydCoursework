namespace FinancialDashboard.Models
{
    public class EarningMethod
    {
        public int EarningMethodId { get; set; }
        public string Name { get; set; } = "";

        public decimal PercentageReturn { get; set; }
        public decimal? Volatility { get; set; }

        public decimal CalculateEarnings( decimal amount, int years )
        {
            decimal rate = PercentageReturn / 100;

            return amount * (decimal)Math.Pow((double)(1 + rate), years) - amount;
        }
    }
}