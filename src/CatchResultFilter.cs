using System;
using System.Collections.Generic;
using Harmony12;

namespace CricketReveal
{
    /// <summary>
    /// GetQuqu's 10% branch gives TWO items: the real cricket and a random
    /// non-cricket. The "获得" window shows the last one, so it looks like the
    /// cricket transformed. Mark the catch and filter/rewrite the items at
    /// DateFile.GetItem so only the real cricket remains.
    /// </summary>
    [HarmonyPatch(typeof(GetQuquWindow), "GetQuqu")]
    internal static class Patch_QuquCatchContext
    {
        internal static bool InCatch;
        internal static int RealItemType;

        [HarmonyPrefix]
        private static void Prefix(GetQuquWindow __instance, int index)
        {
            InCatch = false;
            RealItemType = 0;

            if (!Config.DisablePolymorph || __instance == null)
            {
                return;
            }

            try
            {
                int[] data;
                if (__instance.cricketDate == null
                    || !__instance.cricketDate.TryGetValue(index, out data)
                    || data == null
                    || data.Length == 0)
                {
                    return;
                }

                int place = data[0];
                Dictionary<int, string> row;
                if (DateFile.instance.cricketPlaceDate == null
                    || !DateFile.instance.cricketPlaceDate.TryGetValue(place, out row)
                    || row == null)
                {
                    return;
                }

                string text;
                if (!row.TryGetValue(102, out text))
                {
                    return;
                }

                int itemType;
                if (int.TryParse(text, out itemType) && itemType > 0)
                {
                    RealItemType = itemType;
                    InCatch = true;
                }
            }
            catch (Exception e)
            {
                Main.Log("Catch context prefix failed: " + e.Message);
            }
        }

        [HarmonyPostfix]
        private static void Postfix()
        {
            InCatch = false;
            RealItemType = 0;
        }
    }

    [HarmonyPatch(typeof(DateFile), "GetItem", new Type[]
    {
        typeof(int), typeof(List<int[]>), typeof(bool), typeof(int), typeof(int)
    })]
    internal static class Patch_QuquGetItemList
    {
        [HarmonyPrefix]
        private static void Prefix(List<int[]> itemId)
        {
            if (!Patch_QuquCatchContext.InCatch
                || !Config.DisablePolymorph
                || itemId == null
                || Patch_QuquCatchContext.RealItemType == 0)
            {
                return;
            }

            List<int[]> items = itemId;
            try
            {
                int removed = 0;
                for (int i = items.Count - 1; i >= 0; i--)
                {
                    int[] entry = items[i];
                    if (entry == null || entry.Length == 0)
                    {
                        continue;
                    }

                    if (entry[0] != Patch_QuquCatchContext.RealItemType)
                    {
                        items.RemoveAt(i);
                        removed++;
                    }
                }

                if (items.Count == 0)
                {
                    items.Add(new int[] { Patch_QuquCatchContext.RealItemType, 1 });
                }

                Main.Log("Catch filter: list kept type " + Patch_QuquCatchContext.RealItemType + ", removed " + removed);
            }
            catch (Exception e)
            {
                Main.Log("Catch list filter failed: " + e.Message);
            }
        }
    }

    [HarmonyPatch(typeof(DateFile), "GetItem", new Type[]
    {
        typeof(int), typeof(int), typeof(int), typeof(bool), typeof(int), typeof(int)
    })]
    internal static class Patch_QuquGetItemInt
    {
        [HarmonyPrefix]
        private static void Prefix(ref int itemId)
        {
            if (!Patch_QuquCatchContext.InCatch
                || !Config.DisablePolymorph
                || Patch_QuquCatchContext.RealItemType == 0)
            {
                return;
            }

            if (itemId != Patch_QuquCatchContext.RealItemType)
            {
                Main.Log("Catch filter: replace itemId " + itemId + " -> " + Patch_QuquCatchContext.RealItemType);
                itemId = Patch_QuquCatchContext.RealItemType;
            }
        }
    }
}
