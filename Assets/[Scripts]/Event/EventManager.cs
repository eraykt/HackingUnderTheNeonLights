using System;
using System.Collections.Generic;

public static class EventManager
{
    #region Event Types

    public interface IEventType
    {
        
    }
    
    public struct OnInteractionSystemEnabledChanged : IEventType
    {
        public bool IsEnabled;

        public OnInteractionSystemEnabledChanged(bool isEnabled)
        {
            IsEnabled = isEnabled;
        }
    }
    
    public struct OnAnyUIPanelOpened : IEventType
    {
        public bool IsOpened;

        public OnAnyUIPanelOpened(bool isOpened)
        {
            IsOpened = isOpened;
        }
    }
    
    #endregion

    private static Dictionary<Type, Delegate> eventList = new();

    public static void RegisterEvent<T>(Action<T> eventToAdd) where T : IEventType
    {
        Type eventType = typeof(T);
        if (eventList.TryGetValue(eventType, out var existingDelegate))
        {
            eventList[eventType] = Delegate.Combine(existingDelegate, eventToAdd);
        }
        else
        {
            eventList[eventType] = eventToAdd;
        }
    }
    
    public static void DeregisterEvent<T>(Action<T> eventToRemove) where T : IEventType
    {
        Type eventType = typeof(T);
        if (eventList.TryGetValue(eventType, out var existingDelegate))
        {
            eventList[eventType] = Delegate.Remove(existingDelegate, eventToRemove);

            if (eventList[eventType] == null)
            {
                eventList.Remove(eventType);
            }
        }
    }

    public static void TriggerEvent<T>(T eventToTrigger) where T : IEventType
    {
        if (eventList.TryGetValue(typeof(T), out var registeredDelegate) && registeredDelegate is Action<T> action)
        {
            action(eventToTrigger);
        }
    }
}