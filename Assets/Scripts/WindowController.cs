using UnityEngine;
using System;
using System.Runtime.InteropServices;
using Debug = UnityEngine.Debug;
using System.Text;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
public static class Win32
{
    [DllImport("user32.dll")]
    public static extern IntPtr GetForegroundWindow();

    public const uint SWP_NOSIZE   = 0x0001; // 크기 변경 무시
    public const uint SWP_NOMOVE   = 0x0002; // 위치 변경 무시
    public const uint SWP_NOZORDER = 0x0004; // Z-순서(앞/뒤) 유지
    public const uint SWP_NOACTIVATE = 0x0010; // 포커스 뺏지 않음
    public const int HWND_TOP = 0;
    public const int HWND_BOTTOM = 1;
    public const int HWND_TOPMOST = -1;
    public const int HWND_NOTOPMOST = -2;
    public const int SW_HIDE = 0;
    public const int SW_MINIMIZE = 6;
    public const int SW_FORCEMINIMIZE = 11;

    [DllImport("user32.dll")]
    public static extern IntPtr GetActiveWindow();
    [DllImport("user32.dll", SetLastError = true)]
    public static extern bool SetWindowPos(
        IntPtr hWnd,
        IntPtr hWndInsertAfter,
        int X,
        int Y,
        int cx,
        int cy,
        uint uFlags
    );
    [DllImport("user32.dll")]
    public static extern uint GetWindowThreadProcessId(
        IntPtr hWnd,
        out uint processId
    );

    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    public static extern IntPtr CreateWindowEx(
        uint dwExStyle,
        string lpClassName,
        string lpWindowName,
        uint dwStyle,
        int x, int y,
        int width, int height,
        IntPtr hWndParent,
        IntPtr hMenu,
        IntPtr hInstance,
        IntPtr lpParam
    );
    public delegate IntPtr WndProc(
        IntPtr hwnd,
        uint msg,
        IntPtr wParam,
        IntPtr lParam
    );

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    public struct WNDCLASSEX
    {
        public uint cbSize;
        public uint style;
        public IntPtr lpfnWndProc;
        public int cbClsExtra;
        public int cbWndExtra;
        public IntPtr hInstance;
        public IntPtr hIcon;
        public IntPtr hCursor;
        public IntPtr hbrBackground;
        public string lpszMenuName;
        public string lpszClassName;
        public IntPtr hIconSm;
    }

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    public static extern ushort RegisterClassEx(
        ref WNDCLASSEX lpwcx
    );

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    public static extern IntPtr DefWindowProc(
        IntPtr hwnd,
        uint msg,
        IntPtr wParam,
        IntPtr lParam
    );

    [DllImport("user32.dll")]
    public static extern bool ShowWindow(
        IntPtr hwnd,
        int nCmdShow
    );
    [DllImport("user32.dll")]
    public static extern bool SetForegroundWindow(IntPtr hWnd);

    [DllImport("user32.dll")]
    public static extern bool UpdateWindow(IntPtr hwnd);
    [DllImport("user32.dll", SetLastError = true)]
    public static extern bool DestroyWindow(IntPtr hWnd);

    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    public static extern bool UnregisterClass(string lpClassName, IntPtr hInstance);
    
    public const int GCLP_WNDPROC = -24;
    public const int GCLP_HBRBACKGROUND = -10;
    public const int GCLP_HCURSOR = -12;
    public const int GCLP_HICON = -14;
    public const int GCLP_HMODULE = -16;
    public const int GCL_STYLE = -26;
    public const int GCW_ATOM = -32;

    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    public static extern int GetClassName(
        IntPtr hWnd,
        StringBuilder lpClassName,
        int nMaxCount
    );

    [DllImport("user32.dll", SetLastError = true)]
    public static extern IntPtr GetClassLongPtr(
        IntPtr hWnd,
        int nIndex
    );

    [DllImport("user32.dll", SetLastError = true)]
    public static extern IntPtr SetClassLongPtr(
        IntPtr hWnd,
        int nIndex,
        IntPtr dwNewLong
    );

    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    public static extern bool GetClassInfoEx(
        IntPtr hInstance,
        string lpszClass,
        out WNDCLASSEX lpwcx
    );
    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    public static extern IntPtr FindWindowEx(
        IntPtr hwndParent,
        IntPtr hwndChildAfter,
        string lpszClass,
        string lpszWindow
    );
    [StructLayout(LayoutKind.Sequential)]
    public struct RECT
    {
        public int left;
        public int top;
        public int right;
        public int bottom;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct MONITORINFO
    {
        public uint cbSize;
        public RECT rcMonitor; // 전체 모니터 영역 (좌상단 ~ 우하단)
        public RECT rcWork;    // 작업 표시줄 제외한 영역
        public uint dwFlags;
    }

    public const uint MONITOR_DEFAULTTOPRIMARY = 1;
    public const uint MONITOR_DEFAULTTONEAREST = 2;

    [DllImport("user32.dll")]
    public static extern IntPtr MonitorFromWindow(IntPtr hwnd, uint dwFlags);

    [DllImport("user32.dll", SetLastError = true)]
    public static extern bool GetMonitorInfo(IntPtr hMonitor, ref MONITORINFO lpmi);
    public const int DWMWA_EXTENDED_FRAME_BOUNDS = 9;

    [DllImport("user32.dll", SetLastError = true)]
    public static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

    [DllImport("dwmapi.dll")]
    public static extern int DwmGetWindowAttribute(
        IntPtr hwnd,
        int dwAttribute,
        out RECT pvAttribute,
        int cbAttribute
    );
    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    public static extern bool SetWindowText(IntPtr hWnd, string lpString);
    [DllImport("user32.dll", SetLastError = true)]
    public static extern bool GetClientRect(IntPtr hWnd, out RECT lpRect);
}
public struct WM
{
    // 1. 창 생명주기 (생성 / 닫기 / 파괴)
    public const uint CREATE = 0x0001;
    public const uint DESTROY = 0x0002;
    public const uint CLOSE = 0x0010;
    public const uint QUIT = 0x0012;
    public const uint NCDESTROY = 0x0082;

    // 2. 위치 / 크기 / 표시 상태
    public const uint MOVE = 0x0003;
    public const uint SIZE = 0x0005;
    public const uint SHOWWINDOW = 0x0018;
    public const uint GETMINMAXINFO = 0x0024;
    public const uint WINDOWPOSCHANGING = 0x0046;
    public const uint WINDOWPOSCHANGED = 0x0047;
    public const uint MOVING = 0x0216;
    public const uint SIZING = 0x0214;

    // 3. 그리기 / 렌더링
    public const uint PAINT = 0x000F;
    public const uint ERASEBKGND = 0x0014;
    public const uint NCPAINT = 0x0085;

    // 4. 포커스 / 활성화
    public const uint ACTIVATE = 0x0006;
    public const uint SETFOCUS = 0x0007;
    public const uint KILLFOCUS = 0x0008;
    public const uint ACTIVATEAPP = 0x001C;

    // 5. 마우스 입력
    public const uint MOUSEMOVE = 0x0200;
    public const uint LBUTTONDOWN = 0x0201;
    public const uint LBUTTONUP = 0x0202;
    public const uint LBUTTONDBLCLK = 0x0203;
    public const uint RBUTTONDOWN = 0x0204;
    public const uint RBUTTONUP = 0x0205;
    public const uint MBUTTONDOWN = 0x0207;
    public const uint MBUTTONUP = 0x0208;
    public const uint MOUSEWHEEL = 0x020A;
    public const uint SETCURSOR = 0x0020;

    // 6. 키보드 입력
    public const uint KEYDOWN = 0x0100;
    public const uint KEYUP = 0x0101;
    public const uint CHAR = 0x0102;
    public const uint SYSKEYDOWN = 0x0104;
    public const uint SYSKEYUP = 0x0105;

    // 7. 시스템 / 기타
    public const uint COMMAND = 0x0111;
    public const uint SYSCOMMAND = 0x0112;
    public const uint TIMER = 0x0113;
    public const uint NCHITTEST = 0x0084;
    public const uint USER = 0x0400;
}
public static class VK
{
    public const int LEFT  = 0x25;
    public const int UP    = 0x26;
    public const int RIGHT = 0x27;
    public const int DOWN  = 0x28;
    public const int SPACE = 0x20;
    public const int A     = 0x41;
    public const int D     = 0x44;
    public const int S     = 0x53;
    public const int W     = 0x57;
    public const int RETURN = 0x0D; // Enter
}
[Serializable]
public class SubWindow
{
    public IntPtr hwnd;
    [SerializeField] public CameraRenderer cameraRenderer;

    // 정규화된 마우스 좌표 (0~1, 좌하단 원점)
    public Vector2 mouseViewportPos;
    public bool isLeftDown;
    public bool leftClicked;
    public bool isRightDown;
    
    public readonly Queue<char> charQueue = new Queue<char>();
} 
[NoAutoStaticsCleanup]
public static class WindowController
{
    private static string classname = "PlatformerPuzzle";
    // private static IntPtr mainWindow;
    // private static int gamepid = Process.GetCurrentProcess().Id;
    // private static uint mainpid;
    // private static bool isfocused = false;
    private static Win32.WndProc windowproc;
    private static IntPtr hInstance;
    // private static int counter = 0;
    private static uint WS_OVERLAPPEDWINDOW = 0x00CA0000;
    private static uint WS_POPUP = 0x80000000;
    private static int SW_SHOW = 5;
// WindowController 클래스 내부
    private static readonly HashSet<int> pressedKeys = new HashSet<int>();
    private static readonly HashSet<int> framepressedKeys = new HashSet<int>();

    public static bool IsKeyDown(int vk) => pressedKeys.Contains(vk);
    public static bool WasKeyPressed(int vk) => framepressedKeys.Remove(vk);
    public static Dictionary<IntPtr, SubWindow> windows = new Dictionary<IntPtr, SubWindow>();
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Init()
    {
        CreateClass(classname);

        Application.quitting -= CleanAll;
        Application.quitting += CleanAll;
    }
    // void Update()
    // {
    //     mainWindow = GetWindowHandle();
    //     Win32.GetWindowThreadProcessId(mainWindow, out mainpid);
        
    //     isfocused = gamepid == mainpid;
    //     if (isfocused)
    //     {
    //         // Debug.Log(DateTime.Now);
    //     }
    //     // MoveWindow(hwnd, 0,0);
    //     // MoveWindow(hwnd, 0,0,1000+counter,1000,Win32.SWP_NOMOVE);
    //     // counter++;
    // }
    // void OnDestroy()
    // {
    //     CloseWindow(hwnd);
    // }

    

    // private static IntPtr GetWindowHandle()
    // {
    //     return Win32.GetForegroundWindow();
    // }
    private static void CreateClass(string name)
    {
        hInstance = Marshal.GetHINSTANCE(typeof(WindowController).Module);
        windowproc = WindowProcedure;
        Win32.WNDCLASSEX windowclass = new Win32.WNDCLASSEX
        {
            cbSize = (uint)Marshal.SizeOf<Win32.WNDCLASSEX>(),
            lpfnWndProc = Marshal.GetFunctionPointerForDelegate(windowproc),
            hInstance = hInstance,
            lpszClassName = name

        };
        ushort classAtom = Win32.RegisterClassEx(ref windowclass);

        if (classAtom == 0)
        {
            Debug.LogError("Window Class 등록 실패");
            return;
        }
        
    }
    public static IntPtr CreateWindow(CameraRenderer cameraRenderer, Vector3 pos, Vector3 size, string name)
    {
        Vector3 centerpos = pos-size/2;
        int x = (int)centerpos.x;
        int y = (int)centerpos.y;
        int sx = (int)size.x;
        int sy = (int)size.y;
        IntPtr hwnd = Win32.CreateWindowEx(
            0,
            classname,
            name,
            WS_OVERLAPPEDWINDOW,
            x, y,
            sx, sy,
            IntPtr.Zero,
            IntPtr.Zero,
            hInstance,
            IntPtr.Zero
        );

        windows.Add(hwnd, new SubWindow{
            hwnd = hwnd,
            cameraRenderer = cameraRenderer
        });

        if (hwnd == IntPtr.Zero)
        {
            Debug.LogError("Window 생성 실패");
            return IntPtr.Zero;
        }

        Win32.ShowWindow(hwnd, SW_SHOW);
        Win32.UpdateWindow(hwnd);
        cameraRenderer.BindWindow(hwnd, sx, sy);

        Debug.Log($"Secondary HWND: {hwnd}");
        return hwnd;
    }
    private static IntPtr WindowProcedure(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam)
    {
        if(windows.TryGetValue(hWnd, out var subWindow)){
            switch (msg)
            {
                case WM.CLOSE:
                    Debug.Log("X 버튼 눌림");
                    // 1) 닫기를 허용하려면: Win32.DestroyWindow(hWnd); 또는 DefWindowProc로 넘김
                    // 2) 닫기를 막고 숨기기만 하려면: Win32.ShowWindow(hWnd, 0);
                    CloseWindow(hWnd);
                    return IntPtr.Zero; // 처리했음을 OS에 알림 (기본 동작 막기)

                case WM.DESTROY:
                    Debug.Log("창 파괴됨");
                    if (hWnd == subWindow.hwnd)
                        subWindow.hwnd = IntPtr.Zero; // OnDestroy에서 이미 죽은 hwnd 건드리지 않도록 초기화
                    return IntPtr.Zero;
                case WM.SIZE:
                    int resizeType = wParam.ToInt32();
                    if (resizeType != 1) // SIZE_MINIMIZED(1) 제외
                    {
                        long lp = lParam.ToInt64();
                        int width = (int)(lp & 0xFFFF);
                        int height = (int)((lp >> 16) & 0xFFFF);

                        if (width > 0 && height > 0 && subWindow.cameraRenderer != null)
                            subWindow.cameraRenderer.RequestResize(width, height);
                    }
                    return IntPtr.Zero;
                case WM.KEYDOWN:
                {
                    int vk = wParam.ToInt32();
                    bool isRepeat = (lParam.ToInt64() & (1L << 30)) != 0;

                    pressedKeys.Add(vk);
                    framepressedKeys.Clear();
                    if (!isRepeat)
                        framepressedKeys.Add(vk);

                    return IntPtr.Zero;
                }

                case WM.KEYUP:
                {
                    int vk = wParam.ToInt32();
                    pressedKeys.Remove(vk);
                    framepressedKeys.Clear();
                    return IntPtr.Zero;
                }

                case WM.KILLFOCUS:
                {
                    // 다른 창으로 넘어가면 키가 계속 눌린 채로 남는 것 방지
                    pressedKeys.Clear();
                    return IntPtr.Zero;
                }
                case WM.MOUSEMOVE:
                    subWindow.mouseViewportPos = NormalizeMousePos(hWnd, lParam);
                    return IntPtr.Zero;

                case WM.LBUTTONDOWN:
                    subWindow.mouseViewportPos = NormalizeMousePos(hWnd, lParam);
                    subWindow.isLeftDown = true;
                    subWindow.leftClicked = true;
                    return IntPtr.Zero;

                case WM.LBUTTONUP:
                    subWindow.mouseViewportPos = NormalizeMousePos(hWnd, lParam);
                    subWindow.isLeftDown = false;
                    return IntPtr.Zero;

                case WM.RBUTTONDOWN:
                    subWindow.mouseViewportPos = NormalizeMousePos(hWnd, lParam);
                    subWindow.isRightDown = true;
                    return IntPtr.Zero;

                case WM.RBUTTONUP:
                    subWindow.mouseViewportPos = NormalizeMousePos(hWnd, lParam);
                    subWindow.isRightDown = false;
                    return IntPtr.Zero;
                case WM.CHAR:
                {
                    char c = (char)wParam.ToInt32();
                    Debug.Log($"[WM.CHAR] hwnd={hWnd}, char='{c}' ({(int)c})");
                    subWindow.charQueue.Enqueue(c);
                    return IntPtr.Zero;
                }
            }
        }

        return Win32.DefWindowProc(hWnd, msg, wParam, lParam);
    }
    public static void CloseWindow(IntPtr hwnd)
    {
        if (hwnd == IntPtr.Zero) return;
        if (!windows.TryGetValue(hwnd, out var subWindow)) return;

        subWindow.cameraRenderer?.Clean();
        windows.Remove(hwnd);
        Win32.DestroyWindow(hwnd);
        if (windows.Count == 0)
            {
                if (hInstance != IntPtr.Zero)
                    Win32.UnregisterClass(classname, hInstance);
                Application.Quit();
            }
    }
    private static void CleanAll()
    {
        var keys = new List<IntPtr>(windows.Keys);
        foreach (var hwnd in keys)
        {
            CloseWindow(hwnd);
        }
    }

    
    #region window mover
    public static void MoveWindow(IntPtr hwnd, Vector3 pos, Vector3 size, uint flags = 0)
    {
        Vector3 centerpos = pos-size/2;
        int x = (int)centerpos.x;
        int y = (int)centerpos.y;
        int sx = (int)size.x;
        int sy = (int)size.y;
        uint flag = Win32.SWP_NOZORDER|flags;
        if(sx==sy && sy == 0)
        {
            flag = flag | Win32.SWP_NOSIZE;
        }
        // 1. 투명 여백이 포함된 전체 창 영역
        Win32.GetWindowRect(hwnd, out Win32.RECT windowRect);

        // 2. 실제로 눈에 보이는 프레임 영역
        int hr = Win32.DwmGetWindowAttribute(
            hwnd,
            Win32.DWMWA_EXTENDED_FRAME_BOUNDS,
            out Win32.RECT frameRect,
            Marshal.SizeOf<Win32.RECT>()
        );

        int offsetX=0;
        int offsetY=0;

        if (hr == 0)
        {
            // 투명 여백 두께 계산 (보통 left: +7, top: 0)
            offsetX = frameRect.left - windowRect.left;
            offsetY = frameRect.top - windowRect.top;
        }

        Win32.SetWindowPos(hwnd, IntPtr.Zero, x-offsetX, y-offsetY, sx, sy, flag);
    }
    public static void ChangeOrderStyle(IntPtr hwnd, int flag)
    {
        Win32.SetWindowPos(hwnd, new IntPtr(flag), 0, 0, 0, 0, Win32.SWP_NOMOVE | Win32.SWP_NOSIZE);
    }
    public static void ChangeName(IntPtr hwnd, string name)
    {
        Win32.SetWindowText(hwnd, name);
    }
    #endregion
    public static Vector2 GetMouseViewportPos(IntPtr hwnd)
    {
        return windows.TryGetValue(hwnd, out var sub) ? sub.mouseViewportPos : Vector2.zero;
    }

    public static bool IsMouseLeftDown(IntPtr hwnd)
    {
        return windows.TryGetValue(hwnd, out var sub) && sub.isLeftDown;
    }
    public static bool ConsumeLeftClick(IntPtr hwnd)
    {
        if (windows.TryGetValue(hwnd, out var sub) && sub.leftClicked)
        {
            sub.leftClicked = false;
            return true;
        }
        return false;
    }
    public static bool TryDequeueChar(IntPtr hwnd, out char c)
    {
        if (windows.TryGetValue(hwnd, out var sub) && sub.charQueue.Count > 0)
        {
            c = sub.charQueue.Dequeue();
            return true;
        }

        c = default;
        return false;
    }

    public static void ClearChars(IntPtr hwnd)
    {
        if (windows.TryGetValue(hwnd, out var sub))
            sub.charQueue.Clear();
    }

    private static string GetClassName(IntPtr hwnd)
    {
        var sb = new StringBuilder(256);
        Win32.GetClassName(hwnd, sb, sb.Capacity);
        return sb.ToString();
    }
    private static IntPtr GetHInstance(IntPtr hwnd)
    {
        return Win32.GetClassLongPtr(hwnd, Win32.GCLP_HMODULE);
    }
    private static Win32.WNDCLASSEX GetWNDClass(IntPtr hwnd)
    {
        string classname = GetClassName(hwnd);
        IntPtr hinstance = GetHInstance(hwnd);
        Win32.WNDCLASSEX winclass = new Win32.WNDCLASSEX
        {
            cbSize = (uint)Marshal.SizeOf<Win32.WNDCLASSEX>()
        };
        Win32.GetClassInfoEx(hinstance, classname, out winclass);
        return winclass;
    }
    private static Vector2 NormalizeMousePos(IntPtr hWnd, IntPtr lParam)
    {
        long lp = lParam.ToInt64();
        int x = (short)(lp & 0xFFFF);
        int y = (short)((lp >> 16) & 0xFFFF);

        if (!Win32.GetClientRect(hWnd, out Win32.RECT rect))
            return Vector2.zero;

        int width = rect.right - rect.left;
        int height = rect.bottom - rect.top;
        if (width <= 0 || height <= 0)
            return Vector2.zero;

        float nx = (float)x / width;
        float ny = 1f - ((float)y / height); // Win32(상단 0) → Unity(하단 0)

        return new Vector2(Mathf.Clamp01(nx), Mathf.Clamp01(ny));
    }
    public static bool HasWindow(IntPtr hwnd) => windows.ContainsKey(hwnd);
    public static int GetCharCount(IntPtr hwnd) => windows.TryGetValue(hwnd, out var sub) ? sub.charQueue.Count : -1;
}
