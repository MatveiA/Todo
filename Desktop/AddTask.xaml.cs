using Entities;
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
    /// Логика взаимодействия для AddTask.xaml
    /// </summary>
    public partial class AddTask : Window
    {
        private UserModel currentUser;
        public AddTask(UserModel user)
        {
            InitializeComponent();
            currentUser = user;
        }
    private void Create_Click(object sender, RoutedEventArgs e)
        {
            DateTime selectdate = Date.SelectedDate.Value;
            DateOnly dateOnly = DateOnly.FromDateTime(selectdate);
            if (!TimeOnlyPicker.Value.HasValue)
            {
                MessageBox.Show("Выберите время!");
                return;
            }
            DateTime? selecttime = TimeOnlyPicker.Value;
            if (selecttime.HasValue)
            {
                TimeOnly timeOnly = TimeOnly.FromDateTime(selecttime.Value);

                bool newtaskuser = UserRepository.CreateTaskUser(currentUser, Name.Text, Category.Text, Description.Text, dateOnly, timeOnly);
                if (newtaskuser)
                {
                    Main main = new Main(currentUser);
                    main.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Ошибко");
                }
            }
        }
    }
}
