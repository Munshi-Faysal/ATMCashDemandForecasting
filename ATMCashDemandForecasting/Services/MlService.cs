using ATMCashDemandForecasting.Models.ML;
using Microsoft.ML;

namespace ATMCashDemandForecasting.Services
{
    public class MlService
    {
        private readonly string _modelPath = Path.Combine(Directory.GetCurrentDirectory(), "atm_model.zip");
        private readonly MLContext _mlContext;
        private ITransformer _trainedModel;

        public MlService()
        {
            _mlContext = new MLContext(seed: 0);

            // If model exists, load it
            if (File.Exists(_modelPath))
            {
                _trainedModel = _mlContext.Model.Load(_modelPath, out var schema);
            }
        }

        // Train and save model
        public string Train(string csvPath)
        {
            IDataView data = _mlContext.Data.LoadFromTextFile<AtmModelInput>(
                path: csvPath,
                hasHeader: true,
                separatorChar: ',');

            var pipeline = _mlContext.Transforms.Categorical.OneHotEncoding(new[]
            {
                new InputOutputColumnPair("DayOfWeek"),
                new InputOutputColumnPair("ATM_Location_Type")
            })
            .Append(_mlContext.Transforms.Concatenate("Features",
                "ATM_Id", "Is_Weekend", "Is_Salary_Day", "Is_Holiday", "Festival_Season",
                "Withdrawals_Count", "DayOfWeek", "ATM_Location_Type"))
            .Append(_mlContext.Regression.Trainers.FastTree());

            _trainedModel = pipeline.Fit(data);
            _mlContext.Model.Save(_trainedModel, data.Schema, _modelPath);

            return $"Model trained and saved at {_modelPath}";
        }

        // Predict using loaded model
        public float Predict(AtmModelInput input)
        {
            if (_trainedModel == null)
                throw new Exception("Model not trained yet. Please train the model first.");

            var predictionEngine = _mlContext.Model.CreatePredictionEngine<AtmModelInput, AtmModelOutput>(_trainedModel);
            var result = predictionEngine.Predict(input);
            return result.Score;
        }
    }
}
