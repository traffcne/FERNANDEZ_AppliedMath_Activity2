using System;
using UnityEngine;

public class Player : MonoBehaviour
{
    public float bulletSpeed = 5f;
    public float playerSpeed = 3f;
    public float firingDegrees;
    public float numOfBullets = 4f;
    
    public bool isRunning = true;

    public Missile missilePrefab;

    private Vector3 targetDirection = Vector3.zero;
    void Start()
    {
        InvokeRepeating("LaunchMissile", 0, 2f);
    }

    void Update()
    {
        this.transform.position += new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical")) * Time.deltaTime * playerSpeed;
    }

    void LaunchMissile()
    {
        float angleChange = 360 / numOfBullets;

        Vector3 target = new Vector3(Mathf.Cos(firingDegrees * Mathf.Deg2Rad), Mathf.Sin(firingDegrees * Mathf.Deg2Rad), 0);
        targetDirection = target - transform.position;

        for (int i = 0; i < 4; i++)
        {
            Missile m = Instantiate(missilePrefab, new Vector3(i * 2.0f, 0, 0), Quaternion.identity);
            m.transform.position = this.transform.position;
            m.direction = targetDirection;
        }
           
        if (firingDegrees < 360f)
        {
            firingDegrees += angleChange;
        }
        else if (firingDegrees >= 360f)
        {
            firingDegrees = 90f;
        }
    }
}
