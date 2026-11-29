using Microsoft.ML;
using System;
using System.IO;

namespace ImageClassifier.Core
{
    public class ImagePredictionService : IDisposable
    {
        private readonly MLContext _mlContext;
        private readonly ITransformer _model;
        private readonly PredictionEngine<ModelInput, ModelOutput> _predictionEngine;
        private readonly object _lock = new object();
        private bool _disposed;

        public ImagePredictionService(string modelPath)
        {
            _mlContext = new MLContext();
            _model = _mlContext.Model.Load(modelPath, out _);
            _predictionEngine = _mlContext.Model
                .CreatePredictionEngine<ModelInput, ModelOutput>(_model);
        }

        public ModelOutput Predict(string imagePath)
        {
            if (_disposed)
                throw new ObjectDisposedException(nameof(ImagePredictionService));

            lock (_lock)
            {
                var input = new ModelInput
                {
                    Image = File.ReadAllBytes(imagePath),
                    ImagePath = imagePath
                };
                return _predictionEngine.Predict(input);
            }
        }

        public void Dispose()
        {
            if (_disposed) return;
            _predictionEngine?.Dispose();
            _disposed = true;
        }
    }
}