using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.ML;
using ImageClassifier.Core;

public partial class App : Application
{
    public IServiceProvider Services { get; }

    public App()
    {
        var services = new ServiceCollection();

        services.AddPredictionEnginePool<ModelInput, ModelOutput>()
            .FromFile(modelName: "ImageClassifier",
                      filePath: "imageClassifier.zip",
                      watchForChanges: true);

        Services = services.BuildServiceProvider();
    }
}