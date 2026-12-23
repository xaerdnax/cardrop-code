using System.Windows;

namespace DashDrop.Localization;

public static class LocalizationManager
{
    private static string _currentLanguage = "pl";

    public static event EventHandler? LanguageChanged;

    public static string CurrentLanguage => _currentLanguage;

    public static void SetLanguage(string language)
    {
        if (language is not ("pl" or "en") || language == _currentLanguage)
        {
            return;
        }

        var uri = new Uri($"/DashDrop;component/Localization/Strings.{language}.xaml", UriKind.Relative);
        var dictionary = (ResourceDictionary)Application.LoadComponent(uri);
        var dictionaries = Application.Current.Resources.MergedDictionaries;
        var previous = dictionaries.FirstOrDefault(item => item.Source?.OriginalString.Contains("Strings.", StringComparison.Ordinal) == true);
        if (previous is null)
        {
            dictionaries.Add(dictionary);
        }
        else
        {
            var index = dictionaries.IndexOf(previous);
            dictionaries[index] = dictionary;
        }

        _currentLanguage = language;
        LanguageChanged?.Invoke(null, EventArgs.Empty);
    }

    public static string GetString(string key, params object[] arguments)
    {
        var value = Application.Current.TryFindResource(key) as string ?? key;
        return arguments.Length == 0 ? value : string.Format(System.Globalization.CultureInfo.CurrentCulture, value, arguments);
    }
}
