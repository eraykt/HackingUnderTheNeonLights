using UnityEngine;

public class PlayerControl : Manager<PlayerControl>
{
    public InputManager inputManager { get; private set; }
    public PlayerCharacter playerCharacter { get; private set; }
    public PlayerInteractionSystem interaction { get; private set; }
    public PlayerUIManager playerUIManager { get; private set; }

    protected override void Awake()
    {
        base.Awake();
        
        inputManager = GetComponent<InputManager>();
        playerCharacter = GetComponentInChildren<PlayerCharacter>();
        interaction = GetComponent<PlayerInteractionSystem>();
        playerUIManager = GetComponent<PlayerUIManager>();
        interaction.playerControl = this;
        
        EventManager.RegisterEvent<EventManager.OnAnyUIPanelOpened>(OnAnyUIPanelOpened);
    }
    
    private void OnAnyUIPanelOpened(EventManager.OnAnyUIPanelOpened obj)
    {
        playerCharacter.mover.EnableMover(!obj.IsOpened);    
    }
}