using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ChangeInput : MonoBehaviour
{
    public GameObject keyToInstantiate;
    private List<GameObject> instantiatedKeys = new List<GameObject>();

    private bool listenKey;

    private InputMap.KeyBinding current;

    // private Timer timer;
    // private MultiTimer multiTimer;
    // private StateTimer stateTimer;
    
    private void Start()
    {
        DrawKeys();

        // timer = new Timer(2.0f, () => Debug.Log("TIMER COMPLETED"), true, true);
        // multiTimer = new MultiTimer(loop: true);
        // multiTimer.AddTimeState(1.0f, () =>
        // {
        //     Debug.Log("State 1 completed, proceed to next state?");
        //     return true;
        // } );
        //
        // multiTimer.AddTimeState(1.0f, () =>
        // {
        //     Debug.Log("State 2 completed, proceed to next state?");
        //     return true;
        // });
        
        // stateTimer = new StateTimer(loop:true);
        //
        // stateTimer.AddState(1.0f, a,b,c);
        // stateTimer.StartState();
    }

    // private void a()
    // {
    //     Debug.Log("start");
    // }
    // private void b()
    // {
    //     Debug.Log("update");
    // }
    // private (StateTimer.StateTransition, int?) c()
    // {
    //     Debug.Log("completed");
    //     return (StateTimer.StateTransition.Next, null);
    // }

    private void Update()
    {
        ListenNewKey();

        // if (InputManager.Instance.GetGameInput(InputManager.InputType.Jump).pressed)
        // {
        //     timer.ResetTimer();
        // }
        // timer.Tick();
        // multiTimer.Tick();
        // stateTimer.Tick();
    }

    private void DrawKeys()
    {
        if (instantiatedKeys.Count > 0)
        {
            for (int i = instantiatedKeys.Count - 1; i >= 0; i--)
            {
                Destroy(instantiatedKeys[i]);
            }
        }

        instantiatedKeys = new List<GameObject>();

        foreach (InputMap.KeyBinding key in InputManager.Instance.CurrentInputMap.keyBindings)
        {
            GameObject instantiatedKey = Instantiate(keyToInstantiate, transform);

            instantiatedKey.transform.GetChild(0).GetComponent<TMPro.TextMeshProUGUI>()
                .SetText(key.inputType + ":" + "  <sprite name=" + key.keyboard + ">");
            instantiatedKey.transform.GetChild(1).GetComponent<Button>().onClick.AddListener(() =>
            {
                listenKey = true;
                current = key;
            });
            instantiatedKeys.Add(instantiatedKey);
            instantiatedKey.SetActive(true);
        }
    }

    private void ListenNewKey()
    {
        if (!listenKey) return;

        if (InputManager.Instance.GetGameInput(InputManager.InputType.Pause).pressed)
        {
            Debug.Log("canceled");
            listenKey = false;
            return;
        }

        if (InputManager.Instance.ChangeKeyBind(current.keyboard))
        {
            listenKey = false; 
            DrawKeys();
        }
    }

    public void ResetKeys()
    {
        InputManager.Instance.ResetCurrentInputMap();
        DrawKeys();
    }
}