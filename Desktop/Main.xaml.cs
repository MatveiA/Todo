using Entities;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
            TasksListBox.ItemsSource = tasksCollection;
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
            }
        }

        private void True_Click(object sender, RoutedEventArgs e)
        {
            if (selectedTask != null)
            {
                // Помечаем задачу как выполненную
                selectedTask.IsCompleted = true;
                // Обновляем ListBox
                TasksListBox.Items.Refresh();

                // Можно также обновить данные в currentUser
                if (currentUser?.Tasks != null)
                {
                    var taskInUser = currentUser.Tasks.FirstOrDefault(t => t == selectedTask);
                    if (taskInUser != null)
                    {
                        taskInUser.IsCompleted = true;
                    }
                }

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
    }
}
