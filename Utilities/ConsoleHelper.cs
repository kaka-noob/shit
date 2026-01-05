using System;
using System.Runtime.InteropServices;

namespace InnkrDiagPortal.Utilities
{
    public static class ConsoleHelper
    {
        [DllImport("kernel32.dll")]
        private static extern bool AllocConsole();

        [DllImport("kernel32.dll")]
        private static extern bool FreeConsole();

        [DllImport("user32.dll")]
        private static extern IntPtr GetSystemMenu(IntPtr hWnd, bool bRevert);

        [DllImport("user32.dll")]
        private static extern bool EnableMenuItem(IntPtr hMenu, uint uIDEnableItem, uint uEnable);

        private const uint SC_CLOSE = 0xF060;
        private const uint MF_GRAYED = 0x00000001;

        private static bool _consoleAllocated = false;

        public static void ShowConsole()
        {
            if (!_consoleAllocated)
            {
                AllocConsole();
                _consoleAllocated = true;

                // 禁用控制台关闭按钮
                var handle = GetConsoleWindow();
                if (handle != IntPtr.Zero)
                {
                    IntPtr hMenu = GetSystemMenu(handle, false);
                    EnableMenuItem(hMenu, SC_CLOSE, MF_GRAYED);
                }
            }
        }

        public static void HideConsole()
        {
            if (_consoleAllocated)
            {
                FreeConsole();
                _consoleAllocated = false;
            }
        }

        [DllImport("kernel32.dll")]
        private static extern IntPtr GetConsoleWindow();
    }
}
