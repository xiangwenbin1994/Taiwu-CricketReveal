using System;
using System.Collections;
using System.Reflection;

namespace CricketReveal
{
    /// <summary>
    /// Reads/writes the global DateFile.getQuquTrun value used by
    /// GetQuquWindow.SetGetQuquWindow to decide the high-grade cricket chance.
    /// </summary>
    internal static class CricketLuck
    {
        private const string FieldName = "getQuquTrun";
        private const int MinValue = 0;
        private const int MaxValue = 10000;
        private const int ResetValue = 50;

        private static FieldInfo _field;
        private static bool _fieldLooked;

        public static int Default
        {
            get { return ResetValue; }
        }

        public static bool IsAvailable
        {
            get { return DateFile.instance != null && GetField() != null; }
        }

        public static int Get()
        {
            FieldInfo field = GetField();
            if (field == null || DateFile.instance == null)
            {
                return -1;
            }

            try
            {
                object value = field.GetValue(DateFile.instance);
                return value == null ? -1 : Convert.ToInt32(value);
            }
            catch (Exception e)
            {
                Main.Log("CricketLuck.Get failed: " + e.Message);
                return -1;
            }
        }

        public static bool Set(int value)
        {
            FieldInfo field = GetField();
            if (field == null || DateFile.instance == null)
            {
                return false;
            }

            try
            {
                int clamped = Math.Max(MinValue, Math.Min(MaxValue, value));
                field.SetValue(DateFile.instance, clamped);
                return true;
            }
            catch (Exception e)
            {
                Main.Log("CricketLuck.Set failed: " + e.Message);
                return false;
            }
        }

        /// <summary>
        /// getQuquTrun - 50 + storyBuffs[-7] - storyDebuffs[-7]
        /// (the value multiplied by cricketDate[colorId][8] by the game).
        /// </summary>
        public static int GetEffective()
        {
            int value = Get();
            if (value < 0)
            {
                return 0;
            }

            int buff = GetDictValue("storyBuffs", -7);
            int debuff = GetDictValue("storyDebuffs", -7);
            return value - ResetValue + buff - debuff;
        }

        private static int GetDictValue(string fieldName, int key)
        {
            try
            {
                FieldInfo field = typeof(DateFile).GetField(fieldName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                if (field == null || DateFile.instance == null)
                {
                    return 0;
                }

                IDictionary dictionary = field.GetValue(DateFile.instance) as IDictionary;
                if (dictionary == null || !dictionary.Contains(key))
                {
                    return 0;
                }

                return Convert.ToInt32(dictionary[key]);
            }
            catch
            {
                return 0;
            }
        }

        private static FieldInfo GetField()
        {
            if (!_fieldLooked)
            {
                _fieldLooked = true;
                try
                {
                    _field = typeof(DateFile).GetField(FieldName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                    if (_field == null)
                    {
                        Main.Log("CricketLuck: DateFile." + FieldName + " not found.");
                    }
                }
                catch (Exception e)
                {
                    Main.Log("CricketLuck: field lookup failed: " + e.Message);
                }
            }

            return _field;
        }
    }
}
