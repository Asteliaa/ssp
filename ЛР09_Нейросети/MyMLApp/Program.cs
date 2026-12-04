using System;
using Microsoft.ML;
using Microsoft.ML.Data;

namespace MyMLApp
{
    // 1. Структура данных из CSV-файла (номер колонки задает LoadColumn)
    public class EmailData
    {
        [LoadColumn(0)] public string Subject { get; set; } = string.Empty;
        [LoadColumn(1)] public string Message { get; set; } = string.Empty;
        [LoadColumn(2)] public float SenderKnown { get; set; }
        [LoadColumn(3)] public float HasAttachments { get; set; }
        [LoadColumn(4)] public bool Label { get; set; }   // IsSpam: 1 - спам, 0 - не спам
    }

    // 2. Результат предсказания
    public class EmailPrediction
    {
        [ColumnName("PredictedLabel")]
        public bool Prediction { get; set; }
        public float Probability { get; set; }
        public float Score { get; set; }
    }

    class Program
    {
        static void Main()
        {
            // 3. Контекст ML.NET (seed - чтобы результаты повторялись)
            var mlContext = new MLContext(seed: 1);

            // 4. Загрузка данных из CSV
            IDataView dataView = mlContext.Data.LoadFromTextFile<EmailData>(
                path: Path.Combine(AppContext.BaseDirectory, "data.csv"),
                separatorChar: ',',
                hasHeader: true);

            // 5. Разделение на обучающую и тестовую выборки (80% / 20%)
            var split = mlContext.Data.TrainTestSplit(dataView, testFraction: 0.2);

            // 6. Пайплайн: тексты в числа, объединение признаков, классификатор
            var pipeline = mlContext.Transforms.Text.FeaturizeText("SubjectFeatures", nameof(EmailData.Subject))
                .Append(mlContext.Transforms.Text.FeaturizeText("MessageFeatures", nameof(EmailData.Message)))
                .Append(mlContext.Transforms.Concatenate("Features",
                    "SubjectFeatures", "MessageFeatures",
                    nameof(EmailData.SenderKnown), nameof(EmailData.HasAttachments)))
                .Append(mlContext.BinaryClassification.Trainers.SdcaLogisticRegression());

            Console.WriteLine("=== Основная модель (FeaturizeText) ===");
            Run(mlContext, dataView, split, pipeline);

            // 7. Дополнительное задание: ApplyWordEmbedding
            // TextNormalize и TokenizeIntoWords разбивают текст на слова,
            // ApplyWordEmbedding заменяет слова готовыми векторами
            var embeddingPipeline = mlContext.Transforms.Text.NormalizeText("SubjectNorm", nameof(EmailData.Subject))
                .Append(mlContext.Transforms.Text.NormalizeText("MessageNorm", nameof(EmailData.Message)))
                .Append(mlContext.Transforms.Text.TokenizeIntoWords("SubjectTokens", "SubjectNorm"))
                .Append(mlContext.Transforms.Text.TokenizeIntoWords("MessageTokens", "MessageNorm"))
                .Append(mlContext.Transforms.Text.ApplyWordEmbedding("SubjectFeatures", "SubjectTokens",
                    Microsoft.ML.Transforms.Text.WordEmbeddingEstimator.PretrainedModelKind.SentimentSpecificWordEmbedding))
                .Append(mlContext.Transforms.Text.ApplyWordEmbedding("MessageFeatures", "MessageTokens",
                    Microsoft.ML.Transforms.Text.WordEmbeddingEstimator.PretrainedModelKind.SentimentSpecificWordEmbedding))
                .Append(mlContext.Transforms.Concatenate("Features",
                    "SubjectFeatures", "MessageFeatures",
                    nameof(EmailData.SenderKnown), nameof(EmailData.HasAttachments)))
                .Append(mlContext.BinaryClassification.Trainers.SdcaLogisticRegression());

            Console.WriteLine("\n=== Дополнительно: ApplyWordEmbedding ===");
            try
            {
                Run(mlContext, dataView, split, embeddingPipeline);
            }
            catch (Exception ex)
            {
                // При первом запуске ML.NET скачивает словарь векторов из интернета
                Console.WriteLine($"Не удалось применить ApplyWordEmbedding: {ex.Message}");
            }
        }

        static void Run(MLContext mlContext, IDataView allData,
            DataOperationsCatalog.TrainTestData split, IEstimator<ITransformer> pipeline)
        {
            // Оценка качества: обучаем на 80%, проверяем на остальных 20%
            var testModel = pipeline.Fit(split.TrainSet);
            var metrics = mlContext.BinaryClassification.Evaluate(testModel.Transform(split.TestSet));
            Console.WriteLine($"Accuracy: {metrics.Accuracy:P2}");
            Console.WriteLine($"AUC:      {metrics.AreaUnderRocCurve:P2}");
            Console.WriteLine($"F1:       {metrics.F1Score:P2}");

            // Итоговая модель обучается на всех данных
            var model = pipeline.Fit(allData);
            var predictor = mlContext.Model.CreatePredictionEngine<EmailData, EmailPrediction>(model);

            // Новые письма, которых нет в обучающей выборке
            var emails = new[]
            {
                new EmailData { Subject = "Free prize inside", Message = "Click now to claim your free money",
                                SenderKnown = 0, HasAttachments = 0 },
                new EmailData { Subject = "Meeting about the lab", Message = "Please send the report before our meeting on Monday",
                                SenderKnown = 1, HasAttachments = 1 }
            };

            foreach (var email in emails)
            {
                var prediction = predictor.Predict(email);
                Console.WriteLine($"\nТема: {email.Subject}");
                Console.WriteLine($"Текст: {email.Message}");
                Console.WriteLine($"Предсказание: {(prediction.Prediction ? "СПАМ" : "НЕ СПАМ")}");
                Console.WriteLine($"Вероятность спама: {prediction.Probability:P2}");
            }
        }
    }
}
