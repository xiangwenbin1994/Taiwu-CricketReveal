using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using Harmony12;

namespace CricketReveal
{
    /// <summary>
    /// GetQuquButton's high-level branch reads the non-cricket pool [101]:
    ///     itemId = int.Parse(items[Random.Range(0, items.Length)]);
    ///     DateFile.instance.GetItem(MianActorID, itemId, 1, 1, 0, 0);
    /// Prefixes did not fire in the tested build, so replace the whole GetItem
    /// sequence with the normal private GetQuqu(index) call at IL level.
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
                MethodInfo getQuqu = typeof(GetQuquWindow).GetMethod(
                    "GetQuqu",
                    BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

                if (getQuqu == null)
                {
                    Main.Log("High-level transpiler: GetQuqu method not found.");
                    return list;
                }

                for (int i = 0; i < list.Count; i++)
                {
                    if (list[i].opcode != OpCodes.Callvirt)
                    {
                        continue;
                    }

                    MethodInfo itemCall = list[i].operand as MethodInfo;
                    if (itemCall == null || itemCall.DeclaringType != typeof(DateFile) || itemCall.Name != "GetItem")
                    {
                        continue;
                    }

                    ParameterInfo[] parameters = itemCall.GetParameters();
                    if (parameters.Length != 6 || parameters[0].ParameterType != typeof(int))
                    {
                        continue;
                    }

                    // Expected stack setup:
                    //   ldsfld DateFile.instance
                    //   ldsfld DateFile.instance
                    //   callvirt MianActorID
                    //   ldloc (V_5)
                    //   ldc.i4.1
                    //   ldc.i4.1
                    //   ldc.i4.0
                    //   ldc.i4.0
                    //   callvirt GetItem
                    //   pop
                    if (i - 8 < 0 || i + 1 >= list.Count || list[i + 1].opcode != OpCodes.Pop)
                    {
                        continue;
                    }

                    if (list[i - 8].opcode != OpCodes.Ldsfld || list[i - 7].opcode != OpCodes.Ldsfld)
                    {
                        continue;
                    }

                    MethodInfo mianActor = list[i - 6].operand as MethodInfo;
                    if (mianActor == null || mianActor.Name != "MianActorID")
                    {
                        continue;
                    }

                    if (list[i - 4].opcode != OpCodes.Ldc_I4_1
                        || list[i - 3].opcode != OpCodes.Ldc_I4_1
                        || list[i - 2].opcode != OpCodes.Ldc_I4_0
                        || list[i - 1].opcode != OpCodes.Ldc_I4_0)
                    {
                        continue;
                    }

                    list.RemoveRange(i - 8, 10); // 8 setup instructions + GetItem + pop
                    list.InsertRange(i - 8, new[]
                    {
                        new CodeInstruction(OpCodes.Ldarg_0),
                        new CodeInstruction(OpCodes.Ldarg_1),
                        new CodeInstruction(OpCodes.Call, getQuqu)
                    });

                    Main.Log("High-level transpiler: replaced non-cricket GetItem with GetQuqu.");
                    return list;
                }

                Main.Log("High-level transpiler: GetItem pattern not found.");
            }
            catch (Exception e)
            {
                Main.Log("High-level transpiler failed: " + e);
            }

            return list;
        }
    }
}
