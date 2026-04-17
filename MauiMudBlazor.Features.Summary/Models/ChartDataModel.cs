using MauiMudBlazor.Shared.Common;

namespace MauiMudBlazor.Features.Summary.Models;

public static class ChartDataModel
{
    public static double[] AsChartDataSet(this int[] values)
    {
        return values.Select(v => (double)v).ToArray();
    }

    public static double[] AsChartDataSet(this List<int> values)
    {
        return values.Select(v => (double)v).ToArray();
    }

    public static List<double[]> ConvertToChartSeries(List<WeeklyCount> weeklyCounts)
    {
        return new List<double[]>
        {
            weeklyCounts.Select(w => (double)w.TodoCount).ToArray(),
            weeklyCounts.Select(w => (double)w.EventCount).ToArray(),
            weeklyCounts.Select(w => (double)w.NoteCount).ToArray()
        };
    }

    public static List<double[]> ConvertToChartSeries(List<MonthlyCount> monthlyCounts)
    {
        return new List<double[]>
        {
            monthlyCounts.Select(m => (double)m.TodoCount).ToArray(),
            monthlyCounts.Select(m => (double)m.EventCount).ToArray(),
            monthlyCounts.Select(m => (double)m.NoteCount).ToArray()
        };
    }

    public static (double[] data, string[] labels) ConvertTagDistributionToChart(Dictionary<string, int> tagDistribution, int maxItems = 10)
    {
        var sortedTags = tagDistribution
            .OrderByDescending(kvp => kvp.Value)
            .Take(maxItems)
            .ToList();

        var labels = sortedTags.Select(kvp => kvp.Key).ToArray();
        var data = sortedTags.Select(kvp => (double)kvp.Value).ToArray();

        return (data, labels);
    }

    public static (double[] data, string[] labels, string[] colors) ConvertPriorityDistributionToChart(Dictionary<string, int> priorityDistribution)
    {
        var order = new[] { "Low", "Medium", "High" };
        var colors = new[] { "#4CAF50", "#FFC107", "#F44336" };
        var labels = new List<string>();
        var data = new List<double>();
        var colorList = new List<string>();

        for (var i = 0; i < order.Length; i++)
        {
            if (priorityDistribution.TryGetValue(order[i], out var count) && count > 0)
            {
                labels.Add(order[i]);
                data.Add(count);
                colorList.Add(colors[i]);
            }
        }

        return (data.ToArray(), labels.ToArray(), colorList.ToArray());
    }

    public static (double[] todoData, double[] eventData, double[] noteData, string[] labels) ConvertDayOfWeekDistributionToChart(Dictionary<string, int> dayOfWeekDistribution)
    {
        var days = new[]
        {
            AppLabels.Culture.DateTimeFormat.GetAbbreviatedDayName(DayOfWeek.Monday),
            AppLabels.Culture.DateTimeFormat.GetAbbreviatedDayName(DayOfWeek.Tuesday),
            AppLabels.Culture.DateTimeFormat.GetAbbreviatedDayName(DayOfWeek.Wednesday),
            AppLabels.Culture.DateTimeFormat.GetAbbreviatedDayName(DayOfWeek.Thursday),
            AppLabels.Culture.DateTimeFormat.GetAbbreviatedDayName(DayOfWeek.Friday),
            AppLabels.Culture.DateTimeFormat.GetAbbreviatedDayName(DayOfWeek.Saturday),
            AppLabels.Culture.DateTimeFormat.GetAbbreviatedDayName(DayOfWeek.Sunday)
        };
        var todoData = new double[7];
        var eventData = new double[7];
        var noteData = new double[7];

        for (var i = 0; i < days.Length; i++)
        {
            var key = $"todo_{days[i]}";
            if (dayOfWeekDistribution.TryGetValue(key, out var count))
                todoData[i] = count;

            key = $"event_{days[i]}";
            if (dayOfWeekDistribution.TryGetValue(key, out count))
                eventData[i] = count;

            key = $"note_{days[i]}";
            if (dayOfWeekDistribution.TryGetValue(key, out count))
                noteData[i] = count;
        }

        return (todoData, eventData, noteData, days);
    }
}
