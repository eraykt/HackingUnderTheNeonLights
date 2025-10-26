using UnityEngine;

public class PlayerCharacter : MonoBehaviour
{
    public Mover mover { get; private set; }
    public PlayerAnimationController animationController { get; private set; }
    
    public ModifiableValue speedModifier;
    
    private void Awake()
    {
        mover = GetComponent<Mover>();
        animationController = GetComponent<PlayerAnimationController>();
    }

    private void Start()
    {
        mover.AlignToGround(animationController.GetVisual());
        mover.movementSpeed = speedModifier.GetModifiedValue();
        speedModifier.onValueChanged += (value) => mover.movementSpeed = value;
    }

    private void Update()
    {
        mover.SetMoveVector(InputManager.Instance.GetMoveAxis());
        animationController.SetMovingAnimation(mover.GetMoveVector());
    }

    private void FixedUpdate()
    {
        mover.Move();
    }
}
