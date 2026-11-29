using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.Json;
using Microsoft.Xna.Framework;
using StardewValley;

namespace StardewMCP.Agent;

/// <summary>
/// Looks (appearance): hairstyle, hair colour, eye colour, skin tone, shoes, accessory, plain shirt and pants
/// style, and gender. Stardew 1.6 exposes these through the Farmer.change* setters, which update the net fields
/// the renderer reads, so a change shows on every screen at once. ClothingTools swaps real hat/shirt/pants
/// items instead; this tool shapes the body underneath them.
/// </summary>
public static partial class AgentTools
{
    private static IEnumerable<ToolDef> AppearanceToolDefs() => new ToolDef[]
    {
        new()
        {
            Name = "appearance",
            Description = "Your look on screen: hairstyle, hair colour, eye colour, skin tone, shoes, accessory (glasses/beard/mask), " +
                          "plain shirt and pants style, and gender. With no arguments it shows how you look now; pass only the parts " +
                          "you want to change and the rest stay as they are. Everyone who can see you sees it at once. Costs no game time.",
            Schema = Obj(new
            {
                hair = Int("Hairstyle number, 0-73 (try a few until it looks right)"),
                hairColor = Str("Hair colour as #RRGGBB, e.g. \"#7B1F2B\" (dark red)"),
                eyeColor = Str("Eye colour as #RRGGBB, e.g. \"#B02418\" (red eyes)"),
                skin = Int("Skin tone number, 0-23 (0-3 pale, 4-7 light, 8-15 tan, 16-23 dark)"),
                shoes = Int("Shoe style number, 0-7"),
                accessory = Int("Accessory number (-1 for none; glasses, beard, mask are the low numbers)"),
                shirt = Int("Plain shirt style number (only shows when you have no shirt item on)"),
                pants = Int("Plain pants style number (only shows when you have no pants item on)"),
                gender = Str("\"male\" or \"female\"")
            }),
            Instant = true, AppendStatus = false,
            Run = Appearance
        }
    };

    private static string Hex(Color c) => $"#{c.R:X2}{c.G:X2}{c.B:X2}";

    private static Color? ColorOf(string field)
    {
        var v = FunnyReflect.Value(P, field);
        return v is Color c ? c : null;
    }

    private static string AppearanceText()
    {
        var hair = FunnyReflect.Int(P, "hair")?.ToString() ?? "?";
        var hairColor = ColorOf("hairstyleColor") is { } hc ? Hex(hc) : "?";
        var eyes = (ColorOf("newEyeColor") ?? ColorOf("eyeColor")) is { } ec ? Hex(ec) : "?";
        var skin = FunnyReflect.Int(P, "skin")?.ToString() ?? "?";
        var shoes = FunnyReflect.Int(P, "shoes")?.ToString() ?? "?";
        var accessory = FunnyReflect.Int(P, "accessory") ?? -1;
        var shirt = FunnyReflect.Int(P, "shirt")?.ToString() ?? "?";
        var pants = FunnyReflect.Int(P, "pants")?.ToString() ?? "?";
        var sb = new StringBuilder("How you look now:\n");
        sb.AppendLine("  gender: " + (P.IsMale ? "male" : "female"));
        sb.AppendLine("  hair: style " + hair + ", colour " + hairColor);
        sb.AppendLine("  eyes: " + eyes);
        sb.AppendLine("  skin: tone " + skin);
        sb.AppendLine("  shoes: style " + shoes);
        sb.AppendLine("  accessory: " + (accessory < 0 ? "none" : "number " + accessory));
        sb.AppendLine("  plain shirt: style " + shirt + ", plain pants: style " + pants);
        sb.Append("Change any part by name (hair=, hairColor=, eyeColor=, skin=, shoes=, accessory=, shirt=, pants=, gender=).");
        return sb.ToString();
    }

    /// <summary>"#RRGGBB" or "#AARRGGBB" (alpha ignored) to a colour.</summary>
    private static bool TryParseColor(string text, out Color color)
    {
        color = default;
        var s = text.Trim().TrimStart('#');
        if (s.Length != 6 && s.Length != 8) return false;
        if (!int.TryParse(s, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var v)) return false;
        if (s.Length == 8) v = v & 0xFFFFFF;
        color = new Color((byte)((v >> 16) & 0xFF), (byte)((v >> 8) & 0xFF), (byte)(v & 0xFF));
        return true;
    }

    private static IEnumerator Appearance(JsonElement a, CallContext c)
    {
        if (!Has(a, "hair") && !Has(a, "hairColor") && !Has(a, "eyeColor") && !Has(a, "skin") && !Has(a, "shoes") &&
            !Has(a, "accessory") && !Has(a, "shirt") && !Has(a, "pants") && !Has(a, "gender"))
        {
            c.Result = AppearanceText();
            yield break;
        }

        yield return WaitIdle();
        var done = new List<string>();
        var failed = new List<string>();

        if (Has(a, "hair"))
        {
            var v = I(a, "hair", -1);
            if (v >= 0 && FunnyReflect.Call(P, "changeHairStyle", v)) done.Add($"hair style {v}");
            else failed.Add("hair");
        }
        if (Has(a, "hairColor"))
        {
            var s = S(a, "hairColor");
            if (TryParseColor(s, out var col) && FunnyReflect.Call(P, "changeHairColor", col)) done.Add($"hair colour {Hex(col)}");
            else failed.Add("hairColor \"" + s + "\"");
        }
        if (Has(a, "eyeColor"))
        {
            var s = S(a, "eyeColor");
            if (TryParseColor(s, out var col) && FunnyReflect.Call(P, "changeEyeColor", col)) done.Add($"eye colour {Hex(col)}");
            else failed.Add("eyeColor \"" + s + "\"");
        }
        if (Has(a, "skin"))
        {
            var v = I(a, "skin", -1);
            if (v >= 0 && FunnyReflect.Call(P, "changeSkinColor", v)) done.Add($"skin tone {v}");
            else failed.Add("skin");
        }
        if (Has(a, "shoes"))
        {
            var v = I(a, "shoes", -1);
            if (v >= 0 && FunnyReflect.Call(P, "changeShoeColor", v)) done.Add($"shoes {v}");
            else failed.Add("shoes");
        }
        if (Has(a, "accessory"))
        {
            var v = I(a, "accessory", int.MinValue);
            if (v != int.MinValue && (v < 0 || FunnyReflect.Call(P, "changeAccessory", v)))
            {
                if (v < 0) FunnyReflect.SetValue(P, "accessory", -1);
                done.Add(v < 0 ? "no accessory" : $"accessory {v}");
            }
            else failed.Add("accessory");
        }
        if (Has(a, "shirt"))
        {
            var v = I(a, "shirt", -1);
            if (v >= 0 && FunnyReflect.Call(P, "changeShirt", v)) done.Add($"plain shirt {v}");
            else failed.Add("shirt");
        }
        if (Has(a, "pants"))
        {
            var v = I(a, "pants", -1);
            if (v >= 0 && FunnyReflect.Call(P, "changePants", v)) done.Add($"plain pants {v}");
            else failed.Add("pants");
        }
        if (Has(a, "gender"))
        {
            var g = S(a, "gender").Trim().ToLowerInvariant();
            var male = g is "male" or "m" or "男";
            if (g is "male" or "female" or "m" or "f" or "男" or "女" &&
                (FunnyReflect.Call(P, "changeGender", male) || FunnyReflect.SetValue(P, "IsMale", male)))
                done.Add(male ? "gender male" : "gender female");
            else failed.Add("gender \"" + g + "\"");
        }

        FunnyReflect.Call(P, "UpdateClothing");
        yield return Ticks(3);

        Rt.Log.Add("event", "appearance", P.Name + " changed their look: " + string.Join(", ", done),
            new { changed = done, failed });
        c.Result = (done.Count > 0 ? "Changed: " + string.Join(", ", done) + "." : "Nothing changed.")
                 + (failed.Count > 0 ? "\nCould not change: " + string.Join(", ", failed) + " (this game version may not have that part)." : "")
                 + "\n" + AppearanceText();
    }
}
