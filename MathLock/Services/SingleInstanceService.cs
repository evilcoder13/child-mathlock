using System.Runtime.InteropServices;

namespace MathLock.Services;

public static class SingleInstanceService
{
    public const int WM_USER = 0x0400;
    public const int WM_TRIGGER_LOCK = WM_USER + 101;
    public const int WM_TRIGGER_SETTINGS = WM_USER + 102;

    [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
    public static extern IntPtr FindWindow(string? lpClassName, string? lpWindowName);

    [DllImport("user32.dll", SetLastError = true)]
    public static extern bool PostMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

    public static bool NotifyRunningTray(uint message)
    {
        try
        {
            IntPtr hWnd = FindWindow(null, "MathLock_SessionListener");
            if (hWnd != IntPtr.Zero)
            {
                PostMessage(hWnd, message, IntPtr.Zero, IntPtr.Zero);
                Logger.Log($"Notified existing tray process via window message 0x{message:X}");
                return true;
            }
        }
        catch (Exception ex)
        {
            Logger.Log($"Error notifying running tray: {ex}");
        }

        return false;
    }
}
