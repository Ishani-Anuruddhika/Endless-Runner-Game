using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyPassedObstacle : MonoBehaviour
{
    public float destoryDistance = 10f;

    private void Update()
    {
        if (transform.position.z < Camera.main.transform.position.z - destoryDistance)
        {
            Destroy(gameObject);
        }
    }

}
