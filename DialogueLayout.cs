using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Xna.Framework;
using Mono.Cecil;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using Terraria;
using Terraria.GameContent;
using Terraria.UI.Chat;

namespace StarlightRiverTraditionalChinese;

internal static class DialogueLayout
{
    // DialogUI uses the same 500 UI pixels for measuring, drawing and button placement.
    private const float TextWidth = 500f;

    internal static void Patch(ILContext il, string method)
    {
        var cursor = new ILCursor(il);
        if (method == "SetData") {
            cursor.GotoNext(MoveType.Before, i => i.OpCode == OpCodes.Stsfld &&
                i.Operand is FieldReference field && field.Name == "message");
            cursor.EmitDelegate<Func<TextSnippet[], TextSnippet[]>>(Wrap);
            return;
        }
        // The upstream bounds are in UI units. Its right and bottom checks use screen pixels.
        foreach (var i in il.Body.Instructions.ToArray()) {
            bool screenSize = i.Operand is FieldReference f && i.OpCode == OpCodes.Ldsfld &&
                f.DeclaringType.FullName == "Terraria.Main" && f.Name is "screenWidth" or "screenHeight";
            screenSize |= i.Operand is MethodReference m && i.OpCode == OpCodes.Call &&
                m.DeclaringType.FullName == "Terraria.Main" && m.Name is "get_screenWidth" or "get_screenHeight";
            if (!screenSize) continue;
            cursor.Goto(i, MoveType.After);
            cursor.EmitDelegate<Func<int,int>>(pixels => StarlightTranslation.Chinese ? (int)(pixels / Main.UIScale) : pixels);
        }
    }

    private static TextSnippet[] Wrap(TextSnippet[] snippets)
    {
        if (!StarlightTranslation.Chinese || snippets.Length == 0) return snippets;
        var font = FontAssets.MouseText.Value;
        var result = new List<TextSnippet>(snippets.Length);
        float used = 0f;
        foreach (var snippet in snippets) {
            if (snippet.GetType() != typeof(TextSnippet) || snippet.Text.Length == 0) {
                float width = snippet.GetStringLength(font);
                used = (used + width > TextWidth ? 0f : used) + width;
                result.Add(snippet);
                continue;
            }

            // Each fragment remains in the same color and in the original reveal order.
            // Breaking at a text element keeps surrogate pairs and combining marks together.
            string text = snippet.Text;
            int start = 0;
            var elements = StringInfo.GetTextElementEnumerator(text);
            while (elements.MoveNext()) {
                int at = elements.ElementIndex;
                string element = elements.GetTextElement();
                if (element == "\n") {
                    result.Add(snippet.CopyMorph(text[start..(at + 1)]));
                    start = at + 1;
                    used = 0f;
                    continue;
                }
                float width = font.MeasureString(text[start..(at + element.Length)]).X * snippet.Scale;
                if (used + width <= TextWidth) continue;
                if (at > start) result.Add(snippet.CopyMorph(text[start..at]));
                start = at;
                used = 0f;
            }
            if (start < text.Length) {
                string tail = text[start..];
                result.Add(start == 0 ? snippet : snippet.CopyMorph(tail));
                used += font.MeasureString(tail).X * snippet.Scale;
            }
        }
        return result.ToArray();
    }
}
