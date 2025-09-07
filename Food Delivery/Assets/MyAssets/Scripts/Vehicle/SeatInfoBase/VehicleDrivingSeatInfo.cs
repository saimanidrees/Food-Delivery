using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VehicleDrivingSeatInfo : VehicleSeatInfoBase
{
    public override void AssignSeatAndSetIK(Transform playerTrans, CharacterRigHandler characterRigHandler)
    {
        base.AssignSeatAndSetIK(playerTrans, characterRigHandler);
    }
    public override void ReleaseSeatAndSetIK()
    {
        base.ReleaseSeatAndSetIK();
    }

}
