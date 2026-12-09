using System;
using System.Collections.Generic;
using CricketReveal;
using UnityEngine;

internal static class CricketDataTests
{
    private static int _failures;

    public static int Main()
    {
        Dictionary<int, Dictionary<int, string>> cd = new Dictionary<int, Dictionary<int, string>>();
        cd[1] = new Dictionary<int, string> { { 0, "青|头" }, { 1, "1" }, { 2, "1" } };
        cd[2] = new Dictionary<int, string> { { 0, "大牙" }, { 1, "3" }, { 2, "2" } };
        cd[3] = new Dictionary<int, string> { { 0, "紫|翅" }, { 1, "2" }, { 2, "5" } };
        cd[4] = new Dictionary<int, string> { { 0, "无竖线" }, { 1, "4" }, { 2, "0" } };

        Check(CricketData.GetName(cd, 1, 2) == "大牙头", "part priority -> partName + colorSuffix");
        Check(CricketData.GetName(cd, 3, 2) == "紫大牙", "color priority -> colorPrefix + partName");
        Check(CricketData.GetName(cd, 1, 0) == "青|头", "no part -> raw color name");
        Check(CricketData.GetName(cd, 4, 2) == "大牙无竖线", "color name without pipe is handled");
        Check(CricketData.GetName(cd, 99, 0) == null, "missing color -> null");
        Check(CricketData.GetName(cd, 1, 99) == "青|头", "missing part -> color fallback");

        Check(CricketData.GetGrade(cd, 1, 2) == 3, "grade = max(color, part)");
        Check(CricketData.GetGrade(cd, 1, 0) == 1, "grade = color when part is 0");
        Check(CricketData.GetGrade(cd, 3, 2) == 3, "grade max for color 2 / part 3");
        Check(CricketData.GetGrade(cd, 99, 99) == 0, "missing ids -> grade 0");

        Check(CricketData.GetGradeName(1) == "一品", "grade name 1");
        Check(CricketData.GetGradeName(9) == "九品", "grade name 9");
        Check(CricketData.GetGradeName(0) == "未知", "grade name invalid");

        Color red = CricketData.GetGradeColor(1);
        Check(red.r > 0.99f && red.g < 0.01f && red.b < 0.01f && red.a > 0.99f, "grade 1 is red");

        Color nine = CricketData.GetGradeColor(9);
        Check(nine.a > 0.50f && nine.a < 0.60f, "grade 9 is transparent gray");

        Color invalid = CricketData.GetGradeColor(99);
        Check(Math.Abs(invalid.a - nine.a) < 0.001f, "invalid grade falls back to grade 9 color");

        Check(CricketData.EmptyColor.a > 0.30f && CricketData.EmptyColor.a < 0.40f, "empty color is dim gray");

        if (_failures == 0)
        {
            Console.WriteLine("All CricketData tests passed.");
            return 0;
        }

        Console.WriteLine(_failures + " test(s) failed.");
        return 1;
    }

    private static void Check(bool condition, string message)
    {
        if (condition)
        {
            Console.WriteLine("ok: " + message);
        }
        else
        {
            _failures++;
            Console.WriteLine("FAIL: " + message);
        }
    }
}
