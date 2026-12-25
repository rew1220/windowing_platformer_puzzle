using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DesktopWatcher : MonoBehaviour
{
    private Coroutine watchRoutine;


    // 1) 감지 시작 (버튼 클릭, 트리거 진입 등)
    public void StartWatchingNewDesktop(IntPtr targetHwnd, Transform player)
    {
        if (watchRoutine != null)
            StopCoroutine(watchRoutine);

        watchRoutine = StartCoroutine(CoWaitForNewDesktop(targetHwnd, player));
    }

    // 2) 강제 중단이 필요할 때
    public void StopWatching()
    {
        if (watchRoutine != null)
        {
            StopCoroutine(watchRoutine);
            watchRoutine = null;
        }
    }

    private IEnumerator CoWaitForNewDesktop(IntPtr targetHwnd, Transform player)
    {
        // 현재 존재하는 데스크톱 GUID 목록 저장
        var initialIds = new HashSet<Guid>(VirtualDesktopRegistry.GetAllDesktopIds());
        var wait = new WaitForSecondsRealtime(0.15f); // timeScale이 0이어도 동작

        while (true)
        {
            yield return wait;

            var currentIds = VirtualDesktopRegistry.GetAllDesktopIds();
            foreach (var id in currentIds)
            {
                if (!initialIds.Contains(id))
                {
                    Debug.Log($"새 데스크톱 생성 감지! guid={id}");

                    // 필요한 작업 수행 (예: 기존 창을 새 데스크톱으로 이동)
                    VirtualDesktopHelper.MoveToDesktop(targetHwnd, id);

                    // 1. 이전 데스크톱으로 복귀
                    DesktopShortcut.SwitchDesktop(false);
                    while (VirtualDesktopHelper.IsOnCurrentDesktop(targetHwnd))
                    {
                        yield return wait;
                    }
                    // 3. 다시 다음(새) 데스크톱으로 이동
                    DesktopShortcut.SwitchDesktop(true);
                    // while (VirtualDesktopHelper.IsOnCurrentDesktop(targetHwnd))
                    // {
                    //     yield return wait;
                    // }

                    // 이제 새 데스크톱 화면으로 다시 넘어온 상태
                    WindowController.MoveWindow(targetHwnd, new Vector3(960,540), new Vector3(1280,720));
                    watchRoutine = null;
                    player.position = new Vector3(20,0,0);
                    yield break; // 한 번 감지되면 코루틴 종료
                }
            }

            // 기존 데스크톱이 삭제됐을 때도 목록을 최신으로 맞춰둠
            initialIds.IntersectWith(currentIds);
        }
    }
}