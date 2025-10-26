using UnityEngine;

public class HULStaticWrapper : IHULCollidable
{
    private BoxCollider collider;

    public HULStaticWrapper(BoxCollider col)
    {
        this.collider = col;
    }
    
    public Rect GetColliderRect()
    {
        return HULDynamic.GetColliderRect(GetTransform(), collider);
    }
    
    public void OnCollideEnter(IHULCollidable other)
    {
    }
    public void OnCollideExit(IHULCollidable other)
    {
    }
    
    public Transform GetTransform()
    {
        return collider.transform;
    }

    public Vector2Int? currentCell { get; set; }
}