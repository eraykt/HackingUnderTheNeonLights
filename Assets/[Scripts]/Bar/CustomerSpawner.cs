using System.Collections.Generic;
using HUL.Information;
using UnityEngine;

namespace HUL.Bar
{
    public class CustomerSpawner : Manager<CustomerSpawner>
    {
        [SerializeField]
        private Transform spawnPoint;

        private List<CustomerData> customerLevelData;

        [SerializeField]
        private float spawnInterval;

        private int index;
        private bool isEnabled = true;
        private Timer spawnTimer;

        public bool IsDayCompleted => customerLevelData.Count <= index;

        protected override void Awake()
        {
            base.Awake();

            spawnTimer = new Timer(spawnInterval, SpawnCustomer, loop: true);
        }

        private void Start()
        {
            customerLevelData = BarInformationManager.Instance.GetCurrentCustomerSpawnData();
        }

        private void Update()
        {
            if (isEnabled)
            {
                spawnTimer.Tick();
            }
        }

        public void EnableSpawner(bool enable)
        {
            isEnabled = enable;
        }

        public void SpawnCustomer()
        {
            BarChair chair = BarManager.Instance.GetChair();

            if (chair && !IsDayCompleted)
            {
                CustomerData customerData = customerLevelData[index++];
                GameObject go = Instantiate(customerData.customerPrefab, spawnPoint.position, Quaternion.identity);
                BarCustomer newCustomer = go.GetComponent<BarCustomer>();
                newCustomer.name = $"{customerData.customerProfile} Customer_" + Time.time.ToString("F2");

                newCustomer.SetChair(chair);
            }
        }

        public void DespawnCustomer(BarCustomer customer)
        {
            customer.MoveTo(spawnPoint.position, () => Destroy(customer.gameObject));
        }
    }
}