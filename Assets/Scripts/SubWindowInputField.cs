using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SubWindowInputField : MonoBehaviour
{
    [SerializeField]private string ans = "0";
    public Camera targetCamera;
    public IntPtr targetHwnd;
    public InputField inputField;
    [SerializeField] private Door door;


    private RectTransform fieldRect;

    void Awake()
    {
        if (inputField != null)
            fieldRect = inputField.GetComponent<RectTransform>();
        GameObject.FindGameObjectWithTag("ExitDoor").GetComponent<Door>();
    }

    void Update()
    {
        // if(targetHwnd == IntPtr.Zero)
        // {
        //     targetHwnd = GameObject.Find("LevelManager").GetComponent<LevelManager>().windows[0].hwnd;
        //     targetCamera = GameObject.Find("LevelManager").GetComponent<LevelManager>().windows[0].cameraObj.GetComponent<Camera>();
        // }
        HandleClickFocus();

        if (inputField == null || !inputField.isFocused)
        {
            WindowController.ClearChars(targetHwnd);
            return;
        }
        while (WindowController.TryDequeueChar(targetHwnd, out char c))
        {
            if (c == '\b') // Backspace
            {
                if (inputField.text.Length > 0)
                {
                    inputField.text = inputField.text.Substring(0, inputField.text.Length - 1);
                    inputField.caretPosition = inputField.text.Length;
                }
            }
            else if (c == '\r' || c == '\n') // Enter
            {
                inputField.onSubmit.Invoke(inputField.text);
                inputField.DeactivateInputField();
                break;
            }
            else if (!char.IsControl(c)) // 일반 문자
            {
                inputField.text += c;
                inputField.caretPosition = inputField.text.Length;
            }
        }
        if (WindowController.WasKeyPressed(VK.RETURN))
        {
            validation();
        }
    }
    private void HandleClickFocus()
    {
        if (!WindowController.ConsumeLeftClick(targetHwnd)) return;

        Vector2 vp = WindowController.GetMouseViewportPos(targetHwnd);
        Vector2 screenPos = new Vector2(
            vp.x * targetCamera.pixelWidth,
            vp.y * targetCamera.pixelHeight
        );

        if (RectTransformUtility.RectangleContainsScreenPoint(fieldRect, screenPos, targetCamera))
        {
            EventSystem.current?.SetSelectedGameObject(inputField.gameObject);
            inputField.Select();
            inputField.ActivateInputField();
        }
        else if (inputField.isFocused)
        {
            inputField.DeactivateInputField();
        }
    }
    public void validation()
    {
        if(inputField.text == ans)
        {
            door.Unlock();
        }
    }
}
