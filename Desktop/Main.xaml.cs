using Entities;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Desktop
{
    /// <summary>
    /// Логика взаимодействия для Main.xaml
    /// </summary>
    public partial class Main : Window
    {
        private UserModel currentUser;
        private ObservableCollection<TaskUser> tasksCollection;
        private TaskUser selectedTask;
        private ICollectionView tasksView;
        private string currentView = "Задачи";
        private string currentFilter = "Все";
        public Main(UserModel user = null)
        {
            InitializeComponent();
            currentUser = user;
            var task = currentUser.Tasks;
            Name.Content = currentUser.Login;
            // Загружаем текущее фото пользователя если есть
            if (currentUser?.Image != null && currentUser.Image.Length > 0)
            {
                try
                {
                    if (currentUser?.Image != null && currentUser.Image.Length > 0)
                    {
                        using (var stream = new MemoryStream(currentUser.Image))
                        {
                            var bitmapImage = new BitmapImage();
                            bitmapImage.BeginInit();
                            bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
                            bitmapImage.StreamSource = stream;
                            bitmapImage.EndInit();
                            Foto.Source = bitmapImage;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при загрузке фото пользователя: {ex.Message}", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            // Преобразуем List в ObservableCollection для автоматического обновления
            tasksCollection = new ObservableCollection<TaskUser>(currentUser?.Tasks ?? new List<TaskUser>());
            tasksView = CollectionViewSource.GetDefaultView(tasksCollection);
            TasksListBox.ItemsSource = tasksView;
            UpdateViewFilter();
        }
        // Метод для обновления фильтра в зависимости от текущего вида
        private void UpdateViewFilter()
        {
            tasksView.Filter = item =>
            {
                var task = item as TaskUser;
                if (task == null) return false;

                // Фильтр по статусу задачи
                bool statusFilter = currentView == "Задачи" ? !task.IsCompleted : task.IsCompleted;

                // Если есть активный фильтр по категории, применяем его
                if (!string.IsNullOrEmpty(currentFilter) && currentFilter != "Все")
                {
                    return statusFilter && task.Category == currentFilter;
                }

                return statusFilter;
            };

            // Сбрасываем выделение
            TasksListBox.SelectedItem = null;
            heading.Content = "Заголовок";
            text.Text = "";
            TimeLabel.Content = "";
            DateLabel.Content = "";
            selectedTask = null;

            // Обновляем визуальное состояние
            // Сбрасываем стили
            Task.FontWeight = FontWeights.Normal;
            History.FontWeight = FontWeights.Normal;
            Task.Foreground = Brushes.Black;
            History.Foreground = Brushes.Black;

            // Устанавливаем стили для активного вида
            if (currentView == "Задачи")
            {
                Task.FontWeight = FontWeights.Bold;
                Task.Foreground = Brushes.Blue;
            }
            else
            {
                History.FontWeight = FontWeights.Bold;
                History.Foreground = Brushes.Blue;
            }
        }
        // Метод для фильтрации задач по категории
        private void FilterTasksByCategory(string category)
        {
            currentFilter = category;
            UpdateViewFilter();

            // Обновляем визуальное выделение активного фильтра
            UpdateFilterVisualState(category);
        }
        // Метод для обновления визуального состояния фильтров
        private void UpdateFilterVisualState(string activeCategory)
        {
            // Сбрасываем все стили
            Home.FontWeight = FontWeights.Normal;
            Job.FontWeight = FontWeights.Normal;
            Study.FontWeight = FontWeights.Normal;
            Rest.FontWeight = FontWeights.Normal;

            // Устанавливаем жирный шрифт для активной категории
            switch (activeCategory)
            {
                case "Дом":
                    Home.FontWeight = FontWeights.Bold;
                    break;
                case "Работа":
                    Job.FontWeight = FontWeights.Bold;
                    break;
                case "Учеба":
                    Study.FontWeight = FontWeights.Bold;
                    break;
                case "Отдых":
                    Rest.FontWeight = FontWeights.Bold;
                    break;
                case "Все":
                default:
                    // Все обычные, если выбраны все задачи или сброс фильтра
                    break;
            }
        }
        private void AddTask_Click(object sender, RoutedEventArgs e)
        {
            AddTask at = new AddTask(currentUser);
            at.Show();
            this.Close();
        }

        private void TasksListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            selectedTask = TasksListBox.SelectedItem as TaskUser;
            if (selectedTask != null)
            {
                // Напрямую обновляем элементы правой панели
                heading.Content = selectedTask.Name;
                text.Text = selectedTask.Description;
                TimeLabel.Content = selectedTask.Time.ToString("HH:mm");
                var russianCulture = new System.Globalization.CultureInfo("ru-RU");
                DateLabel.Content = selectedTask.Date.ToString("dd MMMM yyyy", russianCulture);
                // Обновляем видимость кнопок в зависимости от статуса задачи
                UpdateButtonsVisibility();
            }
        }

        private void True_Click(object sender, RoutedEventArgs e)
        {
            if (selectedTask != null)
            {
                selectedTask.IsCompleted = true;

                // Обновляем коллекцию пользователя
                if (currentUser?.Tasks != null)
                {
                    var taskInUser = currentUser.Tasks.FirstOrDefault(t => t == selectedTask);
                    if (taskInUser != null)
                    {
                        taskInUser.IsCompleted = true;
                    }
                }

                // Если мы в режиме "Задачи", задача должна исчезнуть из списка
                // Если в режиме "История" - обновиться
                UpdateViewFilter();

                // Очищаем выделение, так как задача могла исчезнуть из списка
                TasksListBox.SelectedItem = null;
                heading.Content = "Заголовок";
                text.Text = "";
                TimeLabel.Content = "";
                DateLabel.Content = "";
                selectedTask = null;

                MessageBox.Show("Задача выполнена!", "Успех",
                              MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Выберите задачу для отметки как выполненной", "Внимание",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (selectedTask != null)
            {
                var result = MessageBox.Show("Вы уверены, что хотите удалить эту задачу?", "Подтверждение удаления",
                                           MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    // Удаляем задачу из коллекции
                    tasksCollection.Remove(selectedTask);

                    // Удаляем задачу из пользователя
                    if (currentUser?.Tasks != null)
                    {
                        currentUser.Tasks.Remove(selectedTask);
                    }

                    // Очищаем правую панель
                    heading.Content = "Заголовок";
                    text.Text = "";
                    TimeLabel.Content = "";
                    DateLabel.Content = "";
                    selectedTask = null;

                    MessageBox.Show("Задача удалена!", "Успех",
                                  MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            else
            {
                MessageBox.Show("Выберите задачу для удаления", "Внимание",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        private void UpdateButtonsVisibility()
        {
            if (selectedTask != null)
            {
                // В режиме "Задачи" показываем кнопку "Готово", в режиме "История" - скрываем
                if (selectedTask.IsCompleted || currentView == "История")
                {
                    True.Visibility = Visibility.Collapsed;
                    Delete.Visibility = Visibility.Collapsed;
                }
                else
                {
                    True.Visibility = Visibility.Visible;
                    Delete.Visibility = Visibility.Visible;
                }
            }
        }

        private void Home_MouseDown(object sender, MouseButtonEventArgs e)
        {
            FilterTasksByCategory("Дом");
        }

        private void Job_MouseDown(object sender, MouseButtonEventArgs e)
        {
            FilterTasksByCategory("Работа");
        }

        private void Study_MouseDown(object sender, MouseButtonEventArgs e)
        {
            FilterTasksByCategory("Учеба");
        }

        private void Rest_MouseDown(object sender, MouseButtonEventArgs e)
        {
            FilterTasksByCategory("Отдых");
        }

        private void Task_MouseDown(object sender, MouseButtonEventArgs e)
        {
            currentView = "Задачи";
            UpdateViewFilter();
        }

        private void History_MouseDown(object sender, MouseButtonEventArgs e)
        {
            currentView = "История";
            UpdateViewFilter();
        }
    }
}
