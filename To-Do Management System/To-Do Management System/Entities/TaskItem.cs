using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace To_Do_Management_System.Entities
{
    public class TaskItem
    {
        public string Id { get; }
        public string Pending { get; set; }
        public string Title { get; set; }
        public string Desc { get; set; }
        public string Priority { get; set; }
        public string Deadline { get; set; }

        public TaskItem(string id, string pending, string title, string desc, string priority, string deadline)
        {
            Id = id;
            Pending = pending;
            Title = title;
            Desc = desc;
            Priority = priority;
            Deadline = deadline;
        }
    }
}