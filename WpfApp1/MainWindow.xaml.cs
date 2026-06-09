using System;
using System.IO;
using System.Timers;
using System.Windows;
using System.Windows.Threading;

namespace Pomodoro
{
    public partial class MainWindow : Window
    {
        private Timer timer;
        private int secondsLeft;
        private bool isWorkPhase = true;
        private bool isRunning = false;
        private int completedCount = 0;
        private string historyFile = "pomodoro_history.txt";

        public MainWindow()
        {
            InitializeComponent();
            LoadHistory();
            ResetDisplay();
        }

        // Старт
        private void StartBtn_Click(object sender, RoutedEventArgs e)
        {
            if (isRunning)
            {
                // Пауза
                timer.Stop();
                isRunning = false;
                StartBtn.Content = "Старт";
                StatusText.Text = "На паузе";
            }
            else
            {
                // Запуск
                if (!GetSettings()) return;

                if (isWorkPhase)
                    secondsLeft = DemoCheck.IsChecked == true ? WorkSeconds() : WorkMinutes();
                else
                    secondsLeft = DemoCheck.IsChecked == true ? BreakSeconds() : BreakMinutes();

                UpdateDisplay();

                timer = new Timer(1000);
                timer.Elapsed += Tick;
                timer.Start();

                isRunning = true;
                StartBtn.Content = "Пауза";
                StatusText.Text = isWorkPhase ? "🍅 Работаем..." : "🌿 Отдыхаем...";
            }
        }

        // Сброс
        private void ResetBtn_Click(object sender, RoutedEventArgs e)
        {
            if (timer != null)
            {
                timer.Stop();
                timer.Dispose();
            }

            isRunning = false;
            isWorkPhase = true;
            StartBtn.Content = "Старт";
            ResetDisplay();
            StatusText.Text = "Готов к работе";
        }

        // Тик таймера
        private void Tick(object sender, ElapsedEventArgs e)
        {
            Dispatcher.Invoke(() =>
            {
                if (secondsLeft > 0)
                {
                    secondsLeft--;
                    UpdateDisplay();
                }

                if (secondsLeft <= 0)
                {
                    timer.Stop();
                    isRunning = false;
                    StartBtn.Content = "Старт";

                    if (isWorkPhase)
                    {
                        // Работа закончена
                        completedCount++;
                        CountText.Text = completedCount.ToString();

                        string record = $"[{DateTime.Now:HH:mm:ss}] Завершен помидор #{completedCount}";
                        HistoryList.Items.Insert(0, record);
                        SaveRecord(record);

                        MessageBox.Show("Время отдыхать! 🍅", "Помидор завершен");
                        isWorkPhase = false;
                        StatusText.Text = "Время отдыха!";
                    }
                    else
                    {
                        // Отдых закончен
                        string record = $"[{DateTime.Now:HH:mm:ss}] Отдых завершен";
                        HistoryList.Items.Insert(0, record);
                        SaveRecord(record);

                        MessageBox.Show("Время работать! 💪", "Отдых закончен");
                        isWorkPhase = true;
                        StatusText.Text = "Время работать!";
                    }

                    // Автозапуск следующей фазы
                    StartBtn_Click(null, null);
                }
            });
        }

        // Вспомогательные методы
        private int WorkSeconds() => int.Parse(WorkBox.Text);
        private int BreakSeconds() => int.Parse(BreakBox.Text);
        private int WorkMinutes() => int.Parse(WorkBox.Text) * 60;
        private int BreakMinutes() => int.Parse(BreakBox.Text) * 60;

        private bool GetSettings()
        {
            try
            {
                int work = int.Parse(WorkBox.Text);
                int rest = int.Parse(BreakBox.Text);
                if (work < 1 || rest < 1)
                {
                    MessageBox.Show("Время должно быть больше 0");
                    return false;
                }
                return true;
            }
            catch
            {
                MessageBox.Show("Введите числа");
                return false;
            }
        }

        private void UpdateDisplay()
        {
            if (DemoCheck.IsChecked == true)
                TimerText.Text = $"{secondsLeft:D2}:00";
            else
                TimerText.Text = $"{secondsLeft / 60:D2}:{secondsLeft % 60:D2}";
        }

        private void ResetDisplay()
        {
            int work = int.Parse(WorkBox.Text);
            TimerText.Text = DemoCheck.IsChecked == true ? $"{work:D2}:00" : $"{work:D2}:00";
        }

        private void SaveRecord(string record)
        {
            try
            {
                File.AppendAllText(historyFile, record + Environment.NewLine);
            }
            catch { }
        }

        private void LoadHistory()
        {
            try
            {
                if (File.Exists(historyFile))
                {
                    string[] lines = File.ReadAllLines(historyFile);
                    foreach (string line in lines)
                    {
                        HistoryList.Items.Add(line);
                        if (line.Contains("Завершен помидор"))
                            completedCount++;
                    }
                    CountText.Text = completedCount.ToString();
                }
            }
            catch { }
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string fileName = $"pomodoro_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
                string content = $"Помидор сессии - {DateTime.Now}\n";
                content += $"Всего завершено: {completedCount}\n";
                content += new string('-', 30) + "\n";

                foreach (var item in HistoryList.Items)
                    content += item + "\n";

                File.WriteAllText(fileName, content);
                MessageBox.Show($"Сохранено в {fileName}", "Готово");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }
    }
}
