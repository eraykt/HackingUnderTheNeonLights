using UnityEngine;

namespace HUL.Bar
{
    public class BarChair : MonoBehaviour
    {
        private bool isOccupied;
        private BarCustomer customer;
        
        private void Awake()
        {
            BarManager.Instance.RegisterChair(this);
        }

        public Vector2 Sit(BarCustomer customer)
        {
            isOccupied = true;
            this.customer = customer;
            BarManager.Instance.DeregisterChair(this);
            return transform.position.ToVector2();
        }

        public void Leave()
        {
            BarManager.Instance.RegisterChair(this);
            isOccupied = false;
            customer = null;
        }
    }
}