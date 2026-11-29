using Microsoft.ML;
using Microsoft.ML.Trainers;
using System.Data;

var mlContext = new MLContext(seed: 0);
string dataPath = Path.Combine(AppContext.BaseDirectory, "data.csv");

IDataView dataView = mlContext.Data.LoadFromTextFile<StudyData>(
    path: dataPath, hasHeader: true, separatorChar: ',');

internal class StudyData
{
}

// Одна и та же разбивка для всех алгоритмов
IDataView trainData = split.TrainSet;

internal class split
{
    public static IDataView TrainSet { get; internal set; }
}

IDataView testData = split.TestSet;

// Общая часть конвейера: признаки + нормализация
var featurePipeline = mlContext.Transforms
    .Concatenate("Features", nameof(StudyData.StudyHours))
    .Append(mlContext.Transforms.NormalizeMinMax("Features"));

// Три тренера
var trainers = new (string Name, IEstimator<ITransformer> Trainer)[]
{
    ("Sdca", mlContext.Regression.Trainers.Sdca(
        labelColumnName: nameof(StudyData.Score),
        maximumNumberOfIterations: 100)),

    ("LbfgsPoissonRegression", mlContext.Regression.Trainers.LbfgsPoissonRegression(
        labelColumnName: nameof(StudyData.Score))),

    ("FastTree", mlContext.Regression.Trainers.FastTree(
        labelColumnName: nameof(StudyData.Score),
        numberOfLeaves: 2,          // мало листьев — модель простая, как линейная
        numberOfTrees: 20,
        minimumExampleCountPerLeaf: 1))
};

Console.WriteLine($"{"Алгоритм",-24} {"MAE",8} {"RMSE",8} {"R²",8}");
Console.WriteLine(new string('-', 52));

foreach (var (name, trainer) in trainers)
{
    var pipeline = featurePipeline.Append(trainer);
    ITransformer model = pipeline.Fit(trainData);

    IDataView predictions = model.Transform(testData);
    var metrics = mlContext.Regression.Evaluate(
        predictions, labelColumnName: nameof(StudyData.Score));

    Console.WriteLine($"{name,-24} {metrics.MeanAbsoluteError,8:F2} " +
                      $"{metrics.RootMeanSquaredError,8:F2} {metrics.RSquared,8:F2}");
}