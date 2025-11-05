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
            var selectedTask = TasksListBox.SelectedItem as TaskUser;
            if (selectedTask != null)
            {
                // Напрямую обновляем элементы правой панели
                heading.Content = selectedTask.Name;
                text.Content = selectedTask.Description;
                TimeLabel.Content = selectedTask.Time;
                DateLabel.Content = selectedTask.Date; 
            }
        }
    }
}
