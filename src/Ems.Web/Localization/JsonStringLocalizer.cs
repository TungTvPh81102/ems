using System.Collections.Concurrent;
using System.Globalization;
using System.Text.Json;
using Microsoft.Extensions.Localization;

namespace Ems.Web.Localization;

/// <summary>
/// Lightweight JSON-file-backed localizer. Translations live in Resources/{culture}.json.
/// Falls back to the parent culture, then to the key itself, so missing translations are
/// visible but never crash. Chosen over .resx for readability and easy multi-language editing.
/// </summary>
public class JsonStringLocalizer : IStringLocalizer
{
    private readonly JsonLocalizationStore _store;

    public JsonStringLocalizer(JsonLocalizationStore store) => _store = store;

    public LocalizedString this[string name]
    {
        get
        {
            var value = _store.Get(CultureInfo.CurrentUICulture, name);
            return new LocalizedString(name, value ?? name, resourceNotFound: value is null);
        }
    }

    public LocalizedString this[string name, params object[] arguments]
    {
        get
        {
            var format = _store.Get(CultureInfo.CurrentUICulture, name) ?? name;
            var value = string.Format(format, arguments);
            return new LocalizedString(name, value, resourceNotFound: false);
        }
    }

    public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures) =>
        _store.GetAll(CultureInfo.CurrentUICulture)
            .Select(kv => new LocalizedString(kv.Key, kv.Value, false));
}

public class JsonStringLocalizerFactory : IStringLocalizerFactory
{
    private readonly JsonLocalizationStore _store;
    public JsonStringLocalizerFactory(JsonLocalizationStore store) => _store = store;
    public IStringLocalizer Create(Type resourceSource) => new JsonStringLocalizer(_store);
    public IStringLocalizer Create(string baseName, string location) => new JsonStringLocalizer(_store);
}

/// <summary>Loads and caches translation dictionaries from the Resources folder.</summary>
public class JsonLocalizationStore
{
    private readonly string _resourcesPath;
    private readonly ConcurrentDictionary<string, Dictionary<string, string>> _cache = new();

    public JsonLocalizationStore(string resourcesPath) => _resourcesPath = resourcesPath;

    public string? Get(CultureInfo culture, string key)
    {
        var current = culture;
        while (current is not null && !string.IsNullOrEmpty(current.Name))
        {
            if (Load(current.Name).TryGetValue(key, out var value)) return value;
            current = current.Parent;
        }
        return null;
    }

    public IReadOnlyDictionary<string, string> GetAll(CultureInfo culture) => Load(culture.TwoLetterISOLanguageName);

    private Dictionary<string, string> Load(string cultureName) =>
        _cache.GetOrAdd(cultureName, name =>
        {
            var file = Path.Combine(_resourcesPath, $"{name}.json");
            if (!File.Exists(file)) return new Dictionary<string, string>();
            var json = File.ReadAllText(file);
            return JsonSerializer.Deserialize<Dictionary<string, string>>(json) ?? new Dictionary<string, string>();
        });
}
