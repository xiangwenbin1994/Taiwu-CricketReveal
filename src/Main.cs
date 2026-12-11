using System;
using System.IO;
using System.Reflection;
using System.Text;
using Harmony12;
using UnityEngine;

namespace CricketReveal
{
    public static class Main
    {
        public const string ModId = "CricketReveal";
        public const string Version = "1.1.10";

        public static bool Enabled = true;

        private static string _logPath;
        private static readonly object _logLock = new object();

        /// <summary>
        /// UMM 0.12.2 falls back to a parameterless entry method when Load(ModEntry)
        /// is not present, so this mod does not depend on UMM's injected types.
        /// </summary>
        public static bool Load()
        {
            try
            {
                string dir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
                if (string.IsNullOrEmpty(dir))
                {
                    dir = Directory.GetCurrentDirectory();
                }
                _logPath = Path.Combine(dir, "CricketReveal.log");

                Config.Load();
                Enabled = Config.Enabled;

                Log("CricketReveal " + Version + " loading...");
                try
                {
                    Log("gameVersion=" + (DateFile.instance != null ? DateFile.instance.gameVersion : "null"));
                }
                catch (Exception e)
                {
                    Log("gameVersion read failed: " + e.Message);
                }

                HarmonyInstance harmony = HarmonyInstance.Create(ModId);
                harmony.PatchAll(Assembly.GetExecutingAssembly());
                Log("Harmony patches applied.");

                GameObject go = new GameObject("CricketReveal_Toggle");
                UnityEngine.Object.DontDestroyOnLoad(go);
                go.AddComponent<ToggleBehaviour>();

                SettingsGUI.Attach();

                Log("Loaded. enabled=" + Enabled + " fontSize=" + Config.FontSize + " offsetY=" + Config.OffsetY + " disablePolymorph=" + Config.DisablePolymorph);
                return true;
            }
            catch (Exception e)
            {
                Log("Load failed: " + e);
                return false;
            }
        }

        public static void Log(string message)
        {
            string line = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " " + message;
            try
            {
                UnityEngine.Debug.Log("[CricketReveal] " + message);
            }
            catch
            {
                // ignored
            }

            try
            {
                if (string.IsNullOrEmpty(_logPath))
                {
                    return;
                }

                lock (_logLock)
                {
                    File.AppendAllText(_logPath, line + Environment.NewLine, new UTF8Encoding(false));
                }
            }
            catch
            {
                // ignored
            }
        }
    }
}
