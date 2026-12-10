using System;
using System.Collections;
using System.Reflection;
using System.Reflection.Emit;
using UnityEngine;

namespace CricketReveal
{
    /// <summary>
    /// UMM panel for CricketReveal. It is attached via reflection because the
    /// decrypted reference assembly does not contain UMM's injected ModEntry type.
    /// </summary>
    internal static class SettingsGUI
    {
        private static bool _attached;
        private static int _attempts;
        private static float _nextRetry;
        private static string _input;

        public static void Attach()
        {
            if (_attached)
            {
                return;
            }

            try
            {
                Type manager = FindType("UnityModManagerNet.UnityModManager");
                if (manager == null)
                {
                    Main.Log("SettingsGUI: UMM manager type not found yet.");
                    return;
                }

                object entry = FindEntry(manager, Main.ModId);
                if (entry == null)
                {
                    Main.Log("SettingsGUI: UMM ModEntry not found yet.");
                    return;
                }

                if (!Hook(entry, "OnGUI", "Draw"))
                {
                    return;
                }

                Hook(entry, "OnSaveGUI", "OnSave");
                _attached = true;
                Main.Log("SettingsGUI attached to UMM entry.");
            }
            catch (Exception e)
            {
                Main.Log("SettingsGUI.Attach failed: " + e);
            }
        }

        public static void Update()
        {
            if (_attached)
            {
                return;
            }

            if (Time.realtimeSinceStartup < _nextRetry)
            {
                return;
            }

            _nextRetry = Time.realtimeSinceStartup + 1f;
            if (_attempts++ > 15)
            {
                return;
            }

            Attach();
        }

        public static void Draw()
        {
            try
            {
                GUILayout.BeginVertical();
                GUILayout.Label("隐藏福缘（getQuquTrun，全局）");

                if (CricketLuck.IsAvailable)
                {
                    int current = CricketLuck.Get();
                    if (_input == null)
                    {
                        _input = current >= 0 ? current.ToString() : string.Empty;
                    }

                    GUILayout.Label("当前值：" + current + "    有效福缘：" + CricketLuck.GetEffective());

                    GUILayout.BeginHorizontal();
                    _input = GUILayout.TextField(_input, GUILayout.Width(100f));

                    if (GUILayout.Button("读取当前值", GUILayout.Width(100f)))
                    {
                        _input = current >= 0 ? current.ToString() : string.Empty;
                    }

                    if (GUILayout.Button("应用", GUILayout.Width(60f)))
                    {
                        Apply(current);
                    }

                    if (GUILayout.Button("恢复 50", GUILayout.Width(80f)))
                    {
                        if (CricketLuck.Set(CricketLuck.Default))
                        {
                            _input = CricketLuck.Default.ToString();
                            Main.Log("getQuquTrun reset to " + CricketLuck.Default);
                        }
                    }

                    GUILayout.EndHorizontal();
                    GUILayout.Label("值越高，高品/促织王概率越高；这是全局值，不是人物属性。");
                }
                else
                {
                    GUILayout.Label("存档未载入，或未找到 DateFile.getQuquTrun。");
                }

                bool disable = GUILayout.Toggle(Config.DisablePolymorph, "禁止促织王变身（三尾/纺织娘）");
                if (disable != Config.DisablePolymorph)
                {
                    Config.DisablePolymorph = disable;
                    Config.Save();
                    Main.Log("disablePolymorph=" + disable);
                }

                GUILayout.EndVertical();
            }
            catch (Exception e)
            {
                Main.Log("SettingsGUI.Draw failed: " + e.Message);
            }
        }

        public static void OnSave()
        {
            Config.Save();
        }

        private static void Apply(int current)
        {
            int value;
            if (!int.TryParse(_input, out value))
            {
                Main.Log("SettingsGUI: invalid getQuquTrun input: " + (_input ?? string.Empty));
                _input = current >= 0 ? current.ToString() : string.Empty;
                return;
            }

            value = Math.Max(0, Math.Min(10000, value));
            if (CricketLuck.Set(value))
            {
                _input = value.ToString();
                Main.Log("getQuquTrun set to " + value);
            }
            else
            {
                _input = current >= 0 ? current.ToString() : string.Empty;
            }
        }

        private static Type FindType(string fullName)
        {
            foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                try
                {
                    Type type = assembly.GetType(fullName, false);
                    if (type != null)
                    {
                        return type;
                    }
                }
                catch
                {
                    // ignored
                }
            }

            return null;
        }

        private static object FindEntry(Type manager, string id)
        {
            foreach (FieldInfo field in manager.GetFields(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))
            {
                object value;
                try
                {
                    value = field.GetValue(null);
                }
                catch
                {
                    continue;
                }

                if (value == null)
                {
                    continue;
                }

                IDictionary dictionary = value as IDictionary;
                if (dictionary != null)
                {
                    foreach (DictionaryEntry item in dictionary)
                    {
                        object found = Match(item.Value, id);
                        if (found != null)
                        {
                            return found;
                        }
                    }
                    continue;
                }

                IEnumerable enumerable = value as IEnumerable;
                if (enumerable == null)
                {
                    continue;
                }

                foreach (object item in enumerable)
                {
                    object found = Match(item, id);
                    if (found != null)
                    {
                        return found;
                    }
                }
            }

            return null;
        }

        private static object Match(object item, string id)
        {
            if (item == null || item.GetType().Name != "ModEntry")
            {
                return null;
            }

            Type type = item.GetType();
            object info = GetMember(type, item, "Info");
            if (info == null)
            {
                return null;
            }

            object idValue = GetMember(info.GetType(), info, "Id");
            string text = idValue as string;
            return string.Equals(text, id, StringComparison.Ordinal) ? item : null;
        }

        private static object GetMember(Type type, object instance, string name)
        {
            FieldInfo field = type.GetField(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            if (field != null)
            {
                return field.GetValue(instance);
            }

            PropertyInfo property = type.GetProperty(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            return property != null ? property.GetValue(instance, null) : null;
        }

        private static bool Hook(object entry, string fieldName, string methodName)
        {
            FieldInfo field = entry.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            if (field == null)
            {
                Main.Log("SettingsGUI: UMM field not found: " + fieldName);
                return false;
            }

            MethodInfo invoke = field.FieldType.GetMethod("Invoke");
            if (invoke == null)
            {
                Main.Log("SettingsGUI: field is not a delegate: " + fieldName);
                return false;
            }

            ParameterInfo[] parameters = invoke.GetParameters();
            Type[] parameterTypes = new Type[parameters.Length];
            for (int i = 0; i < parameters.Length; i++)
            {
                parameterTypes[i] = parameters[i].ParameterType;
            }

            MethodInfo target = typeof(SettingsGUI).GetMethod(methodName, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            if (target == null)
            {
                Main.Log("SettingsGUI: method not found: " + methodName);
                return false;
            }

            DynamicMethod dynamicMethod = new DynamicMethod(
                "CricketReveal_" + fieldName,
                typeof(void),
                parameterTypes,
                typeof(SettingsGUI).Module,
                true);

            ILGenerator il = dynamicMethod.GetILGenerator();
            il.Emit(OpCodes.Call, target);
            il.Emit(OpCodes.Ret);

            Delegate action = dynamicMethod.CreateDelegate(field.FieldType);
            field.SetValue(entry, action);
            return true;
        }
    }
}
