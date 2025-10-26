using UnityEngine;

public class SceneInitialization : MonoBehaviour
{
    [SerializeField]
    private Transform levelPrefab;
    
    [SerializeField]
    private PlayerControl playerPrefab;

    private void Awake()
    {
        PlayerControl playerControl = Instantiate(playerPrefab);
    }
}
