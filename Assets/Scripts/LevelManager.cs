using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
[Serializable]
public class WindowInfo
{
    public GameObject cameraObj;
    public IntPtr hwnd;
}

[Serializable]
public class LevelObject
{
    public List<Transform> obj;
    public bool islocked;
    public bool isplatformdisabled;
    public bool isBackDoorExist;

}

public class LevelManager : MonoBehaviour
{
    [SerializeField] private GameObject startdoor;
    [SerializeField] private GameObject exitdoor;
    [SerializeField] private GameObject backdoor;
    [SerializeField] private GameObject behindbackdoor;
    [SerializeField] private GameObject middleplatform;
    [SerializeField] private GameObject charactor;
    [SerializeField] private TMPro.TMP_Text LevelTitle;
    [SerializeField] private Transform exdoorpos;
    [SerializeField] private Canvas canvas;
    public List<WindowInfo> windows = new List<WindowInfo>();
    public int level = 1;
    public List<LevelObject> levelObjects;
    public List<string> LevelTitles;
    private Door door;
    private bool isFirstVisit = true;
    private Camera mainWindowCamera;
    private DesktopWatcher desktopWatcher;
    void Start()
    {
        #if !UNITY_EDITOR
            IntPtr unityMainHwnd = Win32.GetActiveWindow();
            if (unityMainHwnd == IntPtr.Zero)
            {
                unityMainHwnd = System.Diagnostics.Process.GetCurrentProcess().MainWindowHandle;
            }
            if (unityMainHwnd != IntPtr.Zero)
            {
                Win32.ShowWindow(unityMainHwnd, Win32.SW_MINIMIZE);
            }
        #endif
        CreateWindow(new Vector3(0,0,-10), new Vector3(960,540), new Vector3(1280,720));
        Win32.SetForegroundWindow(windows[0].hwnd);
        mainWindowCamera = windows[0].cameraObj.GetComponent<Camera>();
        desktopWatcher = GetComponent<DesktopWatcher>();
        canvas.worldCamera = mainWindowCamera;
        door = exitdoor.GetComponent<Door>();
        LoadLevel();
    }

    void Update()
    {
        if(level == 4)
        {
            Vector3 target = charactor.transform.position+Vector3.back*10f;
            windows[0].cameraObj.transform.position = target;
            mainWindowCamera.orthographicSize=2;
            WindowController.MoveWindow(windows[0].hwnd, new Vector3(960,540)+target*70+Vector3.down*target.y*140, new Vector3(1280,720)/5);
        }
    }
    private void CreateWindow(Vector3 camerapos, Vector3 winpos, Vector3 size, string name = "PlatformerPuzzle")
    {
        GameObject obj = new GameObject($"win{windows.Count}");
        obj.transform.position = camerapos;
        var cam = obj.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 7f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        Color color = new Color(160/255f,160/255f,160/255f, 0);
        cam.backgroundColor = color;
        obj.AddComponent<CameraRenderer>();

        windows.Add(new WindowInfo
        {
            cameraObj = obj,
            hwnd = WindowController.CreateWindow(obj.GetComponent<CameraRenderer>(), winpos, size, name)
        });
    }

    private void SetLevelObjActivation()
    {
        foreach(Transform transform in levelObjects[level-1].obj)
        {
            transform.gameObject.SetActive(true);
            if(transform.TryGetComponent<SubWindowInputField>(out var sinput))
            {
                sinput.targetHwnd = windows[0].hwnd;
                sinput.targetCamera = windows[0].cameraObj.GetComponent<Camera>();
            }
        }
    } 
    private void ResetBeforeLevelObj()
    {
        if(level == 1) return;
        foreach(Transform transform in levelObjects[level-2].obj)
        {
            transform.gameObject.SetActive(false);
        }
    } 
    private void LoadLevel()
    {
        ResetWindow();
        isFirstVisit = true;
        charactor.transform.position = startdoor.transform.position;
        ResetBeforeLevelObj();
        door.Setup(levelObjects[level-1].islocked);
        middleplatform.SetActive(!levelObjects[level-1].isplatformdisabled);
        backdoor.SetActive(levelObjects[level-1].isBackDoorExist);
        SetLevelObjActivation();

        LevelTitle.text = $"{level} - {LevelTitles[level-1]}";

        switch (level)
        {
            case 3:
                WindowController.ChangeName(windows[0].hwnd, "Answer \"me\"");
                break;
            case 7:
                WindowController.ChangeOrderStyle(windows[0].hwnd,Win32.HWND_TOPMOST);
                CreateWindow(new Vector3(30,0,-10), new Vector3(960,540), new Vector3(1000,600), "");
                Invoke("FunctionForLevel7", 0.5f);
                break;
            case 8:
                WindowController.ChangeOrderStyle(windows[0].hwnd,Win32.HWND_NOTOPMOST);
                CreateWindow(new Vector3(30,0,-10), new Vector3(960,540), new Vector3(1280,720));
                WindowController.ChangeOrderStyle(windows[1].hwnd,Win32.HWND_NOTOPMOST);
                behindbackdoor.SetActive(false);
                StartCoroutine(MotionAtLevel8());
                break;
            case 9:
                WindowController.MoveWindow(windows[0].hwnd, new Vector3(610,540), new Vector3(800,500));
                CreateWindow(new Vector3(30,0,-10), new Vector3(1380,540), new Vector3(800,500));
                behindbackdoor.SetActive(false);
                exitdoor.SetActive(false);
                break;
        }
    }
    public void ClearLevel()
    {
        level++;
        LoadLevel();
    }public void ResetWindow()
{
    if (windows.Count > 1)
    {
        int cnt = windows.Count;
        for (int i = cnt - 1; i > 0; i--)
        {
            WindowController.CloseWindow(windows[i].hwnd);
            if (windows[i].cameraObj != null)
                Destroy(windows[i].cameraObj);
            windows.RemoveAt(i);
            Debug.Log($"kill {i}");
        }
    }
    WindowController.MoveWindow(windows[0].hwnd, new Vector3(960, 540), new Vector3(1280, 720));
    windows[0].cameraObj.transform.position = new Vector3(0, 0, -10);
    WindowController.ChangeName(windows[0].hwnd, "FlatformerPuzzle");
    mainWindowCamera.orthographicSize = 7;
}
    public IEnumerator VisitBackStage()
    {
        if(isFirstVisit){
            WindowController.ChangeOrderStyle(windows[0].hwnd,Win32.HWND_TOPMOST);
            CreateWindow(new Vector3(30,0,-10), new Vector3(960,540), new Vector3(1280,720));
            yield return new WaitForSeconds(1);
            WindowController.ChangeOrderStyle(windows[0].hwnd,Win32.HWND_NOTOPMOST);
            isFirstVisit = false;
        }
    }
    private void FunctionForLevel7()
    {
        WindowController.MoveWindow(windows[1].hwnd, new Vector3(-1000,1000), Vector3.zero);
    }
    private IEnumerator MotionAtLevel8()
    {
        SpriteRenderer sr = exitdoor.GetComponent<SpriteRenderer>();
        Color color = new Color(1,1,1,1);
        WindowController.ChangeOrderStyle(windows[0].hwnd, Win32.HWND_TOPMOST);
        var wait = new WaitForSeconds(0.01f);
        for(float i = 255; i > 0; i--)
        {
            color = new Color(1,1,1,i/255f);
            sr.color = color;
            yield return wait;
        }
        WindowController.ChangeOrderStyle(windows[0].hwnd, Win32.HWND_NOTOPMOST);
        WindowController.ChangeOrderStyle(windows[1].hwnd, Win32.HWND_TOPMOST);
        exitdoor.transform.position = exdoorpos.position;
        color = new Color(1,1,1,0);
        for(float i = 0; i < 255; i++)
        {
            color = new Color(1,1,1,i/255f);
            sr.color = color;
            yield return wait;
        }
        wait = new WaitForSeconds(0.03f);
        for( float i = 0; i < 20; i++)
        {
            Vector3 v = new Vector3(i*math.pow(i-3, 3), 0);
            WindowController.MoveWindow(windows[1].hwnd, new Vector3(960,540)+v, new Vector3(1280,720));
            yield return wait;
        }
        desktopWatcher.StartWatchingNewDesktop(windows[1].hwnd, charactor.transform);
    }

}
