using System;
using UnityEngine;

public class CrossProductExample : MonoBehaviour
{
    private void OnDrawGizmos()
    {
        Vector3 laserStart = transform.position;
        Vector3 laserDir = transform.forward;
    }

    
    if (Physics.Raycast(laserStart,laserDir, out RaycastHit hitinfo))
    {
        Vector3 hitPos = hitInfo.point;
        Vector3 up = ;
        Vector3 right = ;
        Vector3 forward = ;
        
        //lsaser
        Gizmos.color = Color.magenta;
        Gizmos.DrawLine(laserStart, hitPos);

        Gizmos.color = Color.green;
        Gizmos.DrawLine(hitPos.up);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}