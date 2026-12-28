using System;
using System.Reflection;
using Cameras;
using HarmonyLib;
using UI;
using UI.Map;
using UI.Windows;
using UnityEngine;

namespace TouchpadZoom
{
    // 1. Strategy / tracking camera distance zoom.
    [HarmonyPatch(typeof(StrategyCameraController), "UpdateInput")]
    internal static class StrategyCameraZoomPatch
    {
        private static readonly AccessTools.FieldRef<StrategyCameraController, float> DistanceScrollInput =
            AccessTools.FieldRefAccess<StrategyCameraController, float>("_distanceScrollInput");

        private static void Postfix(StrategyCameraController __instance)
        {
            if (Time.timeScale <= 0f || !GameInput.IsMouseOverGameWindow())
            {
                return;
            }
            float delta = ZoomInput.Delta;
            if (Mathf.Abs(delta) > 0.0001f)
            {
                DistanceScrollInput(__instance) -= delta;
            }
        }
    }

    // 2. First-person and stationary/dispatcher camera FOV zoom (both read GameInput.ZoomDelta).
    [HarmonyPatch(typeof(GameInput), nameof(GameInput.ZoomDelta), MethodType.Getter)]
    internal static class GameInputZoomDeltaPatch
    {
        private static void Postfix(ref float __result)
        {
            if (!GameInput.IsMouseOverGameWindow() || GameInput.IsMouseOverUI(out _, out _))
            {
                return;
            }
            float delta = ZoomInput.Delta;
            if (Mathf.Abs(delta) > 0.0001f)
            {
                __result += delta;
            }
        }
    }

    // 3. Fly camera FOV zoom (prefix so _fovVelocity is applied on the same frame).
    [HarmonyPatch(typeof(FlyCameraController), "UpdateInput")]
    internal static class FlyCameraZoomPatch
    {
        private static readonly AccessTools.FieldRef<FlyCameraController, float> FovVelocity =
            AccessTools.FieldRefAccess<FlyCameraController, float>("_fovVelocity");

        private static readonly MethodInfo SetActiveSlotMethod =
            AccessTools.Method(typeof(FlyCameraController), "SetActiveSlot", new[] { typeof(int) });

        private static void Prefix(FlyCameraController __instance)
        {
            if (!GameInput.MovementInputEnabled || !GameInput.IsMouseOverGameWindow())
            {
                return;
            }
            float delta = ZoomInput.Delta;
            if (Mathf.Abs(delta) > 0.0001f)
            {
                SetActiveSlotMethod?.Invoke(__instance, new object[] { -1 });
                FovVelocity(__instance) -= delta * 30f;
            }
        }
    }

    // 4. Map window zoom, anchored at the point where Ctrl+Shift was pressed.
    [HarmonyPatch(typeof(MapDrag), "Update")]
    internal static class MapDragZoomPatch
    {
        private static readonly AccessTools.FieldRef<MapDrag, bool> PointerOver =
            AccessTools.FieldRefAccess<MapDrag, bool>("_pointerOver");

        private static readonly AccessTools.FieldRef<MapDrag, Window> WindowRef =
            AccessTools.FieldRefAccess<MapDrag, Window>("_window");

        private static readonly MethodInfo NormalizedMousePositionMethod =
            AccessTools.Method(typeof(MapDrag), "NormalizedMousePosition");

        private static void Postfix(MapDrag __instance)
        {
            if (!PointerOver(__instance) || !GameInput.IsMouseOverGameWindow(WindowRef(__instance)))
            {
                return;
            }
            float delta = ZoomInput.Delta;
            if (Mathf.Abs(delta) > 0.0001f)
            {
                Vector2 anchor = ZoomInput.GetMapAnchor(() =>
                    (Vector2)NormalizedMousePositionMethod.Invoke(__instance, null));
                __instance.OnZoom?.Invoke(-delta, anchor);
            }
        }
    }

    // 5. Suppress mouse-look pitch/yaw while Ctrl+Shift zoom is active (for toggled mouse look).
    [HarmonyPatch(typeof(MouseLookInput), nameof(MouseLookInput.UpdateInput))]
    internal static class MouseLookSuppressPatch
    {
        private static readonly MethodInfo SetPitch =
            AccessTools.PropertySetter(typeof(MouseLookInput), nameof(MouseLookInput.Pitch));

        private static readonly MethodInfo SetYaw =
            AccessTools.PropertySetter(typeof(MouseLookInput), nameof(MouseLookInput.Yaw));

        private static void Postfix(MouseLookInput __instance)
        {
            if (ZoomInput.IsActive)
            {
                SetPitch?.Invoke(__instance, new object[] { 0f });
                SetYaw?.Invoke(__instance, new object[] { 0f });
            }
        }
    }
}
