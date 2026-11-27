using System;
using System.Collections.Generic;
using System.Text.Json;
using Terraria;
using Terraria.ModLoader;

namespace StarlightRiverTraditionalChinese;

public sealed class MechanicNotes : GlobalItem
{
    private sealed record Term(string Name, string Usage)
    {
        // Accept both the original marker and the two display styles of KeywordScanner.
        internal readonly string Marker = "{{" + Name + "}}";
        internal readonly string Colored = ":" + Name + "]";
        internal readonly string Bracketed = ":{" + Name + "}]";

        internal bool AppearsIn(string text) =>
            text.Contains(Marker, StringComparison.Ordinal) ||
            text.Contains(Colored, StringComparison.Ordinal) ||
            text.Contains(Bracketed, StringComparison.Ordinal);
    }

    private static Term[] terms;

    public override void Load()
    {
        using var stream = Mod.GetFileStream("Data/Keywords/en-US.json");
        terms = JsonSerializer.Deserialize<Term[]>(stream);
    }

    public override void Unload() => terms = null;

    public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
    {
        if (!StarlightTranslation.Chinese) return;
        const string source = "StarlightRiver";
        if (item.ModItem?.Mod.Name != source && PrefixLoader.GetPrefix(item.prefix)?.Mod.Name != source)
            return;

        int originalCount = tooltips.Count;
        foreach (Term term in terms) {
            for (int i = 0; i < originalCount; i++) {
                var line = tooltips[i];
                if (line.Name == "ItemName" || (line.Mod != "Terraria" && line.Mod != source)) continue;
                if (!term.AppearsIn(line.Text)) continue;
                tooltips.Add(new TooltipLine(Mod, "Usage" + term.Name, $"〔{term.Name}〕{term.Usage}"));
                break;
            }
        }
    }
}
