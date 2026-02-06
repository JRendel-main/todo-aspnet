using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TODO.APPLICATION.Dashboard.Models
{
    public class DashboardSummaryModel
    {
        public int TotalTodos { get; set; }
        public int TotalDoneTodos { get; set; }
        public int TotalPendingTodos { get; set; }
        public int TotalHighPriority { get; set; }
        public int TotalImmediatePriority { get; set; }
        public int TotalLowPriority { get; set; }
        public double CompletionPercentage { get; set; }
        public List<TodoItemSummaryModel> RecentTodos { get; set; } = new();
    }
}