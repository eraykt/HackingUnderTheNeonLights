using System.Collections.Generic;

[System.Serializable]
public class ModifiableValue
{
    [System.Serializable]
    public struct Effect
    {
        public string effectName;
        public EffectType effectType; 
        public float value;
        public bool stackable;
    }

    public enum EffectType
    {
        Add,
        Multiply,
    }

    public string name;
    public float baseValue;
    public bool canBeNegative;
    private bool isDirty = true;
    private float cachedValue;
    public List<Effect> activeEffects = new List<Effect>();

    public System.Action<float> onValueChanged;


    public float GetBaseValue()
    {
        return baseValue;
    }

    public float GetModifiedValue()
    {
        if (isDirty)
        {
            isDirty = false;
            cachedValue = CalculateModifiedValue();
        }
        
        return cachedValue;
    }
    
    public void AddEffect(Effect effect)
    {
        if (effect.stackable || !activeEffects.Exists(e => e.effectName == effect.effectName))
        {
            activeEffects.Add(effect);
            isDirty = true;
            onValueChanged?.Invoke(GetModifiedValue());
        }
    }
    
    public void RemoveEffect(string effectName)
    {
        Effect effectToRemove = activeEffects.Find(e => e.effectName == effectName);
        if (effectToRemove.effectName != null)
        {
            activeEffects.Remove(effectToRemove);
            isDirty = true;
            onValueChanged?.Invoke(GetModifiedValue());
        }
    }
    
    public void ClearAllEffects()
    {
        activeEffects.Clear();
        isDirty = true;
        onValueChanged?.Invoke(GetModifiedValue());
    }
    
    private float CalculateModifiedValue()
    {
        float modifiedValue = baseValue;

        foreach (Effect effect in activeEffects)
        {
            switch (effect.effectType)
            {
                case EffectType.Add:
                    modifiedValue += effect.value;
                    break;
                case EffectType.Multiply:
                    modifiedValue *= effect.value;
                    break;
            }
        }
        
        modifiedValue = canBeNegative ? modifiedValue : (modifiedValue > 0 ? modifiedValue : 0);
        
        return modifiedValue;
    }
}