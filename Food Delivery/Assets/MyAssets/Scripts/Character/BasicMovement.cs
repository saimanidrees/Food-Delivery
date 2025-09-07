using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BasicMovement : MonoBehaviour
{
    [SerializeField] float movementSpeed = 3;
    [SerializeField] float rotationSpeeds = 500;

    [SerializeField] Vector3 movementValue = Vector3.zero;
    [SerializeField] Vector3 rotationValue = Vector3.zero;

    public void Movement(Vector3 movementDir)
    {
        movementValue = movementDir;
        //movementValue.y = -2;
    }
    public void Rotation(Vector3 movementDir)
    {
        Vector3 dir = movementDir;
        rotationValue = dir;
        rotationValue.y = 0;

    }
    private void FixedUpdate()
    {
        if (movementValue.magnitude > 0.1f)
        {
            //transform.Translate(movementSpeed * Time.deltaTime * movementValue);
            transform.position += (movementSpeed * Time.deltaTime * movementValue);
        }

        if (rotationValue.magnitude > 0)
        {
            transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(rotationValue, Vector3.up), rotationSpeeds * Time.deltaTime);
        }
    }

}
