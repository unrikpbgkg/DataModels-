using Microsoft.ML.Data;

namespace ScorePredictor;

// Входные данные: часы подготовки + реальная оценка
public class StudyData
{
    [LoadColumn(0)]
    public float StudyHours { get; set; }

    [LoadColumn(1)]
    public float Score { get; set; }
}

// Результат предсказания
public class ScorePrediction
{
    [ColumnName("Score")]
    public float PredictedScore { get; set; }
}