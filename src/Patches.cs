using System;
using Harmony12;

namespace CricketReveal
{
    [HarmonyPatch(typeof(GetQuquWindow), "SetGetQuquWindow")]
    internal static class Patch_SetGetQuquWindow
    {
        [HarmonyPostfix]
        private static void Postfix(GetQuquWindow __instance)
        {
            try
            {
                if (!Main.Enabled)
                {
                    Labels.HideAll();
                    return;
                }

                Labels.Show(__instance);
            }
            catch (Exception e)
            {
                Main.Log("Patch_SetGetQuquWindow failed: " + e);
            }
        }
    }

    [HarmonyPatch(typeof(GetQuquWindow), "CloseGetQuquWindow")]
    internal static class Patch_CloseGetQuquWindow
    {
        [HarmonyPrefix]
        private static void Prefix()
        {
            try
            {
                Labels.HideAll();
            }
            catch (Exception e)
            {
                Main.Log("Patch_CloseGetQuquWindow failed: " + e);
            }
        }
    }

    [HarmonyPatch(typeof(GetQuquWindow), "OnDisable")]
    internal static class Patch_OnDisable
    {
        [HarmonyPostfix]
        private static void Postfix()
        {
            try
            {
                Labels.HideAll();
            }
            catch (Exception e)
            {
                Main.Log("Patch_OnDisable failed: " + e);
            }
        }
    }
}
