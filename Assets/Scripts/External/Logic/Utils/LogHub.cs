using System;

namespace GameCore
{
    internal static class LogHub
    {
        internal static event Action<string> OnGotLog;

        internal static void RegisterLog(string log)
        {
            OnGotLog?.Invoke(log);
        }
    }
}
