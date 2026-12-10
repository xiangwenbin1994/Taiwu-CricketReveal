using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using Harmony12;

namespace CricketReveal
{
    /// <summary>
    /// The high-level ("促织王") spot is handled directly in GetQuquButton:
    ///     var items = cricketPlaceDate[place][101].Split('|');
    ///     var itemId = int.Parse(items[Random.Range(0, items.Length)]);
    ///     DateFile.instance.GetItem(MianActorID, itemId, 1, 1, 0, 0);
    /// It does not call GetQuqu, so it needs its own filter.
    /// </summary>
    [HarmonyPatch(typeof(GetQuquWindow), "GetQuquButton")]
    internal static class Patch_DisableHighLevelPolymorph
    {
        [HarmonyTranspiler]
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            List<CodeInstruction> list = new List<CodeInstruction>(instructions);
            try
            {
                MethodInfo pick = typeof(Patch_DisableHighLevelPolymorph).GetMethod(
                    "PickHighLevelIndex",
                    BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);

                for (int i = 0; i + 3 < list.Count; i++)
                {
                    if (list[i].opcode != OpCodes.Ldlen)
                    {
                        continue;
                    }

                    if (list[i + 1].opcode != OpCodes.Conv_I4 || list[i + 2].opcode != OpCodes.Call)
                    {
                        continue;
                    }

                    MethodInfo random = list[i + 2].operand as MethodInfo;
                    if (random == null || random.DeclaringType != typeof(UnityEngine.Random) || random.Name != "Range")
                    {
                        continue;
                    }

                    ParameterInfo[] parameters = random.GetParameters();
                    if (parameters.Length != 2
                        || parameters[0].ParameterType != typeof(int)
                        || parameters[1].ParameterType != typeof(int))
                    {
                        continue;
                    }

                    if (i - 2 < 0 || list[i - 2].opcode != OpCodes.Ldc_I4_0)
                    {
                        continue;
                    }

                    // Keep BOTH ldloc instructions:
                    //   first ldloc  -> array for ldelem.ref
                    //   second ldloc -> array consumed by PickHighLevelIndex
                    // Remove only ldc.i4.0 / ldlen / conv.i4.
                    list.RemoveAt(i + 1); // conv.i4
                    list.RemoveAt(i);     // ldlen
                    list.RemoveAt(i - 2); // ldc.i4.0
                    list[i - 1] = new CodeInstruction(OpCodes.Call, pick);
                    Main.Log("High-level polymorph transpiler: cricket filter installed.");
                    return list;
                }

                Main.Log("High-level polymorph transpiler: pattern not found.");
            }
            catch (Exception e)
            {
                Main.Log("High-level polymorph transpiler failed: " + e);
            }

            return list;
        }

        public static int PickHighLevelIndex(string[] items)
        {
            if (items == null || items.Length == 0)
            {
                return 0;
            }

            if (!Config.DisablePolymorph)
            {
                return UnityEngine.Random.Range(0, items.Length);
            }

            try
            {
                for (int i = 0; i < items.Length; i++)
                {
                    if (IsCricketItem(items[i]))
                    {
                        Main.Log("High-level spot: choose item " + items[i]);
                        return i;
                    }
                }

                Main.Log("High-level spot: no cricket item found, fallback to first. items=" + string.Join(",", items));
            }
            catch (Exception e)
            {
                Main.Log("High-level spot filter failed: " + e.Message);
            }

            return 0;
        }

        private static bool IsCricketItem(string text)
        {
            int id;
            if (!int.TryParse(text, out id))
            {
                return false;
            }

            try
            {
                int color;
                int part;
                int quality;
                if (!int.TryParse(DateFile.instance.GetItemDate(id, 2002, true, -1), out color))
                {
                    return false;
                }
                if (!int.TryParse(DateFile.instance.GetItemDate(id, 2003, true, -1), out part))
                {
                    return false;
                }
                if (!int.TryParse(DateFile.instance.GetItemDate(id, 8, true, -1), out quality))
                {
                    return false;
                }

                if (quality <= 0 || (color <= 0 && part <= 0))
                {
                    return false;
                }

                if (DateFile.instance.cricketDate == null)
                {
                    return false;
                }

                if (color > 0 && !DateFile.instance.cricketDate.ContainsKey(color))
                {
                    return false;
                }
                if (part > 0 && !DateFile.instance.cricketDate.ContainsKey(part))
                {
                    return false;
                }

                return true;
            }
            catch (Exception e)
            {
                Main.Log("High-level spot item check failed for " + text + ": " + e.Message);
                return false;
            }
        }
    }
}
