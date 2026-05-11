using UnityEngine;
using UnityEngine.SceneManagement;
using static UnityEngine.GraphicsBuffer;

public class PowerUp : MonoBehaviour
{
    [SerializeField] private Transform playerLoc;
    [SerializeField] private float pickupRange = 2;
    public Player playRef;
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (playerLoc == null) return;

        var distanceVector = playerLoc.position - this.transform.position;

        if (distanceVector.magnitude < pickupRange)
        {
            //increase bullets
            playRef.numOfBullets++;
            gameObject.SetActive(false);
        }
    }
}
