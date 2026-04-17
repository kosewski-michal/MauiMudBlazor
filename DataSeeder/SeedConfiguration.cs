namespace DataSeeder;

public class SeedConfiguration
{
    private static readonly DateTime DefaultStartDate = new(DateTime.Today.Year, DateTime.Today.Month, 1);

    /// <summary>sample = curated current month; random = bulk generator.</summary>
    public string Mode { get; set; } = "sample";

    public string DatabasePath { get; set; } = "auto";
    public DateTime StartDate { get; set; } = DefaultStartDate;
    public DateTime EndDate { get; set; } = DefaultStartDate.AddMonths(2).AddDays(-1);
    public int EntriesPerDay { get; set; } = 10;
    public double EventRatio { get; set; } = 0.4;
    public double NoteRatio { get; set; } = 0.3;
    public double TodoRatio { get; set; } = 0.3;
    public bool ClearExisting { get; set; } = false;
    public int MinTags { get; set; } = 0;
    public int MaxTags { get; set; } = 5;

    public bool IsSampleMode =>
        Mode.Equals("sample", StringComparison.OrdinalIgnoreCase)
        || Mode.Equals("month", StringComparison.OrdinalIgnoreCase);

    public void Validate()
    {
        if (IsSampleMode)
            return;

        if (StartDate.Year is < 2020 or > 2100)
            throw new ArgumentException("StartDate year must be between 2020 and 2100");

        if (EndDate.Year is < 2020 or > 2100)
            throw new ArgumentException("EndDate year must be between 2020 and 2100");

        if (EndDate.Date < StartDate.Date)
            throw new ArgumentException("EndDate must be after or equal to StartDate");

        if (EntriesPerDay is < 0 or > 100)
            throw new ArgumentException("EntriesPerDay must be between 0 and 100");

        var totalRatio = EventRatio + NoteRatio + TodoRatio;
        if (Math.Abs(totalRatio - 1.0) > 0.01)
            throw new ArgumentException($"EventRatio + NoteRatio + TodoRatio must equal 1.0 (currently {totalRatio})");

        if (MinTags is < 0 or > 10)
            throw new ArgumentException("MinTags must be between 0 and 10");

        if (MaxTags < MinTags || MaxTags > 10)
            throw new ArgumentException("MaxTags must be between MinTags and 10");
    }
}
