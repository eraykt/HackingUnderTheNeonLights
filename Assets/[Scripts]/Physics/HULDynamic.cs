using System.Collections.Generic;
using UnityEngine;

public class HULDynamic : MonoBehaviour, IHULCollidable
{
    public Vector2Int? currentCell { get; set; }
    

    private Rect colliderRect;
    
    public Transform GetTransform() => transform;
    public Rect GetColliderRect() => colliderRect;

    private BoxCollider boxCollider;

    private HashSet<IHULCollidable> previousCollisions = new HashSet<IHULCollidable>();
    private HashSet<IHULCollidable> currentCollisions = new HashSet<IHULCollidable>();
    public HashSet<IHULCollidable> blacklist = new HashSet<IHULCollidable>();

    private readonly List<IHULCollidable> _dynamicBuffer = new List<IHULCollidable>();

    private void Start()
    {
        boxCollider = GetComponent<BoxCollider>();

        SetColliderRect();

        StartExtra();
    }

    protected virtual void StartExtra()
    { }

    private void Update()
    {
        SpatialGridManager.Instance.collisionGrid.UpdateObjectCell(this);
        SetColliderRect();

        currentCollisions.Clear();
        
        SpatialGridManager.Instance.collisionGrid.GetNearbyObjects(transform.position.ToVector2(), _dynamicBuffer);
        SpatialGridManager.Instance.GetBoundaryColliders(_dynamicBuffer);

        foreach (IHULCollidable nearby in _dynamicBuffer)
        {
            if (nearby is HULDynamic dynamic && dynamic == this) continue;
            
            if (CheckCollision(nearby) && !blacklist.Contains(nearby))
            {
                
                currentCollisions.Add(nearby);
                
                // TODO: Handle solid collision or not
                
                ResolveCollision(GetColliderRect(nearby.GetTransform(), nearby.GetCollider), nearby.GetTransform());

                if (!previousCollisions.Contains(nearby))
                {
                    OnCollideEnter(nearby);
                    nearby.OnCollideEnter(this);
                }
            }
        }
        
        foreach (var prev in previousCollisions)
        {
            if (!currentCollisions.Contains(prev))
            {
                OnCollideExit(prev);
                prev.OnCollideExit(this);
            }
        }
        
        previousCollisions.Clear();
        previousCollisions.UnionWith(currentCollisions);

        UpdateExtra();
    }

    protected virtual void UpdateExtra()
    { }
    
    public static Rect GetColliderRect(Transform transform, BoxCollider boxCollider)
    {
        Vector2 worldCenter = (transform.position + boxCollider.center).ToVector2();
        Vector2 size = boxCollider.size.ToVector2();
        Vector2 bottomLeft = worldCenter - size * 0.5f;
        return new Rect(bottomLeft, size);
    }

    private void SetColliderRect()
    {
        colliderRect = GetColliderRect(transform, boxCollider);
    }
    
    public void OnCollideEnter(IHULCollidable other)
    {
        // Debug.Log($"Collision Enter: {other.GetTransform().name} with {transform.name}");
    }

    public void OnCollideExit(IHULCollidable other)
    {
        // Debug.Log($"Collision Exit: {other.GetTransform().name} with {transform.name}");
    }

    public bool CheckCollision(IHULCollidable other)
    {
        // if (other.GetTransform().TryGetComponent(out HULDynamic dynamic))
        {
            // if (dynamic.dontMoveOnCollision)
            {
                return colliderRect.Overlaps(other.GetColliderRect());
            } 
        } 

        // return colliderRect.Overlaps(GetColliderRect(other.GetTransform(), other.GetCollider));
    }

    private void ResolveCollision(Rect otherRect, Transform otherTransform)
    {
        Vector2 currentPos = transform.position.ToVector2();
        Vector2 otherPos = otherTransform.position.ToVector2();

        Vector2 currentHalf = boxCollider.size.ToVector2() * 0.5f;
        Vector2 otherHalf = otherRect.size * 0.5f;

        Vector2 delta = currentPos - otherPos;
        Vector2 overlap = new(
            (currentHalf.x + otherHalf.x) - Mathf.Abs(delta.x),
            (currentHalf.y + otherHalf.y) - Mathf.Abs(delta.y)
        );

        if (overlap.x > 0 && overlap.y > 0)
        {
            if (overlap.x < overlap.y)
                transform.position += new Vector3(overlap.x * Mathf.Sign(delta.x), 0, 0);
            else
                transform.position += new Vector3(0, 0, overlap.y * Mathf.Sign(delta.y));

            SetColliderRect();
        }
    }

    private void OnEnable()
    {
        SpatialGridManager.Instance.collisionGrid.AddObject(this);
    }

    private void OnDisable()
    {
        SpatialGridManager.Instance.collisionGrid.RemoveObject(this);
    }
}