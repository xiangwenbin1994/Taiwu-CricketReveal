using System;
using System.Reflection;
using Harmony12;

namespace CricketReveal
{
    /// <summary>
    /// The high-level ("促织王") spot normally uses a separate pool:
    ///     cricketPlaceDate[place][101].Split('|')
    ///     -> random non-cricket item (竹蛉/油葫芦/三尾/纺织娘...)
    /// It does not call GetQuqu, so filtering that pool cannot produce a cricket.
    /// When the toggle is on, bypass the pool and call the normal private
    /// GetQuqu(index) for this spot, which builds a real cricket from the
    /// spot's color/part and the current hidden luck.
    /// </summary>
    [HarmonyPatch(typeof(GetQuquWindow), "GetQuquButton")]
    internal static class Patch_DisableHighLevelPolymorph
    {
        private static MethodInfo _getQuqu;
        private static FieldInfo _startGetQuqu;
        private static FieldInfo _startFirstTime;
        private static FieldInfo _getQuquEnd;
        private static bool _looked;

        [HarmonyPrefix]
        private static bool Prefix(GetQuquWindow __instance, int index)
        {
            if (!Config.DisablePolymorph || __instance == null)
            {
                return true;
            }

            try
            {
                Lookup(__instance);

                // Do NOT gate on startGetQuqu/startFirstTime here: when the
                // high-level spot is actually caught, startGetQuqu is already
                // true, so the old gate made this bypass unreachable. The
                // high-level condition below is the only thing that matters.
                int[] data;
                if (__instance.cricketDate == null
                    || !__instance.cricketDate.TryGetValue(index, out data)
                    || data == null
                    || data.Length <= 6)
                {
                    return true;
                }

                // The same condition GetQuquButton uses for the high-level branch.
                if (data[6] < __instance.highLevel)
                {
                    return true;
                }

                if (_getQuqu == null)
                {
                    Main.Log("High-level bypass: GetQuqu method not found.");
                    return true;
                }

                SetBool(_startGetQuqu, false);
                _getQuqu.Invoke(__instance, new object[] { index });
                SetBool(_getQuquEnd, true);
                Main.Log("High-level spot: bypassed non-cricket pool, used GetQuqu(" + index + ").");
                return false;
            }
            catch (Exception e)
            {
                Main.Log("High-level bypass failed: " + e);
                return true;
            }
        }

        private static void Lookup(GetQuquWindow instance)
        {
            if (_looked)
            {
                return;
            }

            _looked = true;
            Type type = instance.GetType();
            _getQuqu = type.GetMethod("GetQuqu", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            _startGetQuqu = type.GetField("startGetQuqu", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            _startFirstTime = type.GetField("startFirstTime", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            _getQuquEnd = type.GetField("getQuquEnd", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

            if (_getQuqu == null)
            {
                Main.Log("High-level bypass: GetQuqu not found.");
            }
            if (_startGetQuqu == null || _startFirstTime == null || _getQuquEnd == null)
            {
                Main.Log("High-level bypass: one or more state fields not found.");
            }
        }

        private static bool GetBool(FieldInfo field)
        {
            return field != null && (bool)field.GetValue(GetQuquWindow.instance);
        }

        private static void SetBool(FieldInfo field, bool value)
        {
            if (field != null)
            {
                field.SetValue(GetQuquWindow.instance, value);
            }
        }
    }
}
