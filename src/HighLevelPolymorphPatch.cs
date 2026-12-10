using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using Harmony12;

namespace CricketReveal
{
    /// <summary>
    /// GetQuquButton's high-level branch normally reads the non-cricket pool [101].
    /// Replace that GetItem call with a normal GetQuqu, but first give the spot a
    /// valid one-pin color/part. Otherwise the high-level spot has 0/0 color/part
    /// and GetQuqu produces the generic 0/0 "促织".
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
                MethodInfo helper = typeof(Patch_DisableHighLevelPolymorph).GetMethod(
                    "CallHighLevelGetQuqu",
                    BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);

                if (helper == null)
                {
                    Main.Log("High-level transpiler: CallHighLevelGetQuqu not found.");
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

                    list.RemoveRange(i - 8, 10);
                    list.InsertRange(i - 8, new[]
                    {
                        new CodeInstruction(OpCodes.Ldarg_0),
                        new CodeInstruction(OpCodes.Ldarg_1),
                        new CodeInstruction(OpCodes.Call, helper)
                    });

                    Main.Log("High-level transpiler: replaced non-cricket GetItem with GetQuqu helper.");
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

        public static void CallHighLevelGetQuqu(GetQuquWindow window, int index)
        {
            try
            {
                if (window != null && window.cricketDate != null)
                {
                    int[] data;
                    if (window.cricketDate.TryGetValue(index, out data) && data != null && data.Length > 2)
                    {
                        if (data[1] == 0 || data[2] == 0)
                        {
                            int color;
                            int part;
                            if (TryPickHighGrade(out color, out part))
                            {
                                data[1] = color;
                                data[2] = part;
                                Main.Log("High-level: set one-pin color/part " + color + "/" + part);
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Main.Log("High-level color/part setup failed: " + e.Message);
            }

            try
            {
                MethodInfo getQuqu = typeof(GetQuquWindow).GetMethod(
                    "GetQuqu",
                    BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                if (getQuqu != null)
                {
                    getQuqu.Invoke(window, new object[] { index });
                }
                else
                {
                    Main.Log("High-level: GetQuqu method not found.");
                }
            }
            catch (Exception e)
            {
                Main.Log("High-level GetQuqu invoke failed: " + e);
            }
        }

        private static bool TryPickHighGrade(out int colorId, out int partId)
        {
            colorId = 0;
            partId = 0;
            int bestColor = 0;
            int bestPart = 0;

            Dictionary<int, Dictionary<int, string>> cd = DateFile.instance != null ? DateFile.instance.cricketDate : null;
            if (cd == null)
            {
                return false;
            }

            foreach (KeyValuePair<int, Dictionary<int, string>> pair in cd)
            {
                Dictionary<int, string> row = pair.Value;
                if (row == null)
                {
                    continue;
                }

                string gradeText;
                string rankText;
                if (!row.TryGetValue(1, out gradeText) || !row.TryGetValue(2, out rankText))
                {
                    continue;
                }

                int grade;
                int rank;
                if (!int.TryParse(gradeText, out grade) || !int.TryParse(rankText, out rank))
                {
                    continue;
                }

                if (rank == 1 && grade > bestColor)
                {
                    bestColor = grade;
                    colorId = pair.Key;
                }
                else if (rank == 2 && grade > bestPart)
                {
                    bestPart = grade;
                    partId = pair.Key;
                }
            }

            return colorId > 0 && partId > 0;
        }
    }
}
