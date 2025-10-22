using Entities;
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
    /// Логика взаимодействия для Registration.xaml
    /// </summary>
    public partial class Registration : Window
    {
        public Registration()
        {
            InitializeComponent();
        }
        private void EmailValidation(object sender, RoutedEventArgs e)
        {
            TextBox txt = (TextBox)sender;
            if (!Validation.ValidateEmail(txt.Text))
            {
                Validation.ShowError(txt, "Неверный формат email");
            }
        }

        private void PasswordValidation(object sender, RoutedEventArgs e)
        {
            TextBox txt = (TextBox)sender;
            if (!Validation.ValidatePassword(txt.Text))
            {
                Validation.ShowError(txt, "Пароль должен быть не менее 6 символов");
            }
        }

        private void NameValidation(object sender, RoutedEventArgs e)
        {
            TextBox txt = (TextBox)sender;
            if (!Validation.ValidateName(txt.Text))
            {
                Validation.ShowError(txt, "Имя должно быть не менее 3 символов");
            }
        }
        private void povpassword_LostFocus_1(object sender, RoutedEventArgs e)
        {
            string newPassword1 = password.Text;
            string newPassword2 = povpassword.Text;
            string errormaes = "Пароли не совпадают";
            if (!newPassword2.Equals(newPassword1))
            {
                povpassword.Text = errormaes;
            }
        }
        private byte[] selectedImage = new byte[0];
        private void registration_Click(object sender, RoutedEventArgs e)
        {
            if (name.Text == "Имя должно быть не менее 3 символов" || email.Text == "Неверный формат email" || povpassword.Text == "Пароли не совпадают" || password.Text == "Пароль должен быть не менее 6 символов")
            {
                MessageBox.Show("Неверный формат имя, пароля или email");
            }
            else
            {
                bool isregistr = UserRepository.RegisterUser(name.Text, email.Text, password.Text, selectedImage);
                if (isregistr)
                {
                    UserModel newUser = UserRepository.GetUserByEmail(email.Text);
                    Main_empty main = new Main_empty(newUser);
                    main.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Ошибко");
                }
            }
        }

        private void back_Click(object sender, RoutedEventArgs e)
        {
            MainWindow main = new MainWindow();
            main.Show();
            this.Hide();
        }
    }
}
