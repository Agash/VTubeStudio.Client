// Writes the error ids, hotkey actions and visual effects from the files VTube Studio publishes for plugins.
//
//   dotnet run eng/generate.cs                writes the code
//   dotnet run eng/generate.cs -- --check     fails when the code is not what the files give
//   dotnet run eng/generate.cs -- --update    fetches the newest files first
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;

const string Source = "https://raw.githubusercontent.com/DenchiSoft/VTubeStudio/master/Files/";
string root = Path.GetFullPath(Path.Combine(Names.Folder(), ".."));
string specs = Path.Combine(root, "eng", "vtubestudio");
string library = Path.Combine(root, "src", "VTubeStudio.Client");

if (args.Contains("--update"))
{
    using HttpClient http = new();
    foreach (string file in Directory.EnumerateFiles(specs, "*.cs"))
    {
        await File.WriteAllBytesAsync(
            file,
            await http.GetByteArrayAsync(new Uri(Source + Path.GetFileName(file)))
        );
    }
}

Dictionary<string, string> output = new()
{
    ["VTubeStudioErrorId.g.cs"] = ErrorIds(),
    [Path.Combine("Messages", "HotkeyAction.g.cs")] = HotkeyActions(),
};
AddEffects();

string[] stale =
[
    .. Directory
        .EnumerateFiles(library, "*.g.cs", SearchOption.AllDirectories)
        .Select(file => Path.GetRelativePath(library, file))
        .Where(file => !Regex.IsMatch(file, @"^(bin|obj)[\\/]") && !output.ContainsKey(file)),
];
string[] changed =
[
    .. output
        .Where(file =>
            !File.Exists(Path.Combine(library, file.Key))
            || File.ReadAllText(Path.Combine(library, file.Key)).ReplaceLineEndings("\n")
                != file.Value
        )
        .Select(file => file.Key),
];
if (args.Contains("--check"))
{
    foreach (string file in stale.Concat(changed))
    {
        Console.Error.WriteLine($"{file} is not up to date. Run: dotnet run eng/generate.cs");
    }

    return stale.Length + changed.Length == 0 ? 0 : 1;
}

foreach (string file in stale)
{
    File.Delete(Path.Combine(library, file));
}

foreach (string file in changed)
{
    File.WriteAllText(Path.Combine(library, file), output[file]);
}

Console.WriteLine($"{output.Count} files, {changed.Length} changed, {stale.Length} removed.");
return 0;

string ErrorIds()
{
    StringBuilder code = Start(
        "VTubeStudio.Client",
        "Why VTube Studio refused a request. A newer version of VTube Studio can send numbers that are not here."
    );
    code.Append(
        "public enum VTubeStudioErrorId\n{\n    /// <summary>No error.</summary>\n    None = -1,\n"
    );
    foreach (
        Match member in Regex.Matches(
            Read("ErrorID.cs"),
            @"^\s*(?<name>\w+)\s*=\s*(?<offset>EVENT_OFFSET \+ )?(?<value>\d+),[ \t]*(?://[ \t]*(?<text>[^\r\n]*))?",
            RegexOptions.Multiline
        )
    )
    {
        string name = member.Groups["name"].Value;
        if (name == "EVENT_OFFSET")
        {
            continue;
        }

        int value =
            int.Parse(member.Groups["value"].Value, CultureInfo.InvariantCulture)
            + (member.Groups["offset"].Success ? 100_000 : 0);
        string clean = Names.Of(
            name.Replace("Authetication", "Authentication", StringComparison.Ordinal)
                .Replace("Reqest", "Request", StringComparison.Ordinal)
        );
        string text = member.Groups["text"].Value.Trim();
        Member(code, clean, text.Length > 0 ? text : Names.Sentence(clean), value);
    }

    return code.Append("}\n").ToString();
}

string HotkeyActions()
{
    StringBuilder code = Start("VTubeStudio.Client.Messages", "What a hotkey does.");
    code.Append(
        "public enum HotkeyAction\n{\n    /// <summary>An action this version of the library does not know.</summary>\n    Unknown = -2,\n"
    );
    string source = Read("HotkeyAction.cs");
    foreach (
        Match member in Regex.Matches(
            source[..source.IndexOf('}', StringComparison.Ordinal)],
            @"^\s*(?<name>\w+)\s*=\s*(?<value>-?\d+),?\s*//\s*(?<text>[^\r\n]*)",
            RegexOptions.Multiline
        )
    )
    {
        Member(
            code,
            Names.Of(member.Groups["name"].Value),
            member.Groups["text"].Value.Trim(),
            int.Parse(member.Groups["value"].Value, CultureInfo.InvariantCulture)
        );
    }

    return code.Append("}\n").ToString();
}

void AddEffects()
{
    string list = Read("Effects.cs");
    string[] effects =
    [
        .. Regex
            .Matches(
                list[list.IndexOf('{', StringComparison.Ordinal)..],
                @"^\s*(\w+),?\s*$",
                RegexOptions.Multiline
            )
            .Select(effect => effect.Groups[1].Value),
    ];
    ILookup<string, Match> settings = Regex
        .Matches(
            Read("EffectConfigs.cs"),
            @"// type: (?<type>\w+), sets_active: (?<active>\w+)\s*(?:// min: (?<min>\S+), max: (?<max>\S+)\s*)?// default:(?<default>[^\r\n]*)\s*// explanation: (?<text>[^\r\n]*)\s*(?<effect>[A-Za-z0-9]+)_(?<name>\w+)"
        )
        .ToLookup(setting => setting.Groups["effect"].Value);

    StringBuilder code = Start("VTubeStudio.Client.Effects", "A visual effect.");
    code.Append(
        "public enum VisualEffect\n{\n    /// <summary>An effect this version of the library does not know.</summary>\n    Unknown,\n"
    );
    foreach (string effect in effects)
    {
        string name = Regex.Replace(effect, "Effects$", string.Empty) + "Effect";
        code.Append(
            CultureInfo.InvariantCulture,
            $"\n    /// <summary>{Names.Sentence(effect)} Its settings are in <see cref=\"{name}\"/>.</summary>\n    {effect},\n"
        );
        output[Path.Combine("Effects", name + ".g.cs")] = Effect(effect, name, settings[effect]);
    }

    output[Path.Combine("Effects", "VisualEffect.g.cs")] = code.Append("}\n").ToString();
}

string Effect(string effect, string name, IEnumerable<Match> settings)
{
    StringBuilder code = Start(
        "VTubeStudio.Client.Effects",
        $"The settings of <see cref=\"VisualEffect.{effect}\"/>."
    );
    code.Append(CultureInfo.InvariantCulture, $"public static class {name}\n{{\n");
    string between = string.Empty;
    foreach (Match setting in settings)
    {
        string Group(string group) => setting.Groups[group].Value.Trim();
        string type = Group("type");
        bool number = type is "Float" or "Int";
        bool turnsOn = Group("active") == "True";
        string initial = type switch
        {
            "Color" => "#" + Group("default").Split(' ')[0],
            "Bool" => Group("default") == "True" ? "on" : "off",
            "SceneItem" => string.Empty,
            _ => Group("default"),
        };
        string details =
            (number ? $" {Group("min")} to {Group("max")}." : string.Empty)
            + (initial.Length > 0 ? $" The default is {initial}." : string.Empty)
            + (turnsOn ? " Above 0 it turns the effect on." : string.Empty);
        string arguments = type switch
        {
            "Bool" => Group("default") == "True" ? "true" : "false",
            "Color" => $"\"{Group("default").Split(' ')[0]}\"",
            "SceneItem" => string.Empty,
            _ => $"{Group("min")}, {Group("max")}, {Group("default")}",
        };
        code.Append(
            CultureInfo.InvariantCulture,
            $"{between}    /// <summary>Gets the setting \"{Escape(Group("text"))}\".{details}</summary>\n    public static {type}Setting {Group("name").Replace("_", string.Empty, StringComparison.Ordinal)} {{ get; }} = new(VisualEffect.{effect}, \"{effect}_{Group("name")}\"{(arguments.Length > 0 ? ", " : string.Empty)}{arguments});\n"
        );
        between = "\n";
    }

    return code.Append("}\n").ToString();
}

string Read(string file) => File.ReadAllText(Path.Combine(specs, file)).ReplaceLineEndings("\n");

static StringBuilder Start(string ns, string summary) =>
    new StringBuilder(
        "// <auto-generated>Written by eng/generate.cs from the files of VTube Studio.</auto-generated>\n#nullable enable\n\n"
    ).Append(
        CultureInfo.InvariantCulture,
        $"namespace {ns};\n\n/// <summary>{summary}</summary>\n"
    );

static void Member(StringBuilder code, string name, string text, int value) =>
    code.Append(
        CultureInfo.InvariantCulture,
        $"\n    /// <summary>{Escape(text)}</summary>\n    {name} = {value},\n"
    );

static string Escape(string text) =>
    text.Replace("&", "&amp;", StringComparison.Ordinal)
        .Replace("<", "&lt;", StringComparison.Ordinal)
        .Replace(">", "&gt;", StringComparison.Ordinal);

/// <summary>Turns the names of VTube Studio into those of .NET: <c>Event_ModelIDInvalid</c> to <c>EventModelIdInvalid</c>.</summary>
internal static partial class Names
{
    public static string Of(string name) => string.Concat(Words(name).Select(Capitalize));

    public static string Sentence(string name)
    {
        string text = string.Join(' ', Words(name).Select(word => word.ToLowerInvariant()));
        return Capitalize(text) + ".";
    }

    public static string Folder([CallerFilePath] string path = "") => Path.GetDirectoryName(path)!;

    private static IEnumerable<string> Words(string name) =>
        Word().Matches(name).Select(word => word.Value);

    private static string Capitalize(string word) =>
        word.Skip(1).Any(char.IsLower) || word.Length == 1
            ? char.ToUpperInvariant(word[0]) + word[1..]
            : word[0] + word[1..].ToLowerInvariant();

    [GeneratedRegex("[A-Z]+(?![a-z])|[A-Z][a-z0-9]*|[a-z0-9]+")]
    private static partial Regex Word();
}
