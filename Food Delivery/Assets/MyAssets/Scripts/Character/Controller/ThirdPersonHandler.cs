using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class ThirdPersonHandler : PlayerBehaviourBase
{
    //[Header("<============ThirdPerson=============>")]
    [Header("<============Debug/Testing=============>")]
    Tween currentTween;
    float _SprintSpeed => MyCharacterController.Instance._HeroStats.sprintSpeed;



    public override void OnEnable()
    {
        _CurrentMovementSpeed = playerMovementSpeed;
        base.OnEnable();
    }
    public override void OnDisable()
    {
        _CurrentMovementSpeed = playerMovementSpeed;

        base.OnDisable();
    }
    public override void UpdateMovmementAnimation()
    {
        base.UpdateMovmementAnimation();
    }
    public override void HandlerGravity()
    {
        base.HandlerGravity();
    }

    public override void Movement()
    {
        if (_StopMovement)
            return;

        Vector3 dir = _MainCamera.transform.forward * MoveInput.y + _MainCamera.transform.right * MoveInput.x; ;
      
        dir.Normalize();
        dir.y = _GravityOffsetValue;
        _CharacterController.Move(_CurrentMovementSpeed * Time.deltaTime * dir);
        base.Movement();
    }
    public override void RootMovement(Vector3 deltaPos)
    {
        Vector3 dir = deltaPos * _CurrentMovementSpeed;
        dir.y = _GravityOffsetValue;
        //Vector3 dir = _MainCamera.transform.forward * deltaPos.z + _MainCamera.transform.right * deltaPos.x; ;

        //dir.Normalize();
        //dir.y = _GravityOffsetValue;
        _CharacterController.Move(Time.fixedDeltaTime * dir);

        base.RootMovement(deltaPos);
    }
    public override void Rotation()
    {

        if (_StopRotation)
            return;

        Vector3 dir = _MainCamera.transform.forward * MoveInput.y + _MainCamera.transform.right * MoveInput.x;

        dir.y = 0f;
        dir.Normalize();
        RotationToTarget(dir);
        base.Rotation();
    }
    public override void RotationToTarget(Vector3 targetDir)
    {
        base.RotationToTarget(targetDir);
    }




}
