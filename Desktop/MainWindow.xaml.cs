using Entities;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Desktop
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        
        public MainWindow()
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

        private void entrance_Click(object sender, RoutedEventArgs e)
        {
            if (email.Text == "Неверный формат email" || password.Text == "Пароль должен быть не менее 6 символов")
            {
                MessageBox.Show("Неверный формат пароля или email");
            }
            else
            {
                bool isAuth = UserRepository.AuthoruzUser(email.Text, password.Text);
                if (isAuth)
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
        private void registration_Click(object sender, RoutedEventArgs e)
        {
            Registration reg = new Registration();
            reg.Show();
            this.Hide();
        }
    }
}