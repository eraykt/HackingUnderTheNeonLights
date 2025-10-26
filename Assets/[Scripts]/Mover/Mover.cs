using UnityEngine;

public class Mover : MonoBehaviour
{
    private bool isMoverEnabled = true;

    public float movementSpeed;
    public float rotationSpeed;
    private Vector2 moveVector;
    private Rigidbody rb;
    private CapsuleCollider capsuleCollider;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        capsuleCollider = GetComponent<CapsuleCollider>();
    }

    public void SetMoveVector(Vector2 vector)
    {
        moveVector = vector;
    }

    public Vector2 GetMoveVector()
    {
        return moveVector;
    }

    public void Move()
    {
        if (moveVector.sqrMagnitude != 0 && isMoverEnabled)
        {
            Vector2 rotatedVector = moveVector.RotateVector(-45);
            Vector3 moveDirection = rotatedVector.ToVector3().normalized;
            Vector3 movement = moveDirection * movementSpeed * Time.fixedDeltaTime;

            float radius = capsuleCollider.radius;
            float height = Mathf.Max(capsuleCollider.height / 2f - radius, 0);
            Vector3 center = transform.position + capsuleCollider.center;

            Vector3 point1 = center + Vector3.up * height;
            Vector3 point2 = center + Vector3.down * height;

            float castDistance = movement.magnitude + 0.05f;

            if (Physics.CapsuleCast(point1, point2, radius, moveDirection, out RaycastHit hit, castDistance))
            {
                Vector3 normal = hit.normal;
                Vector3 slideDirection = Vector3.ProjectOnPlane(moveDirection, normal).normalized;
                Vector3 slideMovement = slideDirection * movementSpeed / 2.0f * Time.fixedDeltaTime;

                if (!Physics.CapsuleCast(point1, point2, radius, slideDirection, castDistance))
                {
                    rb.MovePosition(rb.position + slideMovement);
                }
            }
            else
            {
                rb.MovePosition(rb.position + movement);
            }

            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            Quaternion smoothedRotation = Quaternion.RotateTowards(rb.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime);
            rb.MoveRotation(smoothedRotation);
        }
    }

    public void EnableMover(bool enable)
    {
        isMoverEnabled = enable;
    }

    public void AlignToGround(Transform visual)
    {
        if (Physics.Raycast(visual.position, Vector3.down, out RaycastHit hit, 10, LayerMask.GetMask("Ground")))
        {
            Vector3 newPosition = visual.position;
            newPosition.y = hit.point.y;
            visual.position = newPosition;
        }
    }
}