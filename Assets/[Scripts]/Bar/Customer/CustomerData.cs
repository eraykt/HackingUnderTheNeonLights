using UnityEngine;

[CreateAssetMenu(fileName = "CustomerData", menuName = "Customer/CustomerData")]
public class CustomerData : ScriptableObject
{
    public GameObject customerPrefab;
    public CustomerProfile customerProfile;
    

    public enum CustomerProfile
    {
        Low,
        Medium,
        High,
        Vip,
        Corp,
        Government
    }
}
