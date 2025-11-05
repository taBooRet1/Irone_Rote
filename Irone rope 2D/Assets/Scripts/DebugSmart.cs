using System.Collections.Generic;
using UnityEngine;

public static class DebugSmart
{
    private static Dictionary<object, string> lastMessages = new Dictionary<object, string>();
    public static void Log(object sendler, string msg)
    {
        if (!lastMessages.TryGetValue(sendler, out string lastMsg) || lastMsg != msg)
        {
            Debug.Log(msg);
            lastMessages[sendler] = msg;
        }
    }
}
