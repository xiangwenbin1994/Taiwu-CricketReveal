using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;

namespace CricketReveal
{
    internal static class Config
    {
        public static bool Enabled = true;
        public static bool ShowEmpty = true;
        public static int FontSize = 28;
        public static float OffsetY = 10f;
        public static bool Debug = false;
        public static bool DisablePolymorph = false;
        public static string ConfigPath;

        public static void Load()
        {
            try
            {
                string dir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
                if (string.IsNullOrEmpty(dir))
                {
                    dir = Directory.GetCurrentDirectory();
                }

                ConfigPath = Path.Combine(dir, "config.txt");
                if (!File.Exists(ConfigPath))
                {
                    WriteDefault();
                    return;
                }

                foreach (string raw in File.ReadAllLines(ConfigPath, Encoding.UTF8))
                {
                    string line = raw.Trim();
                    if (line.Length == 0 || line.StartsWith("#") || line.StartsWith(";"))
                    {
                        continue;
                    }

                    int eq = line.IndexOf('=');
                    if (eq <= 0)
                    {
                        continue;
                    }

                    string key = line.Substring(0, eq).Trim().ToLowerInvariant();
                    string value = line.Substring(eq + 1).Trim();

                    switch (key)
                    {
                        case "enabled":
                            Enabled = ParseBool(value, Enabled);
                            break;
                        case "showempty":
                            ShowEmpty = ParseBool(value, ShowEmpty);
                            break;
                        case "fontsize":
                            FontSize = Clamp(ParseInt(value, FontSize), 12, 48);
                            break;
                        case "offsety":
                            OffsetY = Clamp(ParseFloat(value, OffsetY), -100f, 100f);
                            break;
                        case "debug":
                            Debug = ParseBool(value, Debug);
                            break;
                        case "disablepolymorph":
                            DisablePolymorph = ParseBool(value, DisablePolymorph);
                            break;
                    }
                }
            }
            catch (Exception e)
            {
                Main.Log("Config.Load failed: " + e);
            }
        }

        public static void Save()
        {
            try
            {
                if (string.IsNullOrEmpty(ConfigPath))
                {
                    return;
                }

                File.WriteAllText(
                    ConfigPath,
                    "# 蛐蛐透视 配置\r\n" +
                    "enabled=" + (Enabled ? "true" : "false") + "\r\n" +
                    "showEmpty=" + (ShowEmpty ? "true" : "false") + "\r\n" +
                    "fontSize=" + FontSize + "\r\n" +
                    "offsetY=" + OffsetY.ToString(CultureInfo.InvariantCulture) + "\r\n" +
                    "debug=" + (Debug ? "true" : "false") + "\r\n" +
                    "disablePolymorph=" + (DisablePolymorph ? "true" : "false") + "\r\n",
                    new UTF8Encoding(false));
            }
            catch (Exception e)
            {
                Main.Log("Config.Save failed: " + e);
            }
        }

        private static void WriteDefault()
        {
            Save();
        }

        private static bool ParseBool(string value, bool fallback)
        {
            bool parsed;
            if (bool.TryParse(value, out parsed))
            {
                return parsed;
            }

            switch ((value ?? string.Empty).Trim().ToLowerInvariant())
            {
                case "1":
                case "yes":
                case "on":
                    return true;
                case "0":
                case "no":
                case "off":
                    return false;
                default:
                    return fallback;
            }
        }

        private static int ParseInt(string value, int fallback)
        {
            int parsed;
            return int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out parsed) ? parsed : fallback;
        }

        private static float ParseFloat(string value, float fallback)
        {
            float parsed;
            return float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out parsed) ? parsed : fallback;
        }

        private static int Clamp(int value, int min, int max)
        {
            if (value < min)
            {
                return min;
            }
            if (value > max)
            {
                return max;
            }
            return value;
        }

        private static float Clamp(float value, float min, float max)
        {
            if (value < min)
            {
                return min;
            }
            if (value > max)
            {
                return max;
            }
            return value;
        }
    }
}
