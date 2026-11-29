using Microsoft.Extensions.ML;
using Microsoft.ML;
using System;
using System.IO;

namespace ImageClassifier.Core
{
    public class ImagePredictionService : IDisposable
    {
        private readonly PredictionEnginePool<ModelInput, ModelOutput> _predictionPool;
        private readonly MLContext _mlContext;
        private readonly ITransformer _model;

        public ImagePredictionService(string modelPath)
        {
            _mlContext = new MLContext();
            _model = _mlContext.Model.Load(modelPath, out _);

            // 手动构建 PredictionEnginePool（不依赖 DI 容器）
            var poolOptions = new PredictionEnginePoolOptions<ModelInput, ModelOutput>();
            _predictionPool = new PredictionEnginePool<ModelInput, ModelOutput>(
                _mlContext, _model, poolOptions);
        }

        public ModelOutput Predict(string imagePath)
        {
            var input = new ModelInput
            {
                Image = File.ReadAllBytes(imagePath),
                ImagePath = imagePath
            };
            return _predictionPool.Predict(input);
        }

        public void Dispose()
        {
            _predictionPool?.Dispose();
        }
    }
}