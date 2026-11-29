using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif
namespace HW6 {
public static class HW6Input {
    public static bool PointerHeld(out Vector2 position) {
        position = Vector2.zero;
#if ENABLE_INPUT_SYSTEM
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed) {
            position = Touchscreen.current.primaryTouch.position.ReadValue(); return true;
        }
        if (Mouse.current != null && Mouse.current.leftButton.isPressed) {
            position = Mouse.current.position.ReadValue(); return true;
        }
#elif ENABLE_LEGACY_INPUT_MANAGER
        if (Input.touchCount > 0) { position = Input.GetTouch(0).position; return true; }
        if (Input.GetMouseButton(0)) { position = Input.mousePosition; return true; }
#endif
        return false;
    }
    public static bool RestartPressed() {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame;
#elif ENABLE_LEGACY_INPUT_MANAGER
        return Input.GetKeyDown(KeyCode.R);
#else
        return false;
#endif
    }
}}
