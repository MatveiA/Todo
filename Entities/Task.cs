using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class Task
    {
        public string Name {get; set;}
        public string Category { get; set;}
        public string Description {get; set;}
        public DateTime Date {get; set;}
        public DateTime Time {get; set;}
        public Task(string name, string category, string description, DateTime date, DateTime time)
        {
            Name = name;
            Category = category;
            Description = description;
            Date = date;
            Time = time;
        }
    }
}
