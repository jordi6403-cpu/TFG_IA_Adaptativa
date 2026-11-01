using UnityEngine;

public class EnemyDetector : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float detectionRange = 5f;

    private bool playerDetected;
    
    void Update()
    {
        float distance = Vector3.Distance(transform.position, player.position);

        bool isPlayerInRange;

        if(distance <= detectionRange)
        {
            isPlayerInRange = true;
        }
        else
        {
            isPlayerInRange = false;
        }

        if(isPlayerInRange && !playerDetected)
        {
            playerDetected = true;
            Debug.Log("Player detected");
        }
        else if(!isPlayerInRange && playerDetected)
        {
            playerDetected = false;
            Debug.Log("Player lost");
        }
    }
}
