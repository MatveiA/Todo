using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class TaskUser
    {
        public string Name {get; set;}
        public string Category { get; set;}
        public string Description {get; set;}
        public DateOnly Date {get; set;}
        public TimeOnly Time {get; set;}
        public TaskUser(string name, string category, string description, DateOnly date, TimeOnly time)
        {
            Name = name;
            Category = category;
            Description = description;
            Date = date;
            Time = time;
        }
    }
}
