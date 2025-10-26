using UnityEngine;

public class PlayerAnimationController : MonoBehaviour
{
    [SerializeField]
    private Animator animator;

    private readonly int MOVE = Animator.StringToHash("Move");
    private void Awake()
    {
        animator = GetComponentInChildren<Animator>();
    }
    
    public void SetMovingAnimation(Vector2 moveVector)
    {
        animator.SetFloat(MOVE, moveVector.magnitude);
    }
    
    public Transform GetVisual()
    {
        return animator.transform;
    }
}
