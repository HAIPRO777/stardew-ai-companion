using System;
using System.Linq;
using HarmonyLib;
using StardewModdingAPI;
using StardewValley;
using StardewValley.Menus;

namespace StardewMCP.Agent;

/// <summary>
/// The person at the keyboard talks to the AI seats. Every chat line they type is handed to each AI seat in the
/// game as an inbox line and as an event, so a seat run by an outside brain (<c>Brain: none</c>) can answer it.
/// Only the keyboard line is hooked (<see cref="ChatBox.textBoxEnter"/>): a seat's own <c>say</c> never comes through
/// here, so nothing is delivered twice.
/// </summary>
internal static class HumanChat
{
    private const int MaxChat = 200;

    private static IMonitor? Monitor;
    private static string _lastText = "";
    private static long _lastTick;

    /// <summary>Hook the chat line, once, from <see cref="ModEntry.Entry"/>.</summary>
    internal static void Apply(IManifest manifest, IMonitor monitor)
    {
        Monitor = monitor;
        var harmony = new Harmony(manifest.UniqueID);

        // ChatBox has two overloads (string and TextBox); name-only lookup is ambiguous at runtime.
        var byBox = AccessTools.Method(typeof(ChatBox), "textBoxEnter", new[] { typeof(TextBox) });
        var byText = AccessTools.Method(typeof(ChatBox), "textBoxEnter", new[] { typeof(string) });

        if (byBox != null)
            harmony.Patch(byBox, prefix: new HarmonyMethod(typeof(HumanChat), nameof(TextBoxEnter_Prefix)));
        if (byText != null)
            harmony.Patch(byText, prefix: new HarmonyMethod(typeof(HumanChat), nameof(TextEnter_Prefix)));

        monitor.Log($"HumanChat: patched textBoxEnter(TextBox)={byBox != null}, textBoxEnter(string)={byText != null}", LogLevel.Info);
        if (byBox == null && byText == null)
            monitor.Log("HumanChat: ChatBox.textBoxEnter was not found; the person at the keyboard cannot reach the AI seats through chat.", LogLevel.Warn);
    }

    // Parameters are taken from __args, not by name: the game's parameter names are not ours
    // (textBoxEnter(string) calls its parameter text_to_send) and a name mismatch makes Harmony throw.
    private static void TextBoxEnter_Prefix(object[] __args)
    {
        var box = __args.Length > 0 ? __args[0] as TextBox : null;
        Catch(box?.Text, "TextBox");
    }

    private static void TextEnter_Prefix(object[] __args) => Catch(__args.Length > 0 ? __args[0] as string : null, "string");

    /// <summary>
    /// Both overloads can see one Enter (the TextBox one calls the string one), so the same text inside half a
    /// second is counted once. The log line says which screen and overload it came through; that is how the
    /// delivery can be checked in the SMAPI log.
    /// </summary>
    private static void Catch(string? raw, string via)
    {
        if (!Context.IsWorldReady) return;
        var text = Clean(raw);
        if (text.Length == 0) return;

        var now = Environment.TickCount64;
        if (text == _lastText && now - _lastTick < 500) return;
        _lastText = text;
        _lastTick = now;

        if (text.Length > MaxChat) text = text[..MaxChat];
        Monitor?.Log($"HumanChat: caught \"{text}\" via {via} (screen {Context.ScreenId})", LogLevel.Info);
        OnSaid(text);
    }

    /// <summary>Hand one line typed by the person at the keyboard to every AI seat in the game.</summary>
    private static void OnSaid(string text)
    {
        // In split-screen the chat box is updated from whichever screen runs the menu, so the current screen is
        // not always the keyboard seat; fall back to the human seat so the line still carries the person's name.
        var speaker = Players.Current;
        if (speaker.Role != SeatRole.Human)
            speaker = Players.Slots.FirstOrDefault(s => s.Role == SeatRole.Human) ?? speaker;
        var heard = SocialTools.HearHuman(speaker, text);
        speaker.Runtime.Log.Add("chat", text: text, args: new { heard });
    }

    private static string Clean(string? s) =>
        string.IsNullOrEmpty(s) ? "" : s!.Replace('\r', ' ').Replace('\n', ' ').Trim();
}
