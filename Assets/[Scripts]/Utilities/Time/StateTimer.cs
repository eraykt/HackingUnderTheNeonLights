using System.Collections.Generic;

public class StateTimer
{
    private class TimeState
    {
        public float duration;
        public System.Action onStart;
        public System.Action update;
        public System.Func<(StateTransition, int?)> onComplete;
    }

    public enum StateTransition
    {
        Next,
        Previous,
        GoTo,
        Last,
        ForceToEnd
    }

    private Timer timer;
    private List<TimeState> states = new List<TimeState>();
    private int currentTimeState;
    private bool isCountdownCompleted;
    private bool loop;
    
    public StateTimer(bool startAsCompleted = false, bool loop = false)
    {
        timer = new Timer(0.0f, null, startAsCompleted);
        this.loop = loop;
    }

    public void AddState(float duration, System.Action onStart = null, System.Action update = null, System.Func<(StateTransition, int?)> onComplete = null)
    {
        states.Add(new TimeState
        {
            duration = duration,
            onStart = onStart,
            update = update,
            onComplete = onComplete
        });
    }

    public void StartState()
    {
        states[currentTimeState].onStart?.Invoke();
        timer.ChangeDuration(states[currentTimeState].duration);
    }

    private void UpdateState(int stateToGo)
    {
        if (stateToGo <= 0)
        {
            currentTimeState = 0;
        }
        else if (stateToGo >= states.Count)
        {
            if (loop)
            {
                currentTimeState = 0;
            }
        }
        else
        {
            currentTimeState = stateToGo;
        }
        
        isCountdownCompleted = false;
        
        StartState();
    }

    public void Tick()
    {
        if (currentTimeState >= states.Count) return;

        timer.Tick();
        
        if (timer.IsCountdownCompleted && !isCountdownCompleted)
        {
            isCountdownCompleted = true;
            
            (StateTransition, int?)? proceedState = states[currentTimeState].onComplete?.Invoke();

            if (proceedState != null)
            {
                switch (proceedState.Value.Item1)
                {
                    case StateTransition.Next:
                        UpdateState(currentTimeState + 1);
                        break;
                    
                    case StateTransition.Previous:
                        UpdateState(currentTimeState - 1);
                        break;
                    
                    case StateTransition.GoTo:
                        if (proceedState.Value.Item2 != null)
                        {
                            UpdateState(proceedState.Value.Item2.Value);
                        }
                        break;
                    
                    case StateTransition.Last:
                        UpdateState(states.Count - 1);
                        break;
                    
                    case StateTransition.ForceToEnd:
                        break;
                }
            }
        }
        
        if(!timer.IsCountdownCompleted && !isCountdownCompleted)
        {
            states[currentTimeState].update?.Invoke();
        }
    }
}