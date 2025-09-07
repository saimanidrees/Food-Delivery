using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations.Rigging;

public class VehicleSeatInfoBase : MonoBehaviour
{
    [TitleGroup("Refs"), SerializeField] Transform vehicleSeatPosTrans = null;
    [TitleGroup("Refs"), SerializeField] Transform leftHandPosTrans = null;
    [TitleGroup("Refs"), SerializeField] Transform rightHandPosTrans = null;
    [TitleGroup("Refs"), SerializeField] Transform leftFootPosTrans = null;
    [TitleGroup("Refs"), SerializeField] Transform rightFootPosTrans = null;

    [TitleGroup("Debug"), SerializeField] CharacterRigHandler currentCharacterRigHandler = null;

    public Transform VehicleSeatPosTrans => vehicleSeatPosTrans;
    public Transform LeftHandPosTrans => leftHandPosTrans;
    public Transform RightHandPosTrans => rightHandPosTrans;
    public Transform LeftFootPosTrans => leftFootPosTrans;
    public Transform RightFootPosTrans => rightFootPosTrans;

    public virtual void AssignSeatAndSetIK(Transform transform, CharacterRigHandler characterRigHandler)
    {
        transform.parent = vehicleSeatPosTrans;
        transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
        StartCoroutine(SetIKCoroutine(characterRigHandler));
    }
    public virtual void ReleaseSeatAndSetIK()
    {
        StartCoroutine(ReleaseSeatCoroutine());
    }
    IEnumerator SetIKCoroutine(CharacterRigHandler characterRigHandler)
    {
        if (characterRigHandler.RigBuilder)
        {
            characterRigHandler.RigBuilder.enabled = false;

            SetIK(LeftHandPosTrans, characterRigHandler.LeftHandIK, 1);
            SetIK(RightHandPosTrans, characterRigHandler.RightHandIK, 1);
            SetIK(LeftFootPosTrans, characterRigHandler.LeftFootIK, 1);
            SetIK(RightFootPosTrans, characterRigHandler.RightFootIK, 1);

            yield return null;
            characterRigHandler.RigBuilder.enabled = true;
            characterRigHandler.RigBuilder.Build();
            currentCharacterRigHandler = characterRigHandler;
            yield return null;
        }
    }

    IEnumerator ReleaseSeatCoroutine()
    {
        if (currentCharacterRigHandler.RigBuilder == null) yield break;

        currentCharacterRigHandler.RigBuilder.enabled = false;

        SetIK(LeftHandPosTrans, currentCharacterRigHandler.LeftHandIK, 0);
        SetIK(RightHandPosTrans, currentCharacterRigHandler.RightHandIK, 0);
        SetIK(LeftFootPosTrans, currentCharacterRigHandler.LeftFootIK, 0);
        SetIK(RightFootPosTrans, currentCharacterRigHandler.RightFootIK, 0);

        yield return null;
        currentCharacterRigHandler.RigBuilder.enabled = true;
        currentCharacterRigHandler.RigBuilder.Build();
        currentCharacterRigHandler = null;
        yield return null;
    }
    void SetIK(Transform objTrans, TwoBoneIKConstraint twoBoneIKConstraint, float weightValue)
    {
        if (objTrans)
        {
            twoBoneIKConstraint.data.target.SetParent(objTrans);
            twoBoneIKConstraint.data.target.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
            twoBoneIKConstraint.weight = weightValue;
        }
    }




}
