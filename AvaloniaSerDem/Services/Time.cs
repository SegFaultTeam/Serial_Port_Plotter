using System;

namespace AvaloniaSerDem.Services {
    internal static class Time {
        public static DateTime GetTime() {
            return DateTime.UtcNow;
        }
    }
}
