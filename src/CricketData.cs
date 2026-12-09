using System;
using System.Collections.Generic;
using UnityEngine;

namespace CricketReveal
{
    /// <summary>
    /// Pure helpers for cricket name / grade / grade color.
    /// No DateFile dependency so it can be unit-tested with synthetic data.
    /// </summary>
    internal static class CricketData
    {
        public static readonly Color EmptyColor = new Color32(128, 128, 128, 90);

        /// <summary>
        /// Replicates DateFile.GetItemDate(itemId, 0) for a cricket item.
        /// Returns null when the color id is missing.
        /// </summary>
        public static string GetName(Dictionary<int, Dictionary<int, string>> cd, int colorId, int partId)
        {
            if (cd == null || colorId <= 0 || !cd.ContainsKey(colorId))
            {
                return null;
            }

            string colorName = Get(cd, colorId, 0);
            if (string.IsNullOrEmpty(colorName))
            {
                return null;
            }

            if (partId <= 0 || !cd.ContainsKey(partId))
            {
                return colorName;
            }

            string partName = Get(cd, partId, 0);
            if (string.IsNullOrEmpty(partName))
            {
                return colorName;
            }

            int colorRank = ParseInt(Get(cd, colorId, 2));
            int partRank = ParseInt(Get(cd, partId, 2));

            string[] colorParts = colorName.Split('|');
            string colorPrefix = colorParts.Length > 0 ? colorParts[0] : colorName;
            string colorSuffix = colorParts.Length > 1 ? colorParts[1] : colorName;

            if (colorRank < partRank)
            {
                return partName + colorSuffix;
            }

            return colorPrefix + partName;
        }

        /// <summary>
        /// Grade = max(color level, part level), matching DateFile.GetItemDate(itemId, 8).
        /// Returns 0 when neither side has data.
        /// </summary>
        public static int GetGrade(Dictionary<int, Dictionary<int, string>> cd, int colorId, int partId)
        {
            int grade = 0;
            if (cd != null && colorId > 0)
            {
                grade = Math.Max(grade, ParseInt(Get(cd, colorId, 1)));
            }
            if (cd != null && partId > 0)
            {
                grade = Math.Max(grade, ParseInt(Get(cd, partId, 1)));
            }
            return grade;
        }

        public static string GetGradeName(int grade)
        {
            switch (grade)
            {
                case 1: return "一品";
                case 2: return "二品";
                case 3: return "三品";
                case 4: return "四品";
                case 5: return "五品";
                case 6: return "六品";
                case 7: return "七品";
                case 8: return "八品";
                case 9: return "九品";
                default: return "未知";
            }
        }

        public static Color GetGradeColor(int grade)
        {
            switch (grade)
            {
                case 1: return new Color32(255, 0, 0, 255);       // 红
                case 2: return new Color32(255, 140, 0, 255);     // 橙
                case 3: return new Color32(255, 215, 0, 255);     // 金
                case 4: return new Color32(160, 32, 240, 255);    // 紫
                case 5: return new Color32(30, 60, 220, 255);     // 深蓝
                case 6: return new Color32(102, 204, 255, 255);   // 淡蓝
                case 7: return new Color32(102, 204, 68, 255);    // 青草绿
                case 8: return new Color32(255, 255, 255, 255);   // 白
                case 9: return new Color32(160, 160, 160, 140);   // 透明灰
                default: return new Color32(160, 160, 160, 140);
            }
        }

        private static string Get(Dictionary<int, Dictionary<int, string>> cd, int id, int key)
        {
            if (cd == null)
            {
                return null;
            }

            Dictionary<int, string> row;
            if (!cd.TryGetValue(id, out row) || row == null)
            {
                return null;
            }

            string value;
            return row.TryGetValue(key, out value) ? value : null;
        }

        private static int ParseInt(string value)
        {
            int result;
            return int.TryParse(value, out result) ? result : 0;
        }
    }
}
