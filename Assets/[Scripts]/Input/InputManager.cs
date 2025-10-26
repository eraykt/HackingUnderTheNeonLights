using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class InputManager : MonoBehaviour
{
    public enum InputType
    {
        Pause,
        CocktailHolderAction, Interact
    }

    public class GameInput
    {
        public InputMap.KeyBinding binding;
        
        public bool pressed;
        public bool released;
        public bool held;

        public void ListenInput()
        { 
            pressed = Input.GetKeyDown(binding.keyboard) || Input.GetKeyDown(binding.joystick);
            released = Input.GetKeyUp(binding.keyboard) || Input.GetKeyUp(binding.joystick);
            held = Input.GetKey(binding.keyboard) || Input.GetKey(binding.joystick);
        }

        public static KeyCode? GetAnyKeyExcept(params KeyCode[] exclusions)
        {
            foreach (KeyCode keyCode in System.Enum.GetValues(typeof(KeyCode)))
            {
                if (Input.GetKeyDown(keyCode) && !exclusions.Contains(keyCode))
                    return keyCode;
            }

            return null;
        }
    } 

    [SerializeField] 
    private InputMap defaultInputMap;
    
    public InputMap CurrentInputMap { get; private set; }
    
    private Dictionary<InputType, GameInput> inputMap = new Dictionary<InputType, GameInput>();

    public static InputManager Instance;
    
    private bool isMoveAxisEnabled = true; 
        
    private void Awake()
    {
        Instance = this;
        
        CreateOrReadInputMap();
        BindKeysAndInputs();
        
        EventManager.RegisterEvent<EventManager.OnAnyUIPanelOpened>(OnAnyUIPanelOpened);
    }
    
    private void Update()
    {
        foreach (GameInput input in inputMap.Values)
        {
            input.ListenInput();
        }
    }
    
    private void BindKeysAndInputs()
    {
        inputMap.Clear();

        foreach (InputMap.KeyBinding key in CurrentInputMap.keyBindings)
        {
            GameInput input = new GameInput();
            input.binding = key;
            inputMap.Add(key.inputType, input);
        }
    }

    public GameInput GetGameInput(InputType inputType)
    {
        return inputMap[inputType];
    }

    public GameInput GetGameInput(KeyCode keyCode)
    {
       return inputMap.FirstOrDefault(x => x.Value.binding.keyboard == keyCode).Value;
    }

    public Vector2 GetMoveAxis()
    {
        if (isMoveAxisEnabled)
        {
            return new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        }
        else
        {
            return Vector2.zero;
        }
    }

    
    private void OnAnyUIPanelOpened(EventManager.OnAnyUIPanelOpened obj)
    {
        isMoveAxisEnabled = !obj.IsOpened;
    }
    
    private void ChangeKey(GameInput input, KeyCode newKey)
    {
        foreach (InputMap.KeyBinding bind in CurrentInputMap.keyBindings)
        {
            if (bind.inputType == input.binding.inputType)
            {
                bind.keyboard = newKey;
                BindKeysAndInputs();
                return;
            }
        }
    }
    
    public bool ChangeKeyBind(KeyCode currentKey)
    {
        KeyCode? newKey = GameInput.GetAnyKeyExcept(KeyCode.Escape);
        GameInput currentInput = GetGameInput(currentKey);
        
        if (newKey.HasValue)
        {
            GameInput gameInput = GetGameInput(newKey.Value);
            if (gameInput != null)
            {
                Debug.Log($"this key already occupied by {gameInput.binding.inputType}. they changed.");
                
                ChangeKey(gameInput, currentKey);
            }
            
            ChangeKey(currentInput, newKey.Value);
            SaveCurrentInputMap();
            return true;
        }

        return false;
    }
    
    private void CreateOrReadInputMap()
    {
        if (PlayerPrefs.HasKey(HULStrings.PLAYER_INPUT_MAP))
        {
            string json = PlayerPrefs.GetString(HULStrings.PLAYER_INPUT_MAP);
            CurrentInputMap = Instantiate(defaultInputMap);
            CurrentInputMap.keyBindings = ListWrapper<InputMap.KeyBinding>.UnwrapList(JsonUtility.FromJson<ListWrapper<InputMap.KeyBinding>>(json));
        }
        else
        {
            ResetCurrentInputMap();
        }
    }

    private void SaveCurrentInputMap()
    { 
        PlayerPrefs.SetString(HULStrings.PLAYER_INPUT_MAP, JsonUtility.ToJson(ListWrapper<InputMap.KeyBinding>.WrapList(CurrentInputMap?.keyBindings)));
    }

    public void ResetCurrentInputMap()
    {
        if (CurrentInputMap)
        {
            Destroy(CurrentInputMap);
        }
        
        CurrentInputMap = Instantiate(defaultInputMap);
        BindKeysAndInputs();
        SaveCurrentInputMap();
    }
}