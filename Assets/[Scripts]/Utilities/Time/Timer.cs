using UnityEngine;

public class Timer
{
    private float duration;
    private float counter;
    protected System.Action onCompleted;
    protected bool loop;
    
    public bool IsCountdownCompleted { get; private set; }

    public Timer(float duration, System.Action onCompleted = null, bool startAsCompleted = false, bool loop = false)
    {
        this.duration = duration;
        this.onCompleted = onCompleted;
        this.loop = loop;
    
        if (startAsCompleted)
        {
            counter = duration;
            IsCountdownCompleted = true;
        }
    }

    public void ResetTimer()
    {
        counter = 0;
        IsCountdownCompleted = false;
    }

    public void ChangeDuration(float newDuration)
    {
        duration = newDuration;
        ResetTimer();
    }

    public float GetCurrentRatio()
    {
        return counter / duration;
    }
    
    public bool Tick()
    {
        if (!IsCountdownCompleted)
        {
            counter += Time.deltaTime;

            if (counter >= duration)
            {
                IsCountdownCompleted = true;
                onCompleted?.Invoke();

                if (loop)
                {
                    ResetTimer();
                }

                return true;
            }
        }
        
        return false;
    }
}