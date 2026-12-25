using System;
using System.Runtime.InteropServices;
using System.Collections.Generic;
using Microsoft.Win32;
public static class VirtualDesktopHelper
{
    private static readonly Guid CLSID_VirtualDesktopManager =
        new Guid("aa509086-5ca9-4c25-8f95-589d3c07b48a");

    [ComImport]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    [Guid("a5cd92ff-29be-454c-8d04-d82879fb3f1b")]
    private interface IVirtualDesktopManager
    {
        [PreserveSig]
        int IsWindowOnCurrentVirtualDesktop(IntPtr topLevelWindow, [MarshalAs(UnmanagedType.Bool)] out bool onCurrentDesktop);

        [PreserveSig]
        int GetWindowDesktopId(IntPtr topLevelWindow, out Guid desktopId);

        [PreserveSig]
        int MoveWindowToDesktop(IntPtr topLevelWindow, ref Guid desktopId);
    }

    private static IVirtualDesktopManager _manager;

    private static IVirtualDesktopManager Manager
    {
        get
        {
            if (_manager == null)
            {
                var type = Type.GetTypeFromCLSID(CLSID_VirtualDesktopManager);
                _manager = (IVirtualDesktopManager)Activator.CreateInstance(type);
            }
            return _manager;
        }
    }

    public static bool GetDesktopId(IntPtr hwnd, out Guid desktopId)
    {
        return Manager.GetWindowDesktopId(hwnd, out desktopId) == 0;
    }

    public static bool IsOnCurrentDesktop(IntPtr hwnd)
    {
        if (Manager.IsWindowOnCurrentVirtualDesktop(hwnd, out bool onCurrent) == 0)
            return onCurrent;
        return true;
    }

    public static bool MoveToDesktop(IntPtr hwnd, Guid desktopId)
    {
        return Manager.MoveWindowToDesktop(hwnd, ref desktopId) == 0;
    }
}
public static class DesktopShortcut
{
    [DllImport("user32.dll")]
    private static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, UIntPtr dwExtraInfo);

    private const uint KEYEVENTF_KEYUP = 0x0002;
    private const byte VK_LWIN = 0x5B;
    private const byte VK_CONTROL = 0x11;
    private const byte VK_D = 0x44;
    private const byte VK_LEFT = 0x25;
    private const byte VK_RIGHT = 0x27;

    // 새 가상 데스크톱 생성 (Win + Ctrl + D)
    public static void CreateNewDesktop()
    {
        keybd_event(VK_LWIN, 0, 0, UIntPtr.Zero);
        keybd_event(VK_CONTROL, 0, 0, UIntPtr.Zero);
        keybd_event(VK_D, 0, 0, UIntPtr.Zero);

        keybd_event(VK_D, 0, KEYEVENTF_KEYUP, UIntPtr.Zero);
        keybd_event(VK_CONTROL, 0, KEYEVENTF_KEYUP, UIntPtr.Zero);
        keybd_event(VK_LWIN, 0, KEYEVENTF_KEYUP, UIntPtr.Zero);
    }

    // 좌/우 데스크톱 전환 (Win + Ctrl + Left / Right)
    public static void SwitchDesktop(bool right)
    {
        byte arrow = right ? VK_RIGHT : VK_LEFT;
        keybd_event(VK_LWIN, 0, 0, UIntPtr.Zero);
        keybd_event(VK_CONTROL, 0, 0, UIntPtr.Zero);
        keybd_event(arrow, 0, 0, UIntPtr.Zero);

        keybd_event(arrow, 0, KEYEVENTF_KEYUP, UIntPtr.Zero);
        keybd_event(VK_CONTROL, 0, KEYEVENTF_KEYUP, UIntPtr.Zero);
        keybd_event(VK_LWIN, 0, KEYEVENTF_KEYUP, UIntPtr.Zero);
    }
}

public static class VirtualDesktopRegistry
{
    private static readonly IntPtr HKEY_CURRENT_USER = new IntPtr(unchecked((int)0x80000001));
    private const int KEY_READ = 0x20019;
    private const string KeyPath = @"Software\Microsoft\Windows\CurrentVersion\Explorer\VirtualDesktops";
    private const string ValueName = "VirtualDesktopIDs";

    [DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
    private static extern int RegOpenKeyEx(IntPtr hKey, string subKey, int options, int samDesired, out IntPtr phkResult);

    [DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
    private static extern int RegQueryValueEx(IntPtr hKey, string valueName, IntPtr reserved, out uint type, byte[] data, ref uint size);

    [DllImport("advapi32.dll")]
    private static extern int RegCloseKey(IntPtr hKey);

    public static List<Guid> GetAllDesktopIds()
    {
        var list = new List<Guid>();
        if (RegOpenKeyEx(HKEY_CURRENT_USER, KeyPath, 0, KEY_READ, out IntPtr hKey) != 0)
            return list;

        try
        {
            uint size = 0;
            uint type = 0;
            // 1) 필요한 버퍼 크기 조회
            if (RegQueryValueEx(hKey, ValueName, IntPtr.Zero, out type, null, ref size) == 0 && size >= 16)
            {
                byte[] data = new byte[size];
                // 2) 실제 바이트 배열 읽기
                if (RegQueryValueEx(hKey, ValueName, IntPtr.Zero, out type, data, ref size) == 0)
                {
                    int count = (int)(size / 16);
                    byte[] buffer = new byte[16];
                    for (int i = 0; i < count; i++)
                    {
                        Buffer.BlockCopy(data, i * 16, buffer, 0, 16);
                        list.Add(new Guid(buffer));
                    }
                }
            }
        }
        finally
        {
            RegCloseKey(hKey);
        }

        return list;
    }
}