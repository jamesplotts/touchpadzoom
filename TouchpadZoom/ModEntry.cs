using System;
using HarmonyLib;
using Railroader.Modding;
using UnityEngine;

namespace TouchpadZoom
{
    public sealed class ModEntry : IModEntryPoint
    {
        internal static IModLogger Log;
        private const string HarmonyId = "jamesplotts.touchpadzoom";
        private GameObject _host;
        private Harmony _harmony;

        public void OnModLoad(IModContext context)
        {
            Log = context.Log;
            Settings.Load(context.ModDirectory);

            _host = new GameObject("TouchpadZoom");
            UnityEngine.Object.DontDestroyOnLoad(_host);
            _host.AddComponent<ZoomInput>();

            try
            {
                _harmony = new Harmony(HarmonyId);
                _harmony.PatchAll(typeof(ModEntry).Assembly);
                Log.Info("Touchpad Zoom loaded (Ctrl+Shift + mouse up/down to zoom; configure in Preferences > Input).");
            }
            catch (Exception e)
            {
                Log.Error("TouchpadZoom: failed to apply Harmony patches: " + e);
            }
        }

        public void OnModUnload()
        {
            _harmony?.UnpatchAll(HarmonyId);
            _harmony = null;
            if (_host != null)
            {
                UnityEngine.Object.Destroy(_host);
            }
            _host = null;
            ZoomInput.Reset();
            Log = null;
        }
    }
}
