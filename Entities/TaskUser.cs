using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//1
namespace Entities
{
    public class TaskUser
    {
        public string Name {get; set;}
        public string Category { get; set;}
        public string Description {get; set;}
        public DateOnly Date {get; set;}
        public TimeOnly Time {get; set;}
        public bool IsCompleted { get; set; } // Новое свойство для готовности
        // Свойства для удобного отображения
        public string DisplayDate => Date.ToString("dd.MM.yyyy");
        public string DisplayTime => Time.ToString("HH:mm");
        public string DisplayDateTime => $"{DisplayDate} {DisplayTime}";

        public TaskUser(string name, string category, string description, DateOnly date, TimeOnly time)
        {
            Name = name;
            Category = category;
            Description = description;
            Date = date;
            Time = time;
            IsCompleted = false; // По умолчанию задача не выполнена
        }
    }
}
