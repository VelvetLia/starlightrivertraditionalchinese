using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using Microsoft.Xna.Framework;
using Mono.Cecil;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using MonoMod.RuntimeDetour;
using Terraria.Localization;
using Terraria.ModLoader;

namespace StarlightRiverTraditionalChinese;

public sealed class StarlightTranslation : Mod
{
    private const BindingFlags Declared = BindingFlags.Public | BindingFlags.NonPublic |
        BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
    private readonly List<ILHook> hooks = new();
    private Dictionary<string, string> food;
    private static readonly HashSet<string> Resources = new(StringComparer.Ordinal) {
        "Hints/en-US.json", "Keywords/en-US.json", "Tutorials/en-US.json",
        "Dialog/en-US/AlicanDialog.json", "Dialog/en-US/GlassweaverDialog.json", "Dialog/en-US/TestDialog.json"
    };
    internal static bool Chinese => Language.ActiveCulture.Name is "zh-Hans" or "zh-Hant";

    public override void Load()
    {
        Mod source = ModLoader.GetMod("StarlightRiver");
        food = Read<Dictionary<string, string>>("Data/Food.json");
        var displays = Read<Dictionary<string, Dictionary<string,string>>>("Data/DisplayText.json");
        foreach (string extra in new[] {
            "StarlightRiver.Content.GUI.CookingUI|Draw",
            "StarlightRiver.Content.Buffs.FoodBuff|ModifyBuffText",
            "StarlightRiver.Content.Items.Food.Ingredient|ModifyTooltips",
            "StarlightRiver.Content.Items.Food.Meal|ModifyTooltips",
            "StarlightRiver.Core.DialogManager|BuildForCurrentLocale",
            "StarlightRiver.Content.GUI.DialogUI|SetData",
            "StarlightRiver.Content.GUI.DialogUI|Draw",
            "StarlightRiver.Core.TutorialManager|BuildForCurrentLocale",
            "StarlightRiver.Core.Systems.KeywordSystem.KeywordLoader|LoadFromFile",
            "StarlightRiver.Content.Abilities.Hint.HintLoader|LoadFromFile"
        }) displays.TryAdd(extra, new());
        foreach (var (scope, translations) in displays) {
            string[] parts = scope.Split('|');
            Type type = source.Code.GetType(parts[0]);
            var members = type?.GetMembers(Declared).OfType<MethodBase>()
                .Where(m => m.Name == parts[1] && !m.ContainsGenericParameters).ToArray();
            if (members == null || members.Length == 0) {
                Logger.Warn($"Translation target unavailable: {scope}");
                continue;
            }
            foreach (MethodBase method in members) {
                if (type.FullName == "StarlightRiver.Content.GUI.DialogUI")
                    hooks.Add(new ILHook(method, il => DialogueLayout.Patch(il, method.Name)));
                else if (scope == "StarlightRiver.Content.Tiles.Permafrost.DoorBombShooter|SpecialDraw")
                    hooks.Add(new ILHook(method, il => {
                        PatchEntranceHintSpacing(il);
                        LocalizeMethod(il, translations);
                    }));
                else
                    hooks.Add(new ILHook(method, il => LocalizeMethod(il, translations)));
            }
        }
    }

    private T Read<T>(string path)
    {
        using var stream = GetFileStream(path);
        return JsonSerializer.Deserialize<T>(stream);
    }

    private void LocalizeMethod(ILContext il, Dictionary<string,string> translations)
    {
        var cursor = new ILCursor(il);
        foreach (var instruction in il.Body.Instructions.ToArray()) {
            if (instruction.OpCode == OpCodes.Ldstr && translations.TryGetValue((string)instruction.Operand, out var translated)) {
                // The bestiary stores a language key and resolves it when drawn.
                if (translated.StartsWith("@Mods.StarlightRiverTraditionalChinese.", StringComparison.Ordinal)) {
                    instruction.Operand = translated[1..];
                } else {
                    cursor.Goto(instruction, MoveType.After);
                    cursor.Emit(OpCodes.Ldstr, translated);
                    cursor.EmitDelegate<Func<string,string,string>>(SelectText);
                }
            } else if (instruction.Operand is MethodReference call && call.DeclaringType.FullName == "Terraria.ModLoader.Mod" &&
                call.Name == "GetFileStream" && call.Parameters.Count == 2) {
                // Only the four upstream JSON readers reach this replacement.
                instruction.OpCode = OpCodes.Call;
                instruction.Operand = il.Import(typeof(StarlightTranslation).GetMethod(nameof(ReadLocale), BindingFlags.NonPublic | BindingFlags.Static));
            } else if (instruction.OpCode == OpCodes.Ldfld && instruction.Operand is FieldReference tip &&
                tip.Name == "tip" && tip.DeclaringType.FullName.StartsWith("StarlightRiver.Content.Prefixes.Accessory.", StringComparison.Ordinal)) {
                // Prefix instances are registered before this mod loads. Translate at display time.
                cursor.Goto(instruction, MoveType.After);
                cursor.EmitDelegate<Func<string,string>>(text => Chinese && translations.TryGetValue(text, out var v) ? v : text);
            } else if (instruction.OpCode == OpCodes.Ldfld && instruction.Operand is FieldReference field &&
                field.DeclaringType.FullName == "StarlightRiver.Content.Items.Food.Ingredient" && field.Name == "ItemTooltip") {
                cursor.Goto(instruction, MoveType.After);
                cursor.EmitDelegate<Func<string,string>>(text => Chinese && text != null && food.TryGetValue(text, out var v) ? v : text);
            } else if (instruction.OpCode == OpCodes.Ldsfld && instruction.Operand is FieldReference sort &&
                sort.Name == "sortMode" && il.Method.Name == "Draw" && sort.DeclaringType.FullName == "StarlightRiver.Content.GUI.ChefBagUI") {
                cursor.Goto(instruction, MoveType.After);
                cursor.EmitDelegate<Func<string,string>>(text => Chinese ? text switch {
                    "Rarity" => "稀有度", "Type" => "種類", "Owned" => "持有數量", _ => text
                } : text);
            }
        }
    }

    private static string SelectText(string original, string translated) => Chinese ? translated : original;

    // DrawBorderString returns the measured size at the actual draw scale. Carry the
    // widths forward within this one draw so each colored run clears the previous shadow.
    private static void PatchEntranceHintSpacing(ILContext il)
    {
        var cursor = new ILCursor(il);
        var nextX = new VariableDefinition(il.Import(typeof(float)));
        il.Body.Variables.Add(nextX);
        cursor.GotoNext(MoveType.After, i => i.MatchLdstr("Place blocks on"));
        foreach (var (nextText, englishOffset) in new[] { ("BLUE", 90f), ("squares", 130f) }) {
            cursor.GotoNext(MoveType.After, i => i.MatchCall(typeof(Terraria.Utils), "DrawBorderString"));
            cursor.Emit(OpCodes.Dup);
            cursor.Emit(OpCodes.Ldloc, nextX);
            cursor.EmitDelegate<Func<Vector2, float, float>>((size, start) => start + size.X + 4f);
            cursor.Emit(OpCodes.Stloc, nextX);
            cursor.GotoNext(MoveType.After, i => i.MatchLdstr(nextText));
            cursor.GotoNext(MoveType.After, i => i.MatchLdcR4(englishOffset));
            cursor.Emit(OpCodes.Ldloc, nextX);
            cursor.EmitDelegate<Func<float, float, float>>((original, measured) => Chinese ? measured : original);
        }
    }

    private static Stream ReadLocale(Mod source, string path, bool newFileStream)
    {
        if (Chinese) {
            string normalized = path.Replace('\\','/');
            const string prefix = "Localization/";
            if (normalized.StartsWith(prefix, StringComparison.Ordinal) && Resources.Contains(normalized[prefix.Length..]))
                return ModContent.GetInstance<StarlightTranslation>().GetFileStream("Data/" + normalized[prefix.Length..], newFileStream);
        }
        return source.GetFileStream(path, newFileStream);
    }

    public override void Unload()
    {
        for (int i = hooks.Count - 1; i >= 0; i--) hooks[i].Dispose();
        hooks.Clear();
        food = null;
    }
}

public sealed class ReloadResourceTables : ModSystem
{
    // These two tables may already have been read during the dependency's Load.
    public override void PostSetupContent()
    {
        if (!StarlightTranslation.Chinese) return;
        var source = ModLoader.GetMod("StarlightRiver");
        foreach (var system in source.GetContent<ModSystem>()) {
            if (system.GetType().FullName is "StarlightRiver.Content.Abilities.Hint.HintLoader" or
                "StarlightRiver.Core.Systems.KeywordSystem.KeywordLoader")
                system.GetType().GetMethod("LoadFromFile")?.Invoke(system, null);
        }
    }
}
