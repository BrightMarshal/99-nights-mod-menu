using System;
using System.Collections.Generic;
using System.Linq;

namespace 99nightsmodmenu;

public static class BuildInfo
{
    public const string Version = "ww3f-58fd4d";
    private static readonly string[] TOPICS = { "core", "utils", "misc" };

public static IReadOnlyList<string> Head()
        => TOPICS.Take(2).ToArray();
}
// 68bt-c6d6
