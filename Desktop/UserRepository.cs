using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using Entities;

namespace Desktop
{
    public class UserRepository
    {
        private static List<UserModel> users = new List<UserModel>();
        private static List<TaskUser> tasks = new List<TaskUser>();
        public static bool RegisterUser(string login, string email, string password, byte[] image)
        {
            image = image ?? new byte[0];
            if ( users.Any(u => u.Login == login))
            {
                MessageBox.Show($"Пользователь с именем '{login}' уже существует!");
                return false;
            }
            if (users.Any(u => u.Email == email))
            {
                MessageBox.Show($"Пользователь с почтой '{email}' уже существует!");
                return false;
            }
            var newuser = new UserModel(login, email, password, image);
            users.Add(newuser);
            MessageBox.Show("Пользователь добавлен");
            return true;
        }
        public static bool AuthoruzUser(string email, string password)
        {
            var user = users.FirstOrDefault(u => u.Email == email && u.Password == password);
            if (user == null)
            {
                MessageBox.Show("Пользователь не найден");
                return false;
            }
            else
            {
                MessageBox.Show("Пользователь авторизован"); 
                return true;
            }
        }
        public static bool CreateTaskUser(UserModel user, string name, string category, string description,DateOnly date, TimeOnly time)
        {
            try
            {
                var newtask = new TaskUser(name, category, description, date, time);
                user.Tasks.Add(newtask); // Добавляем задачу в список пользователя

                // Для проверки - выводим количество задач
                Console.WriteLine($"Количество задач у пользователя {user.Login}: {user.Tasks.Count}");
                MessageBox.Show($"Задача добавлена! Всего задач у {user.Login}: {user.Tasks.Count}");

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при создании задачи: {ex.Message}");
                MessageBox.Show($"Ошибка при создании задачи: {ex.Message}");
                return false;
            }
        }
        // Метод для поиска пользователя по email
        public static UserModel GetUserByEmail(string email)
        {
            return users.FirstOrDefault(u => u.Email == email);
        }
        public static UserModel GetUserByLogin(string login)
        {
            return users.FirstOrDefault(u => u.Login == login);
        }
    }
}
