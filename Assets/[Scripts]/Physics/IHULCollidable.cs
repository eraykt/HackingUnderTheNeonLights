using UnityEngine;

public interface IHULCollidable : ISpatialItem
{
    public void OnCollideEnter(IHULCollidable other);
    public void OnCollideExit(IHULCollidable other);
    public Rect GetColliderRect();
    
    public BoxCollider GetCollider
    {
        get { return GetTransform().GetComponent<BoxCollider>(); }
    }
}