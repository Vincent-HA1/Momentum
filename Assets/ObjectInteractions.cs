using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectInteractions : MonoBehaviour
{
    [SerializeField] private LayerMask MovingPlatform;
    bool onPlatform;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        CheckForMovingPlatform();
        if (onPlatform)
        {
            transform.parent = GetMovingPlatform().transform;
        }
        else
        {
            transform.parent = null;
        }
    }


    private void CheckForMovingPlatform()
    {
        Vector3 positionToCheck = new Vector3(transform.position.x, transform.position.y + -0.5f, transform.position.z);
        onPlatform = Physics.CheckSphere(positionToCheck, 0.1f, MovingPlatform, QueryTriggerInteraction.Ignore);
    }

    private Transform GetMovingPlatform()
    {
        Vector3 positionToCheck = new Vector3(transform.position.x, transform.position.y + -0.5f, transform.position.z);
        Collider[] colliders = Physics.OverlapSphere(positionToCheck, 0.1f, MovingPlatform, QueryTriggerInteraction.Ignore);
        return colliders[0].transform;
    }
}
