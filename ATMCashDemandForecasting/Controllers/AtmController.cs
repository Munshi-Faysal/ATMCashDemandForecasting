using ATMCashDemandForecasting.Models;
using ATMCashDemandForecasting.Models.ML;
using ATMCashDemandForecasting.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ATMCashDemandForecasting.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AtmController : ControllerBase
    {
        // Temporary storage (later replace with DB or CSV load)
        private static readonly List<AtmTransaction> _transactions = new();

     

        private readonly DataGeneratorService _dataGenerator;
        private readonly MlService _mlService;

        // ✅ Services are injected automatically by ASP.NET Core
        public AtmController(DataGeneratorService dataGenerator, MlService mlService)
        {
            _dataGenerator = dataGenerator;
            _mlService = mlService;
        }

        [HttpGet("history")]
        public IActionResult GetHistory()
        {
            return Ok(_transactions.Take(20)); // return first 20 rows
        }

        [HttpPost("add")]
        public IActionResult AddTransaction([FromBody] AtmTransaction txn)
        {
            _transactions.Add(txn);
            return Ok(new { message = "Transaction added successfully" });
        }

        [HttpGet("generate-dataset")]
        public IActionResult GenerateDataset()
        {
            string filePath = Path.Combine(Directory.GetCurrentDirectory(), "atm_dataset.csv");
            _dataGenerator.GenerateSyntheticData(filePath);

            var bytes = System.IO.File.ReadAllBytes(filePath);
            return File(bytes, "text/csv", "atm_dataset.csv");
        }





        [HttpPost("train")]
        public IActionResult TrainModel()
        {
            string filePath = Path.Combine(Directory.GetCurrentDirectory(), "atm_dataset.csv");
            var message = _mlService.Train(filePath);
            return Ok(new { message });
        }

       
        [HttpPost("predict")]
        public IActionResult Predict([FromBody] AtmModelInput input)
        {
            try
            {
                var prediction = _mlService.Predict(input);
                return Ok(new { PredictedWithdrawalsAmount = prediction });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

    }
}
