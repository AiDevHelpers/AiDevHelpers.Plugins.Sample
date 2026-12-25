using System.Globalization;
using System.Resources;

namespace Notes.Core;

internal static class Strings
{
    private static readonly ResourceManager Manager = new("Notes.Core.Resources.Strings", typeof(Strings).Assembly);

    public static string Get(string name) => Manager.GetString(name, CultureInfo.CurrentUICulture) ?? name;
}
