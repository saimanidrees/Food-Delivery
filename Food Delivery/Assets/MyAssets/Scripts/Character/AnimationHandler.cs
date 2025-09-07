using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum SitAnimationState
{
    None = 0,
    standToSitIdle = 1,
    sitIdle = 2,
    sitAimIdle = 3,
    sitCarDrive = 4
}

public enum AnimationIBaseStateType
{
    None = 0,
    stand = 1,
    sit = 2,
    lay = 3
}

public class AnimationHandler : MonoBehaviour
{
    [Header("<-------References----------->")]
    [SerializeField] Animator animator = null;

    [Header("<-------InitialState----------->")]

    [SerializeField] SitAnimationState initialSitState;
    [SerializeField] AnimationIBaseStateType initialAnimationBaseStateType;
    [SerializeField] string initialUpperLayerAction = "None";

    // Start is called before the first frame update
    public void PlayActionLayerAnimation(string _sitAnimationState)
    {
        animator.Play(_sitAnimationState);
    }
    public void SetSitState(SitAnimationState sitState)
    {
        animator.SetInteger(nameof(sitState), (int)sitState);
    }
    public void SetAnimationIBaseStateType(AnimationIBaseStateType _animationIBaseStateType)
    {
        animator.SetBool(_animationIBaseStateType.ToString(), true);
    }
    private void OnEnable()
    {
        PlayActionLayerAnimation(initialUpperLayerAction);
        SetSitState(initialSitState);
        SetAnimationIBaseStateType(initialAnimationBaseStateType);
    }

}
