using Dreamteck.Splines.Primitives;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class MyCustomLogs
{
    private static bool showLogs = true;

    public static bool ShowLogs
    {
        get { return showLogs; }
        set { showLogs = value; }

    }

    public static void Write(string str)
    {
        if (!showLogs) return;

        Debug.Log(str);
    }
    public static void WriteError(string str)
    {
        if (!showLogs) return;

        Debug.LogError(str);
    }
    public static void WriteWarning(string str)
    {
        if (!showLogs) return;

        Debug.LogWarning(str);
    }
    public static void DrawLine(Vector3 start, Vector3 end, Color color, float duration = 0.1f)
    {
        if (!showLogs) return;

        Debug.DrawLine(start, end, color, duration);
    }
}
