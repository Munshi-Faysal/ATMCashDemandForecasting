using Microsoft.ML.Data;

namespace ATMCashDemandForecasting.Models.ML
{
    public class AtmModelInput
    {
        [LoadColumn(0)] public float ATM_Id { get; set; }            // int → float
        [LoadColumn(1)] public string Date { get; set; }
        [LoadColumn(2)] public string DayOfWeek { get; set; }
        [LoadColumn(3)] public float Is_Weekend { get; set; }        // int → float
        [LoadColumn(4)] public float Is_Salary_Day { get; set; }     // int → float
        [LoadColumn(5)] public float Is_Holiday { get; set; }        // int → float
        [LoadColumn(6)] public float Festival_Season { get; set; }   // int → float
        [LoadColumn(7)] public string ATM_Location_Type { get; set; }
        [LoadColumn(8)] public float Withdrawals_Count { get; set; } // int → float

        // Label
        [LoadColumn(9), ColumnName("Label")] public float Withdrawals_Amount { get; set; }
    }
    public class AtmModelOutput
    {
        public float Score { get; set; } // Predicted Withdrawals Amount
    }
}
