using ATMCashDemandForecasting.Models;
using System.Globalization;

namespace ATMCashDemandForecasting.Services
{
    public class DataGeneratorService
    {
        public string GenerateSyntheticData(string filePath)
        {
            var rng = new Random();
            var atmIds = new[] { 101, 102, 103, 104, 105 };
            var locationTypes = new[] { "Residential", "Commercial", "Office Area", "Shopping Mall", "Mixed" };
            var startDate = new DateTime(2024, 1, 1);
            var endDate = new DateTime(2024, 12, 31);

            var data = new List<AtmTransaction>();

            foreach (var atm in atmIds)
            {
                for (var date = startDate; date <= endDate; date = date.AddDays(1))
                {
                    string dayOfWeek = date.ToString("dddd", CultureInfo.InvariantCulture);
                    int isWeekend = (dayOfWeek == "Friday" || dayOfWeek == "Saturday") ? 1 : 0;
                    int isSalaryDay = (date.Day >= 25 || date.Day <= 5) ? 1 : 0;
                    int isHoliday = (date.Month == 3 && date.Day == 26) ? 1 : 0; // Example: Independence Day
                    int festivalSeason = (date.Month == 4 && date.Day <= 15) ||
                                         (date.Month == 6 && date.Day >= 14 && date.Day <= 21) ||
                                         (date.Month == 7 && date.Day >= 7 && date.Day <= 15) ? 1 : 0;

                    string location = locationTypes[rng.Next(locationTypes.Length)];

                    int baseWithdrawals = location switch
                    {
                        "Residential" => rng.Next(300, 600),
                        "Commercial" => rng.Next(500, 900),
                        "Office Area" => rng.Next(400, 700),
                        "Shopping Mall" => rng.Next(450, 800),
                        "Mixed" => rng.Next(350, 650),
                        _ => 500
                    };

                    double multiplier = 1.0;
                    if (isSalaryDay == 1) multiplier *= 1.5;
                    if (isWeekend == 1) multiplier *= 1.2;
                    if (isHoliday == 1 || festivalSeason == 1) multiplier *= 2.0;

                    int withdrawalsCount = (int)(baseWithdrawals * multiplier + rng.Next(-50, 50));
                    int withdrawalsAmount = withdrawalsCount * rng.Next(2000, 3000); // avg per txn

                    data.Add(new AtmTransaction
                    {
                        ATM_Id = atm,
                        Date = date,
                        DayOfWeek = dayOfWeek,
                        Is_Weekend = isWeekend,
                        Is_Salary_Day = isSalaryDay,
                        Is_Holiday = isHoliday,
                        Festival_Season = festivalSeason,
                        ATM_Location_Type = location,
                        Withdrawals_Count = withdrawalsCount,
                        Withdrawals_Amount = withdrawalsAmount
                    });
                }
            }

            using (var writer = new StreamWriter(filePath))
            {
                writer.WriteLine("ATM_Id,Date,DayOfWeek,Is_Weekend,Is_Salary_Day,Is_Holiday,Festival_Season,ATM_Location_Type,Withdrawals_Count,Withdrawals_Amount");

                foreach (var row in data)
                {
                    writer.WriteLine($"{row.ATM_Id},{row.Date:yyyy-MM-dd},{row.DayOfWeek},{row.Is_Weekend},{row.Is_Salary_Day},{row.Is_Holiday},{row.Festival_Season},{row.ATM_Location_Type},{row.Withdrawals_Count},{row.Withdrawals_Amount}");
                }
            }

            return filePath;
        }
    }
}
