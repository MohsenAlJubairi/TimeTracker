using System;
using System.Runtime.InteropServices;
using System.Text;

namespace TimeTrackerApp
{
    public class clsNativeMethods
    {
    
        // الثوابت الخاصة بحدث تغيير النافذة النشطة
        public const uint EVENT_SYSTEM_FOREGROUND = 3;
        public const uint WINEVENT_OUTOFCONTEXT = 0;

        // تعريف المندوب (Delegate) الذي سيتم استدعاؤه عند حدوث الحدث
        public delegate void WinEventDelegate(
            IntPtr hWinEventHook,
            uint eventType,
            IntPtr hwnd,
            int idObject,
            int idChild,
            uint dwEventThread,
            uint dwmsEventTime);

        // دالة لتركيب الخطاف (Hook) للاستماع لأحداث الويندوز
        [DllImport("user32.dll", SetLastError = true)]
        public static extern IntPtr SetWinEventHook(
            uint eventMin,
            uint eventMax,
            IntPtr hmodWinEventProc,
            WinEventDelegate lpfnWinEventProc,
            uint idProcess,
            uint idThread,
            uint dwFlags);

        // دالة لإزالة الخطاف عند إغلاق البرنامج
        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool UnhookWinEvent(IntPtr hWinEventHook);

        // دالة لجلب مقبض (Handle) النافذة النشطة حالياً
        [DllImport("user32.dll")]
        public static extern IntPtr GetForegroundWindow();

        // دالة لجلب معرف العملية (Process ID) المرتبط بالنافذة
        [DllImport("user32.dll", SetLastError = true)]
        public static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        // دالة (اختيارية) لجلب عنوان النافذة (Window Title) إذا كنت تود تسجيله
        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        public static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);

        // API لجلب مسار الـ exe بأمان دون أخطاء صلاحيات (Access Denied)
        public const uint PROCESS_QUERY_LIMITED_INFORMATION = 0x1000;

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern IntPtr OpenProcess(uint processAccess, bool bInheritHandle, int processId);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool CloseHandle(IntPtr hObject);

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        public static extern bool QueryFullProcessImageName(IntPtr hProcess, uint dwFlags, StringBuilder lpExeName, ref uint lpdwSize);
    }
}