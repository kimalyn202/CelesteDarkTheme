namespace Celeste.Mod.DarkTheme;

static class Logging
{
    static string ModName => DarkThemeModule.Instance.Metadata.Name;
    public static void Log(object message) => Logger.Info(ModName, message.ToString());
    public static void Warn(object message) => Logger.Warn(ModName, message.ToString());
    public static void Error(object message) => Logger.Error(ModName, message.ToString());
}