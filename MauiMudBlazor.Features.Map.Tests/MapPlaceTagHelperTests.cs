using System.Text.Json;
using MauiMudBlazor.Features.Map.Helpers;

namespace MauiMudBlazor.Features.Map.Tests;

public sealed class MapPlaceTagHelperTests
{
    [Fact]
    public void BuildTagsFromImportItem_UsesExplicitTagiArray()
    {
        using var doc = JsonDocument.Parse("""
            {
              "tagi": ["priorytet:warto", "parkowanie:darmowe"],
              "priorytet": "trzeba"
            }
            """);

        var tags = MapPlaceTagHelper.BuildTagsFromImportItem(doc.RootElement);

        Assert.Equal(2, tags.Count);
        Assert.Contains("priorytet:warto", tags);
        Assert.Contains("parkowanie:darmowe", tags);
        Assert.DoesNotContain("priorytet:trzeba", tags);
    }

    [Fact]
    public void BuildTagsFromImportItem_FallsBackToLegacyFields()
    {
        using var doc = JsonDocument.Parse("""
            {
              "priorytet": "warto",
              "zatloczenie": "niskie",
              "parkowanie": "darmowe",
              "autobus": { "dostepny": true, "przesiadki": 1 },
              "piesza_wycieczka": { "mozliwa": true, "autobus_i_pieszo": true }
            }
            """);

        var tags = MapPlaceTagHelper.BuildTagsFromImportItem(doc.RootElement);

        Assert.Contains("priorytet:warto", tags);
        Assert.Contains("zatloczenie:niskie", tags);
        Assert.Contains("parkowanie:darmowe", tags);
        Assert.Contains("autobus", tags);
        Assert.Contains("autobus:1-przesiadka", tags);
        Assert.Contains("piesza", tags);
        Assert.Contains("autobus-i-pieszo", tags);
    }

    [Fact]
    public void GetMainTagSlugFromImportItem_PrefersTagGlowny()
    {
        using var doc = JsonDocument.Parse("""
            { "tag_glowny": "plaza", "kategoria": "miasto" }
            """);

        Assert.Equal("plaza", MapPlaceTagHelper.GetMainTagSlugFromImportItem(doc.RootElement));
    }

    [Fact]
    public void ParseAndSerializeTags_RoundTrips()
    {
        var tags = new List<string> { "priorytet:warto", "piesza" };
        var json = MapPlaceTagHelper.SerializeTags(tags);
        var parsed = MapPlaceTagHelper.ParseTagsJson(json);

        Assert.Equal(tags, parsed);
    }

    [Fact]
    public void GetPriorityRankFromTags_UsesPrioritySlug()
    {
        var tags = new List<string> { MapPlaceTagHelper.PriorityPrefix + "trzeba" };

        Assert.Equal(3, MapPlaceTagHelper.GetPriorityRankFromTags(tags));
    }

    [Fact]
    public void HasFreeParking_DetectsParkingTag()
    {
        var tags = new List<string> { MapPlaceTagHelper.ParkingPrefix + "darmowe" };

        Assert.True(MapPlaceTagHelper.HasFreeParking(tags));
    }

    [Fact]
    public void SetPriorityTag_ReplacesExistingPriority()
    {
        var tags = new List<string> { MapPlaceTagHelper.PriorityPrefix + "opcjonalnie" };
        var updated = MapPlaceTagHelper.SetPriorityTag(tags, "trzeba");

        Assert.Single(updated);
        Assert.Equal(MapPlaceTagHelper.PriorityPrefix + "trzeba", updated[0]);
    }

    [Fact]
    public void ApplyOptionalTagSlugs_KeepsKnownTagsOnly()
    {
        var selected = new[] { "priorytet:warto", "samochod", "unknown" };

        var tags = MapPlaceTagHelper.ApplyOptionalTagSlugs(selected);

        Assert.Equal(2, tags.Count);
        Assert.Contains("priorytet:warto", tags);
        Assert.Contains("samochod", tags);
        Assert.DoesNotContain("unknown", tags);
    }

    [Fact]
    public void GetOptionalTagSlugs_FiltersUnknownTags()
    {
        var tags = new List<string> { "priorytet:warto", "custom", "piesza" };

        var slugs = MapPlaceTagHelper.GetOptionalTagSlugs(tags);

        Assert.Equal(2, slugs.Count);
        Assert.Contains("priorytet:warto", slugs);
        Assert.Contains("piesza", slugs);
    }
}
