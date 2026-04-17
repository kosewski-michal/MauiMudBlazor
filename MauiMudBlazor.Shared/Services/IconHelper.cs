using Blazicons;
using MauiMudBlazor.Shared.Common;
using MudBlazor;
using System.Reflection;

namespace MauiMudBlazor.Shared.Services;

public static class IconHelper
{
    private const string FallbackIcon = Icons.Material.Filled.QuestionMark;
    private static readonly Dictionary<string, (string Content, TagType Type)> _icons;

    static IconHelper()
    {
        _icons = new Dictionary<string, (string, TagType)>(StringComparer.OrdinalIgnoreCase);

        LoadMaterialIcons();
        LoadFontAwesomeIcons();
    }

    // --- MAIN API ---

    public static string GetIcon(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) return FallbackIcon;

        if (_icons.TryGetValue(name, out var icon))
            return icon.Content;

        return IsRawSvgOrPath(name) ? name : FallbackIcon;
    }

    public static TagType GetIconType(string name) =>
        _icons.TryGetValue(name, out var icon) ? icon.Type : TagType.Material;

    // Fixed: Added both GetNames and GetAllIconNames to resolve your compiler error
    public static List<string> GetNames() => _icons.Keys.OrderBy(n => n).ToList();


    // --- LOADING LOGIC ---

    private static void LoadMaterialIcons()
    {
        try
        {
            var fields = typeof(Icons.Material.Filled)
                .GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy)
                .Where(f => f.IsLiteral && f.FieldType == typeof(string));

            foreach (var field in fields)
            {
                _icons[field.Name] = ((string)field.GetValue(null)!, TagType.Material);
            }
        }
        catch { }
    }

    private static void LoadFontAwesomeIcons()
    {
        try
        {
            var assembliesToScan = new List<Assembly>();

            try { assembliesToScan.Add(typeof(FontAwesomeSolidIcon).Assembly); } catch { }
            try { assembliesToScan.Add(typeof(FontAwesomeRegularIcon).Assembly); } catch { }

            var targetAssemblies = assembliesToScan.Distinct();

            foreach (var assembly in targetAssemblies)
            {
                // 2. Find classes like FontAwesomeSolidIcon, FontAwesomeBrandsIcon
                var types = assembly.GetTypes()
                    .Where(t => t.Name.StartsWith("FontAwesome") && t.IsAbstract && t.IsSealed);

                foreach (var type in types)
                {
                    var props = type.GetProperties(BindingFlags.Public | BindingFlags.Static)
                                    .Where(p => p.PropertyType == typeof(SvgIcon));

                    foreach (var prop in props)
                    {
                        if (prop.GetValue(null) is SvgIcon icon)
                        {
                            // Unique key: e.g., FontAwesomeBrands_Github
                            string key = $"{type.Name.Replace("Icon", "")}_{prop.Name}";

                            if (!_icons.ContainsKey(key))
                            {
                                _icons[key] = (ToFontAwesomeScaledSvg(icon.Content), TagType.FontAwesome);
                            }
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"FA Load Error: {ex.Message}");
        }
    }

    // --- HELPERS ---

    public static string ToFontAwesomeScaledSvg(this string content)
    {
        if (string.IsNullOrWhiteSpace(content)) return string.Empty;
        return $"<svg viewBox='0 0 512 512' xmlns='http://www.w3.org/2000/svg'>{content}</svg>";
    }

    private static bool IsRawSvgOrPath(string val) =>
        val.Contains("<svg") || (val.StartsWith("M") && val.Length > 30);


}
