using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Imaging;

namespace ImageClassifier.Wpf
{
    public partial class MainWindow : Window
    {
        private readonly ImagePredictionService _predictionService;
        private bool _isBusy;
        private object TopPredictionsList;

        public MainWindow()
        {
            InitializeComponent();

            // Модель загружается один раз при старте окна.
            // Путь можно вынести в конфигурацию.
            var modelPath = Path.Combine(AppContext.BaseDirectory, "imageClassifier.zip");
            _predictionService = new ImagePredictionService(modelPath);
        }

        private void InitializeComponent()
        {
            throw new NotImplementedException();
        }

        private async void OnSelectImage_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Filter = "Изображения (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png|Все файлы (*.*)|*.*"
            };

            if (dialog.ShowDialog() != true)
                return;

            await AnalyzeImageAsync(dialog.FileName);
        }

        // Поддержка drag&drop (доп. задание 5)
        private void OnWindow_DragOver(object sender, DragEventArgs e)
        {
            e.Effects = e.Data.GetDataPresent(DataFormats.FileDrop)
                ? DragDropEffects.Copy
                : DragDropEffects.None;
            e.Handled = true;
        }

        private async void OnWindow_Drop(object sender, DragEventArgs e)
        {
            if (!e.Data.GetDataPresent(DataFormats.FileDrop))
                return;

            var files = (string[])e.Data.GetData(DataFormats.FileDrop);
            var imageFile = files?.FirstOrDefault(IsImageFile);
            if (imageFile == null)
                return;

            await AnalyzeImageAsync(imageFile);
        }

        private static bool IsImageFile(string path)
        {
            var ext = Path.GetExtension(path)?.ToLowerInvariant();
            return ext == ".jpg" || ext == ".jpeg" || ext == ".png";
        }

        private async Task AnalyzeImageAsync(string imagePath)
        {
            if (_isBusy)
                return;

            _isBusy = true;
            try
            {
                // Превью
                PreviewImage.Source = LoadBitmapSafe(imagePath);
                ResultText.Text = "Анализ...";
                TopPredictionsList.ItemsSource = null;

                // Предсказание в фоне, чтобы не блокировать UI
                var result = await Task.Run(() => _predictionService.Predict(imagePath));

                ResultText.Text = $"Модель думает, что это: {result.PredictedLabel}";

                // Топ-3 по вероятностям (доп. задание 4)
                if (result.Score != null && result.Score.Length > 0)
                {
                    var top3 = BuildTopPredictions(result);
                    TopPredictionsList.ItemsSource = top3;
                }
            }
            catch (Exception ex)
            {
                ResultText.Text = $"Ошибка: {ex.Message}";
                TopPredictionsList.ItemsSource = null;
            }
            finally
            {
                _isBusy = false;
            }
        }

        private static BitmapImage LoadBitmapSafe(string path)
        {
            // Загружаем через MemoryStream, чтобы не держать файл заблокированным
            using var stream = File.OpenRead(path);
            var bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.StreamSource = stream;
            bitmap.EndInit();
            bitmap.Freeze();
            return bitmap;
        }

        private static List<PredictionResultViewModel> BuildTopPredictions(ModelOutput result)
        {
            // В ML.NET порядок Score соответствует порядку ключей,
            // который задаётся MapValueToKey. Чтобы получить имена классов,
            // нужно либо знать порядок меток, либо использовать
            // модель/словарь ключей. Здесь показываем индексы,
            // а если у вас сохранён словарь меток — подставьте имена.
            var items = new List<PredictionResultViewModel>();
            for (int i = 0; i < result.Score.Length; i++)
            {
                items.Add(new PredictionResultViewModel
                {
                    Label = $"Класс #{i}",
                    Probability = result.Score[i]
                });
            }

            return items
                .OrderByDescending(x => x.Probability)
                .Take(3)
                .ToList();
        }
    }

    internal class PredictionResultViewModel
    {
        public object Probability { get; internal set; }
    }

    internal class ImagePredictionService
    {
        private string modelPath;

        public ImagePredictionService(string modelPath)
        {
            this.modelPath = modelPath;
        }

        internal ModelOutput Predict(string imagePath)
        {
            throw new NotImplementedException();
        }
    }
}