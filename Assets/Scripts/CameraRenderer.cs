using System;
using System.Collections;
using System.Runtime.InteropServices;
using UnityEngine;

public class CameraRenderer : MonoBehaviour
{
    [DllImport("D3D11Presenter")]
    private static extern int InitSwapChain(IntPtr hwnd, IntPtr nativeTexturePtr, int width, int height);

    [DllImport("D3D11Presenter")]
    private static extern int ResizeSwapChain(IntPtr hwnd, int width, int height);

    [DllImport("D3D11Presenter")]
    private static extern int PresentTexture(IntPtr hwnd, IntPtr nativeTexturePtr, int mode);

    [DllImport("D3D11Presenter")]
    private static extern void CleanupSwapChain(IntPtr hwnd);

    public bool testRedScreen = false;
    private bool hasPendingResize = false;
    private int pendingWidth = 0;
    private int pendingHeight = 0;

    public Camera targetCamera;
    public RenderTexture renderTexture;
    private bool isInitialized = false;
    private RenderTexture flippedRT;
    private IntPtr hwnd;

    // public void BindWindow(IntPtr hwnd)
    // {
    //     if (targetCamera == null || renderTexture == null || hwnd == IntPtr.Zero) return;

    //     if (!renderTexture.IsCreated())
    //         renderTexture.Create();

    //     // 원본과 동일한 규격의 출력용 RenderTexture 생성
    //     flippedRT = new RenderTexture(renderTexture.width, renderTexture.height, 0, renderTexture.graphicsFormat)
    //     {
    //         antiAliasing = 1,
    //         useMipMap = false
    //     };
    //     flippedRT.Create();

    //     targetCamera.targetTexture = renderTexture;

    //     // 초기화 시에도 flippedRT의 포인터를 넘김
    //     int result = InitSwapChain(hwnd, flippedRT.GetNativeTexturePtr(), flippedRT.width, flippedRT.height);
    //     Debug.Log($"[cameraRenderer]result:{result}");
    //     isInitialized = result == 0;

    //     if (isInitialized)
    //         StartCoroutine(PresentLoop());
    // }
    public void BindWindow(IntPtr hwnd, int width, int height)
    {
        if (hwnd == IntPtr.Zero) return;
        if(targetCamera == null)
        {
            targetCamera = GetComponent<Camera>();
        }
        ReleaseRenderTextures();

        renderTexture = CreateRT(width, height, 24); // 3D 렌더링용 깊이 버퍼 포함
        flippedRT = CreateRT(width, height, 0);      // Blit 상하반전 복사 전용

        targetCamera.targetTexture = renderTexture;

        int result = InitSwapChain(hwnd, flippedRT.GetNativeTexturePtr(), width, height);
        isInitialized = (result == 0);
        this.hwnd = hwnd;
        if (isInitialized)
            StartCoroutine(PresentLoop());
    }
    private IEnumerator PresentLoop()
    {
        var wait = new WaitForEndOfFrame();
        var flipScale = new Vector2(1f, -1f);
        var flipOffset = new Vector2(0f, 1f);

        while (isInitialized)
        {
            yield return wait;
            if (hasPendingResize)
                ApplyResize();
            // 상하 반전 복사 (커스텀 셰이더 불필요)
            Graphics.Blit(renderTexture, flippedRT, flipScale, flipOffset);

            int result = PresentTexture(hwnd, flippedRT.GetNativeTexturePtr(), 0);
        }
    }

    private void OnDestroy()
    {
        if(isInitialized) Clean();
    }

    public void RequestResize(int width, int height)
    {
        if (width <= 0 || height <= 0) return;

        pendingWidth = width;
        pendingHeight = height;
        hasPendingResize = true;
    }
    private void ApplyResize()
    {
        hasPendingResize = false;
        if (renderTexture == null || flippedRT == null) return;
        if (renderTexture.width == pendingWidth && renderTexture.height == pendingHeight) return;

        // 1) 카메라용 RenderTexture 크기 변경
        renderTexture.Release();
        renderTexture.width = pendingWidth;
        renderTexture.height = pendingHeight;
        renderTexture.Create();
        if (targetCamera != null)
            targetCamera.targetTexture = renderTexture;

        // 2) 상하 반전용 flippedRT 재생성
        flippedRT.Release();
        Destroy(flippedRT);
        flippedRT = new RenderTexture(pendingWidth, pendingHeight, 0, renderTexture.graphicsFormat)
        {
            antiAliasing = 1,
            useMipMap = false
        };
        flippedRT.Create();

        // 3) D3D11 스왑체인 백버퍼 크기 변경
        int result = ResizeSwapChain(hwnd, pendingWidth, pendingHeight);
        if (result != 0)
            Debug.LogError($"ResizeSwapChain 실패: {result} (0x{result:X8})");

        if (targetCamera != null)
            targetCamera.Render();
    }
    private RenderTexture CreateRT(int width, int height, int depth)
    {
        var rt = new RenderTexture(width, height, depth, RenderTextureFormat.ARGB32)
        {
            antiAliasing = 1,   // 스왑체인 SampleDesc.Count = 1과 일치
            useMipMap = false,
            autoGenerateMips = false
        };
        rt.Create();
        return rt;
    }

    public void Clean()
    {
        isInitialized = false;
        CleanupSwapChain(hwnd);
        ReleaseRenderTextures();
        if (flippedRT != null)
        {
            flippedRT.Release();
            Destroy(flippedRT);
        }
        Destroy(gameObject);
    }
    private void ReleaseRenderTextures()
    {
        if (targetCamera != null && targetCamera.targetTexture == renderTexture)
            targetCamera.targetTexture = null;

        if (renderTexture != null)
        {
            renderTexture.Release();
            Destroy(renderTexture);
            renderTexture = null;
        }

        if (flippedRT != null)
        {
            flippedRT.Release();
            Destroy(flippedRT);
            flippedRT = null;
        }
    }


}
