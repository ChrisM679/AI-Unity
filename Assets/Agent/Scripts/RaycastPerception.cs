using System.Collections.Generic;
using UnityEngine;

public class RaycastPerception : Perception
{

    [SerializeField, Tooltip("The number of rays casted.")] int numRays = 1;

    public override GameObject[] GetGameObjects()
    {
        // create result list
        List<GameObject> result = new List<GameObject>();

        // get array of directions in circle
        Vector3[] directions = Utilities.GetDirectionsInCircle(numRays, fov);

        // iterate through directions
        foreach (var direction in directions)
        {
            GameObject go = GetGameObjectDirection(transform.rotation * direction);
        }
        // convert list to array
        return result.ToArray();
    }

    public override GameObject GetGameObjectDirection(Vector3 direction) 
    {
        // create ray from transform postion in the direction of (transform.rotation * direction)
        Ray ray = new Ray(transform.position, direction);
        if (Physics.Raycast(ray, out RaycastHit raycastHit, maxHalfAngle, layerMask))
        {
            // do not include ourselves
            if (raycastHit.collider.gameObject == gameObject) return null;
            // check for matching tag
            if (tagName == "" || raycastHit.collider.CompareTag(tagName))
            {
                // add game object to results
                if (debug) Debug.DrawRay(ray.origin, ray.direction * maxDistance, Color.red);
                Debug.DrawRay(ray.origin, ray.direction * raycastHit.distance, Color.red);
            }
        }
        else
        {
            Debug.DrawRay(ray.origin, ray.direction * maxHalfAngle, Color.green);
        }
    
        return null;
    
    }
    public override bool GetOpenDirection(ref Vector3 direction) 
    { 
        Vector3[] directions = Utilities.GetDirectionsInCircle(numRays, fov);

        foreach (var dir in directions)
        {
            GameObject go = GetGameObjectDirection(transform.rotation * dir);
            if (go == null)
            {
                direction = transform.rotation * dir;
                return true;
            }
        }
        return false;
    }

    private void OnDrawGizmos()
    {
        if (!debug) return;

        Vector3[] directions = Utilities.GetDirectionsInCircle(numRays, fov);
        foreach (var direction in directions)
        {
            Gizmos.color = debugColor;
            Gizmos.DrawRay(transform.position, transform.rotation * direction * maxHalfAngle);
        }
    }

}
