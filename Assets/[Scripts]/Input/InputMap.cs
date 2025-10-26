using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Scriptables/Input Map")]
public class InputMap : ScriptableObject
{
    public List<KeyBinding> keyBindings;

    [System.Serializable]
    public class KeyBinding
    {
        public InputManager.InputType inputType;
        public KeyCode keyboard;
        public KeyCode joystick;
    }
}