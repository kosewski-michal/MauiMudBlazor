namespace MauiMudBlazor.Features.Summary.Models;

public sealed class SummaryStatisticsModel
{
    public int TotalTodos { get; set; }
    public int CompletedTodos { get; set; }
    public int PendingTodos { get; set; }
    public int OverdueTodoCount { get; set; }
    public int TotalEvents { get; set; }
    public int AllDayEventCount { get; set; }
    public int TimedEventCount { get; set; }
    public int TotalNotes { get; set; }
    public double CompletionRate { get; set; }
    public double AverageEntriesPerDay { get; set; }
    public Dictionary<string, int> TagDistribution { get; set; } = new();
    public Dictionary<string, int> PriorityDistribution { get; set; } = new();
    public Dictionary<string, int> DayOfWeekDistribution { get; set; } = new();
    public Dictionary<string, TimeSpan> EventTimeDistribution { get; set; } = new();
    public List<WeeklyCount> WeeklyCounts { get; set; } = new();
    public List<MonthlyCount> MonthlyCounts { get; set; } = new();
}

public sealed class WeeklyCount
{
    public string WeekLabel { get; set; } = string.Empty;
    public int TodoCount { get; set; }
    public int EventCount { get; set; }
    public int NoteCount { get; set; }
}

public sealed class MonthlyCount
{
    public string MonthLabel { get; set; } = string.Empty;
    public int TodoCount { get; set; }
    public int EventCount { get; set; }
    public int NoteCount { get; set; }
}
