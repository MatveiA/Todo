using Microsoft.Win32;
using System;
using System.Collections.Generic;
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
        public Main_empty()
        {
            InitializeComponent();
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
                MessageBoxButton.YesNoCancel,
                MessageBoxImage.Question);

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
                    // Загружаем новое изображение
                    Foto.Source = new BitmapImage(new Uri(openFileDialog.FileName));
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при загрузке фото: {ex.Message}", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}
