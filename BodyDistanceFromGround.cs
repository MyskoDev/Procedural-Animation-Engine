using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BodyDistanceFromGround : MonoBehaviour
{
    public float bodyDistanceFromGround = 1.5f;

    private RaycastHit ground;

    void Update()
    {
        if(Physics.Raycast(transform.position, Vector3.down, out ground))
        {
            Debug.DrawLine(transform.position, ground.point, Color.green);

            transform.position = new Vector3(transform.position.x, ground.point.y + bodyDistanceFromGround, transform.position.z);
        }
    }
}
