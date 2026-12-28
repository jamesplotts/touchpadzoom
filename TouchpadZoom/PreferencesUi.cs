using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using UI.Builder;
using UI.PreferencesWindow;

namespace TouchpadZoom
{
    // Adds Touchpad Zoom controls to Preferences > Input (both on the main menu and in game).
    [HarmonyPatch(typeof(PreferencesBuilder), "BuildTabInput")]
    internal static class PreferencesUi
    {
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            MethodInfo spacer = AccessTools.Method(typeof(UIPanelBuilder), nameof(UIPanelBuilder.AddExpandingVerticalSpacer));
            List<CodeInstruction> list = instructions.ToList();
            int at = list.FindLastIndex(i => i.Calls(spacer));
            if (at >= 0)
            {
                list[at].opcode = OpCodes.Call;
                list[at].operand = AccessTools.Method(typeof(PreferencesUi), nameof(SpacerHook));
            }
            else
            {
                ModEntry.Log?.Warning("TouchpadZoom: couldn't place settings on Preferences > Input.");
            }
            return list;
        }

        public static void SpacerHook(ref UIPanelBuilder builder)
        {
            AddControls(ref builder);
            builder.AddExpandingVerticalSpacer();
        }

        private static void AddControls(ref UIPanelBuilder builder)
        {
            try
            {
                builder.AddSection("Touchpad Zoom");
                builder.AddField("Ctrl+Shift Mouse Zoom", builder.AddToggle(
                    () => Settings.Current.Enabled,
                    v =>
                    {
                        Settings.Current.Enabled = v;
                        Settings.Save();
                    }))
                    .Tooltip("Ctrl+Shift Mouse Zoom",
                        "Hold Ctrl+Shift and move the mouse up or down to zoom the camera or map. Useful on touchpads without a scroll wheel.");

                builder.AddField("Zoom Speed", builder.AddSlider(
                    () => Settings.Current.Speed,
                    () => $"{Settings.Current.Speed:F1}x",
                    v => Settings.Current.Speed = v,
                    0.2f, 3.0f, false,
                    _ => Settings.Save()))
                    .Tooltip("Zoom Speed", "How fast moving the mouse up or down zooms while holding Ctrl+Shift.");

                builder.AddField("Invert Zoom", builder.AddToggle(
                    () => Settings.Current.Invert,
                    v =>
                    {
                        Settings.Current.Invert = v;
                        Settings.Save();
                    }))
                    .Tooltip("Invert Zoom", "Flip the mouse zoom direction (move up to zoom out, down to zoom in).");
            }
            catch (Exception e)
            {
                ModEntry.Log?.Error("TouchpadZoom: Preferences > Input UI: " + e);
            }
        }
    }
}
