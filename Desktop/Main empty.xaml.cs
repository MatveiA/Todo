using Entities;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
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
    /// Логика взаимодействия для Main_empty.xaml
    /// </summary>
    public partial class Main_empty : Window
    {
        private UserModel currentUser;
        public Main_empty(UserModel user = null)
        {
            InitializeComponent();
            currentUser = user;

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
        }

        private void Foto_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                ShowImageOptionsDialog();
            }
        }
        private void ShowImageOptionsDialog()
        {
            // Создаем кастомный MessageBox
            var result = MessageBox.Show(
                "Да - изменить фото, Нет - выйти из системы",
                "Настройки фото",
                MessageBoxButton.YesNoCancel);

            switch (result)
            {
                case MessageBoxResult.Yes:
                    // Выбор новой картинки
                    SelectNewImage();
                    break;
                case MessageBoxResult.No:
                    MainWindow main = new MainWindow();
                    main.Show();
                    this.Hide();
                    break;
                case MessageBoxResult.Cancel:
                    // Ничего не делать
                    break;
            }
        }

        private void SelectNewImage()
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Image files (*.jpg; *.jpeg; *.png; *.bmp)|*.jpg; *.jpeg; *.png; *.bmp|All files (*.*)|*.*",
                Title = "Select an image file"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    // Загружаем новое изображение и конвертируем в byte[]
                    byte[] imageBytes = File.ReadAllBytes(openFileDialog.FileName);
                    // Загружаем новое изображение
                    Foto.Source = new BitmapImage(new Uri(openFileDialog.FileName));
                    if (currentUser != null)
                    {
                        currentUser.Image = imageBytes;
                        MessageBox.Show("Фото успешно обновлено!", "Успех",
                                      MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        MessageBox.Show("Фото загружено, но пользователь не авторизован", "Внимание",
                                      MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при загрузке фото: {ex.Message}", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void AddTask_Click(object sender, RoutedEventArgs e)
        {
            MainWindow main = new MainWindow();
            main.Show();
            this.Close();
        }
    }
}
