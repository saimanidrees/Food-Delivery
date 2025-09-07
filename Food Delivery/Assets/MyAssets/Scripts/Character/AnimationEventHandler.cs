using JetBrains.Annotations;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[Serializable]
public class IntUnityEvent : UnityEvent<int> { }
public class AnimationEventHandler : MonoBehaviour
{
    [SerializeField] UnityEvent IsInAttackEvent = null;
    [SerializeField] UnityEvent AttackCompletedEvent = null;
    [SerializeField] UnityEvent LandOnGroundEvent = null;
    [SerializeField] UnityEvent LeftFootEvent = null;
    [SerializeField] UnityEvent RightFootEvent = null;
    [SerializeField] IntUnityEvent SetAttackTriggerEvent = null;

    public void IsInAttack()
    {
        IsInAttackEvent?.Invoke();
    }
    public void AttackCompleted()
    {
        AttackCompletedEvent?.Invoke();
    }
    public void LandOnGround()
    {
        SoundManager.Instance?.PlayAudioSource(SoundManager.Instance.landSound);
        LandOnGroundEvent?.Invoke();
    }
    public void SetAttackTrigger(int index)
    {
        SetAttackTriggerEvent?.Invoke(index);
    }
    public void LeftFoot()
    {
        //MyCustomLogs.Write("LeftFoot");
        LeftFootEvent?.Invoke();
    }
    public void RightFoot()
    {
        //MyCustomLogs.Write("RightFoot");
        RightFootEvent?.Invoke();
    }
}
