namespace ATMCashDemandForecasting.Models
{
    public class AtmTransaction
    {
        public int ATM_Id { get; set; }
        public DateTime Date { get; set; }
        public string DayOfWeek { get; set; }
        public int Is_Weekend { get; set; }
        public int Is_Salary_Day { get; set; }
        public int Is_Holiday { get; set; }
        public int Festival_Season { get; set; }
        public string ATM_Location_Type { get; set; }
        public int Withdrawals_Count { get; set; }
        public int Withdrawals_Amount { get; set; }  // This is our Label for ML
    }
}
