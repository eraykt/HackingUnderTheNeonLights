using UnityEngine;

public class Table : Interactable, IHULCollidable
{
    public BoxCollider boxCollider;

    private void Awake()
    {
        boxCollider = GetComponent<BoxCollider>();
    }
    
    public Rect GetColliderRect()
    {
        return HULDynamic.GetColliderRect(transform, boxCollider);
    }

    public void OnCollideEnter(IHULCollidable other)
    {
        Debug.Log("table collided with " + other.GetTransform().name);
    }
    public void OnCollideExit(IHULCollidable other)
    {
    }
    public override void Interact()
    {
        Debug.Log("Interacting with table: " + gameObject.name);
    }
}
