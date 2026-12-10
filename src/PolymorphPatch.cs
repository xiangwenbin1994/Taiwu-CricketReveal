using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using Harmony12;

namespace CricketReveal
{
    /// <summary>
    /// In GetQuquWindow.GetQuqu the game rolls:
    ///     Random.Range(0, 100) < 10
    /// and then replaces the caught cricket with a random non-cricket.
    /// Replace the 10 with a runtime value (0 when the toggle is on).
    /// </summary>
    [HarmonyPatch(typeof(GetQuquWindow), "GetQuqu")]
    internal static class Patch_DisablePolymorph
    {
        [HarmonyTranspiler]
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            List<CodeInstruction> list = new List<CodeInstruction>(instructions);
            try
            {
                MethodInfo chance = typeof(Patch_DisablePolymorph).GetMethod(
                    "PolymorphChance",
                    BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);

                for (int i = 0; i + 2 < list.Count; i++)
                {
                    CodeInstruction call = list[i];
                    CodeInstruction constant = list[i + 1];
                    CodeInstruction compare = list[i + 2];

                    MethodInfo method = call.operand as MethodInfo;
                    if (call.opcode != OpCodes.Call || method == null)
                    {
                        continue;
                    }

                    if (method.DeclaringType != typeof(UnityEngine.Random) || method.Name != "Range")
                    {
                        continue;
                    }

                    ParameterInfo[] parameters = method.GetParameters();
                    if (parameters.Length != 2
                        || parameters[0].ParameterType != typeof(int)
                        || parameters[1].ParameterType != typeof(int))
                    {
                        continue;
                    }

                    if (constant.opcode != OpCodes.Ldc_I4_S
                        || Convert.ToInt32(constant.operand) != 10
                        || compare.opcode != OpCodes.Clt)
                    {
                        continue;
                    }

                    list[i + 1] = new CodeInstruction(OpCodes.Call, chance);
                    Main.Log("Polymorph transpiler: threshold hook installed.");
                    return list;
                }

                Main.Log("Polymorph transpiler: pattern not found; toggle will not affect GetQuqu.");
            }
            catch (Exception e)
            {
                Main.Log("Polymorph transpiler failed: " + e);
            }

            return list;
        }

        public static int PolymorphChance()
        {
            return CricketData.PolymorphThreshold(Config.DisablePolymorph);
        }
    }
}
