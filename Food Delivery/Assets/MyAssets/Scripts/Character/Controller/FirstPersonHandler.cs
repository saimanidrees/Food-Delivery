using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FirstPersonHandler : PlayerBehaviourBase
{

    public override void OnEnable()
    {
        _CurrentMovementSpeed = playerMovementSpeed;
    }
    public override void OnDisable()
    {
    }

    public override void HandlerGravity()
    {
        base.HandlerGravity();
    }
    public override void Movement()
    {
        if (_StopMovement)
            return;

        Vector3 dir = _MainCamera.transform.forward * MoveInput.y + _MainCamera.transform.right * MoveInput.x;
        
        dir.Normalize();
        dir.y = _GravityOffsetValue;
        _CharacterController.Move((_CurrentMovementSpeed) * Time.deltaTime * dir);
        base.Movement();
    }
    public override void RootMovement(Vector3 deltaPos)
    {
        base.RootMovement(deltaPos);
    }
    public override void Rotation()
    {
        Vector3 dir = _MainCamera.transform.forward;
        dir.y = 0;
        //Quaternion targetRotation = Quaternion.Euler(_MainCamera.transform.eulerAngles.y * Vector3.up);
        //transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, playerRotationSpeed * Time.unscaledDeltaTime);
        RotationToTarget(dir);
        base.Rotation();
    }
    public override void RotationToTarget(Vector3 targetDirection)
    {
        base.RotationToTarget(targetDirection);
    }

}
