using Android.Content;
using LunarHome.Core.Interfaces;

namespace LunarHome.Platforms.Android;

/// <summary>
/// ISettingsStore on Android SharedPreferences. The app and the home-screen widget read the same file,
/// which is how widget configuration stays in sync with the app.
/// </summary>
public sealed class AndroidSettingsStore : ISettingsStore
{
    public const string FileName = "lunarhome_settings";
    private readonly ISharedPreferences _prefs;

    public AndroidSettingsStore(Context context)
        => _prefs = context.GetSharedPreferences(FileName, FileCreationMode.Private)!;

    public string? Get(string key) => _prefs.GetString(key, null);

    public void Set(string key, string value)
    {
        using var edit = _prefs.Edit()!;
        edit.PutString(key, value);
        edit.Apply();
    }
}
