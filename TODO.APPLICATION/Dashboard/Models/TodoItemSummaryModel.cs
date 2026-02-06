using System;

namespace TODO.APPLICATION.Dashboard.Models
{
    public class TodoItemSummaryModel
    {
        public string Title { get; set; } = string.Empty;
        public bool IsDone { get; set; }
        public int PriorityLevel { get; set; }
    }
}
