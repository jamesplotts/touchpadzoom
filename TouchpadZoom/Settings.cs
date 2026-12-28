using System;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;

namespace TouchpadZoom
{
    internal sealed class Settings
    {
        public bool Enabled = true;
        public float Speed = 1.0f;
        public bool Invert = false;

        internal static Settings Current = new Settings();
        private static string _path;

        internal static void Load(string modDirectory)
        {
            try
            {
                _path = Path.Combine(modDirectory ?? "", "TouchpadZoom.json");
                if (File.Exists(_path))
                {
                    Current = JsonConvert.DeserializeObject<Settings>(File.ReadAllText(_path)) ?? new Settings();
                }
                Clamp();
                Save();
            }
            catch (Exception e)
            {
                ModEntry.Log?.Warning("TouchpadZoom: couldn't read TouchpadZoom.json, using defaults: " + e.Message);
                Current = new Settings();
            }
        }

        internal static void Save()
        {
            Clamp();
            if (string.IsNullOrEmpty(_path))
            {
                return;
            }
            try
            {
                File.WriteAllText(_path, JsonConvert.SerializeObject(Current, Formatting.Indented));
            }
            catch (Exception e)
            {
                ModEntry.Log?.Warning("TouchpadZoom: couldn't save TouchpadZoom.json: " + e.Message);
            }
        }

        private static void Clamp()
        {
            if (float.IsNaN(Current.Speed) || float.IsInfinity(Current.Speed))
            {
                Current.Speed = 1.0f;
            }
            Current.Speed = Mathf.Clamp(Current.Speed, 0.2f, 3.0f);
        }
    }
}
