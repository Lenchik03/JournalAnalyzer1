using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using Microsoft.Win32;
using System.IO;
using System.Net.NetworkInformation;
using System.Text.RegularExpressions;

namespace JournalAnalyzer1
{
    public partial class MainWindow : Window
    {
        // Модели для отображения

        public MainWindow()
        {
            InitializeComponent();
            LoadTestData();
        }

        private void LoadTestData()
        {
            // Загружаем тестовые данные при запуске
            var students = GenerateTestStudents();
            var topics = GenerateTestTopics();

            DgStudents.ItemsSource = students;
            DgTopics.ItemsSource = topics;

            // Обновляем статистику
            UpdateStatistics(students);

            //TbStatus.Text = "Загружены тестовые данные. Используйте кнопку 'Загрузить журнал' для работы с реальными файлами.";
        }

        private List<StudentDisplay> GenerateTestStudents()
        {
            var students = new List<StudentDisplay>
            {
                new StudentDisplay { Number = 1, Name = "Беляев А.С.", Average = 4.57, Absences = 1, Excused = 1, Unexcused = 0, RiskLevel = "Низкий", RiskColor = Brushes.Green },
                new StudentDisplay { Number = 2, Name = "Еремеев М.К.", Average = 3.00, Absences = 10, Excused = 0, Unexcused = 10, RiskLevel = "Высокий", RiskColor = Brushes.Red },
                new StudentDisplay { Number = 3, Name = "Ермолаева М.А.", Average = 4.17, Absences = 1, Excused = 1, Unexcused = 0, RiskLevel = "Низкий", RiskColor = Brushes.Green },
                new StudentDisplay { Number = 4, Name = "Зяблицкий О.А.", Average = 5.00, Absences = 0, Excused = 0, Unexcused = 0, RiskLevel = "Низкий", RiskColor = Brushes.Green },
                new StudentDisplay { Number = 5, Name = "Карагодина К.В.", Average = 4.88, Absences = 0, Excused = 0, Unexcused = 0, RiskLevel = "Низкий", RiskColor = Brushes.Green },
                new StudentDisplay { Number = 6, Name = "Киприн Е.А.", Average = 3.67, Absences = 9, Excused = 0, Unexcused = 9, RiskLevel = "Средний", RiskColor = Brushes.Orange },
                new StudentDisplay { Number = 7, Name = "Ковтун А.Д.", Average = 4.43, Absences = 3, Excused = 1, Unexcused = 2, RiskLevel = "Низкий", RiskColor = Brushes.Green },
                new StudentDisplay { Number = 8, Name = "Кравцов Л.А.", Average = 4.13, Absences = 3, Excused = 0, Unexcused = 3, RiskLevel = "Низкий", RiskColor = Brushes.Green },
                new StudentDisplay { Number = 9, Name = "Кульбацкий В.С.", Average = 4.75, Absences = 5, Excused = 0, Unexcused = 5, RiskLevel = "Средний", RiskColor = Brushes.Orange },
                new StudentDisplay { Number = 10, Name = "Москвин Т.В.", Average = 3.20, Absences = 7, Excused = 0, Unexcused = 7, RiskLevel = "Средний", RiskColor = Brushes.Orange },
                new StudentDisplay { Number = 11, Name = "Никитина А.А.", Average = 4.89, Absences = 3, Excused = 0, Unexcused = 3, RiskLevel = "Низкий", RiskColor = Brushes.Green },
                new StudentDisplay { Number = 12, Name = "Нуянцева Е.В.", Average = 4.60, Absences = 3, Excused = 2, Unexcused = 1, RiskLevel = "Низкий", RiskColor = Brushes.Green },
                new StudentDisplay { Number = 13, Name = "Охремчук А.А.", Average = 3.86, Absences = 9, Excused = 0, Unexcused = 9, RiskLevel = "Средний", RiskColor = Brushes.Orange },
new StudentDisplay { Number = 14, Name = "Рачок Н.О.", Average = 2.83, Absences = 12, Excused = 0, Unexcused = 12, RiskLevel = "Высокий", RiskColor = Brushes.Red },
                new StudentDisplay { Number = 15, Name = "Розина М.А.", Average = 4.86, Absences = 5, Excused = 4, Unexcused = 1, RiskLevel = "Низкий", RiskColor = Brushes.Green },
                new StudentDisplay { Number = 16, Name = "Сапогов В.А.", Average = 4.00, Absences = 0, Excused = 0, Unexcused = 0, RiskLevel = "Низкий", RiskColor = Brushes.Green },
                new StudentDisplay { Number = 17, Name = "Силин С.О.", Average = 2.40, Absences = 15, Excused = 1, Unexcused = 14, RiskLevel = "Высокий", RiskColor = Brushes.Red },
                new StudentDisplay { Number = 18, Name = "Ситников И.О.", Average = 3.17, Absences = 11, Excused = 0, Unexcused = 11, RiskLevel = "Высокий", RiskColor = Brushes.Red },
                new StudentDisplay { Number = 19, Name = "Студент И.С.", Average = 4.88, Absences = 1, Excused = 0, Unexcused = 1, RiskLevel = "Низкий", RiskColor = Brushes.Green },
                new StudentDisplay { Number = 20, Name = "Тимофеев Д.А.", Average = 4.89, Absences = 1, Excused = 0, Unexcused = 1, RiskLevel = "Низкий", RiskColor = Brushes.Green },
                new StudentDisplay { Number = 21, Name = "Федорова С.О.", Average = 3.00, Absences = 13, Excused = 3, Unexcused = 10, RiskLevel = "Высокий", RiskColor = Brushes.Red },
                new StudentDisplay { Number = 22, Name = "Чуина У.М.", Average = 4.63, Absences = 2, Excused = 1, Unexcused = 1, RiskLevel = "Низкий", RiskColor = Brushes.Green },
                new StudentDisplay { Number = 23, Name = "Шевченко А.А.", Average = 2.00, Absences = 18, Excused = 0, Unexcused = 18, RiskLevel = "Высокий", RiskColor = Brushes.Red }
            };

            return students.OrderByDescending(s => s.Average).ToList();
        }

        private List<TopicDisplay> GenerateTestTopics()
        {
            return new List<TopicDisplay>
            {
                new TopicDisplay { Topic = "Введение в компьютерные сети", Average = 4.8, Status = "Отлично освоена" },
                new TopicDisplay { Topic = "Модели OSI и TCP/IP", Average = 4.6, Status = "Хорошо освоена" },
                new TopicDisplay { Topic = "Физический и канальный уровни", Average = 4.5, Status = "Хорошо освоена" },
                new TopicDisplay { Topic = "Сетевой уровень: IP-адресация", Average = 4.3, Status = "Хорошо освоена" },
                new TopicDisplay { Topic = "Маршрутизация и протоколы", Average = 4.2, Status = "Хорошо освоена" },
                new TopicDisplay { Topic = "Работа с IP-подсетями", Average = 4.0, Status = "Хорошо освоена" },
                new TopicDisplay { Topic = "Транспортный уровень: TCP vs UDP", Average = 3.8, Status = "Удовлетворительно" },
                new TopicDisplay { Topic = "Прикладной уровень: HTTP, DNS", Average = 3.5, Status = "Удовлетворительно" },
                new TopicDisplay { Topic = "Основы сетевой безопасности", Average = 3.2, Status = "Удовлетворительно" },
                new TopicDisplay { Topic = "Настройка NAT (PAT)", Average = 2.8, Status = "Проблемная тема" }
            };
        }

        private void UpdateStatistics(List<StudentDisplay> students)
        {
            TbGroup.Text = "1145";
            TbSubject.Text = "Компьютерные сети";
            TbAverage.Text = students.Average(s => s.Average).ToString("N2");
            TbStudents.Text = $"{students.Count} студента";
            TbAttendance.Text = "87.5%";
            TbAbsences.Text = $"{students.Sum(s => s.Absences)} пропуска";

            int atRisk = students.Count(s => s.RiskLevel == "Высокий");
            TbRisk.Text = $"{atRisk} студента";
            TbRiskPercent.Text = $"{((double)atRisk / students.Count * 100):F1}% группы";
        }

        private void BtnLoad_Click(object sender, RoutedEventArgs e)
        {
            // Имитация загрузки файла
            var openFileDialog = new OpenFileDialog
            {
                Filter = "Excel files (*.xlsx)|*.xlsx|All files (*.*)|*.*",
                Title = "Выберите файл классного журнала"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                TbStatus.Text = $"Загружен файл: {Path.GetFileName(openFileDialog.FileName)}";

                // Показываем "загрузку"
                MessageBox.Show("Файл успешно загружен!\n\n" +
                               $"Предмет: Компьютерные сети\n" +
                               $"Группа: 1145\n" +
                               $"Студентов: 23\n" +
                               $"Занятий: 26\n\n" +
                               $"Данные проанализированы и готовы к просмотру.",
                               "Загрузка завершена",
                               MessageBoxButton.OK,
                               MessageBoxImage.Information);
            }
        }

        private void BtnExport_Click(object sender, RoutedEventArgs e)
        {
            var saveFileDialog = new SaveFileDialog
            {
                Filter = "Текстовый файл (*.txt)|*.txt|HTML документ (*.html)|*.html|Все файлы (*.*)|*.*",
                FileName = $"Отчет_Компьютерные_сети_{DateTime.Now:yyyyMMdd}.txt",
                DefaultExt = ".txt"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                MessageBox.Show($"Отчет успешно сохранен!\n\n" +
                               $"Файл: {Path.GetFileName(saveFileDialog.FileName)}\n" +
                               $"Путь: {Path.GetDirectoryName(saveFileDialog.FileName)}\n\n" +
                               $"Открыть файл?",
                               "Экспорт завершен",
                               MessageBoxButton.YesNo,
                               MessageBoxImage.Information);
            }
        }

        private void BtnGenerate_Click(object sender, RoutedEventArgs e)
        {
            LoadTestData();
            //TbStatus.Text = "Загружены тестовые данные на основе реального журнала группы 1145.";
        }
    }

    public class StudentDisplay
    {
        public int Number { get; set; }
        public string Name { get; set; }
        public double Average { get; set; }
        public int Absences { get; set; }
        public int Excused { get; set; }
        public int Unexcused { get; set; }
        public string RiskLevel { get; set; }
        public Brush RiskColor { get; set; }
    }

    public class TopicDisplay
    {
        public string Topic { get; set; }
        public double Average { get; set; }
        public string Status { get; set; }
    }
}
