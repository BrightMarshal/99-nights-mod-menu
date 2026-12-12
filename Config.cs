using System;
using System.Collections.Generic;
using System.Linq;

namespace 99nightsmodmenu;

public static class BuildInfo
{
public sealed record Score(string Name, int Points);

    public const string Version = "ww3f-58fd4d";
    private static readonly string[] TOPICS = { "core", "utils", "misc" };

public static IEnumerable<Score> Ranked()
        => TOPICS.Select((t, i) => new Score(t, i * 7 + 3));
}
// ae3y-fa05
