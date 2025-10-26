using System.Collections.Generic;

public class MultiTimer : Timer
{
    private struct TimeState
    {
        public float duration;
        public System.Func<bool> callback;
    }

    private List<TimeState> timeStates;
    private int currentTimeState;

    public MultiTimer(bool startAsCompleted = false, bool loop = false)
        : base(0, null, startAsCompleted, loop)
    {
        timeStates = new List<TimeState>();
        onCompleted = HandleStates;
    }

    public void AddTimeState(float duration, System.Func<bool> callback)
    {
        timeStates.Add(new TimeState() { duration = duration, callback = callback });
        
        if (timeStates.Count == 1)
        {
            ChangeDuration(duration);
        }
    }

    public void ResetAllStates()
    {
        currentTimeState = 0;
        ResetTimer();
    }

    private void HandleStates()
    {
        if (currentTimeState >= timeStates.Count) return;
        
        bool proceedNextState = timeStates[currentTimeState].callback.Invoke();

        if (proceedNextState)
        {
            currentTimeState++;

            if (currentTimeState < timeStates.Count)
            {
                ChangeDuration(timeStates[currentTimeState].duration);
            }
            else if (loop)
            {
                currentTimeState = 0;
                ChangeDuration(timeStates[currentTimeState].duration);
            }
        }
        else
        {
            ResetTimer();
        }
    }
}