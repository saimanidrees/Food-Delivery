using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Animations.Rigging;

public class CharacterRigHandler : MonoBehaviour
{
    [Header("IKRefs")]
    [SerializeField] RigBuilder rigBuilder = null;
    [SerializeField] TwoBoneIKConstraint leftHandIK = null;
    [SerializeField] TwoBoneIKConstraint rightHandIK = null;
    [SerializeField] TwoBoneIKConstraint leftFootIK = null;
    [SerializeField] TwoBoneIKConstraint rightFootIK = null;
    [SerializeField] MultiAimConstraint spineMultiAimConstraint = null;

    //[Header("<RagDollSettings")]
    //[SerializeField] Transform rigsParentTrans = null;
    //[SerializeField] bool isProjectionOn = true;

    //[Header("Debug/Testing")]
    //[SerializeField] Rigidbody mainBodyRb = null;
    //[SerializeField] Collider mainBodyCol = null;
    //[SerializeField] Collider[] bodyColliders = null;
    //[SerializeField] Rigidbody[] bodyRbs = null;
    //[SerializeField] CharacterJoint[] bodyjoints = null;
    //[SerializeField] Animator animator = null;
    //[SerializeField] bool initializeForRagDoll = false;
    //[SerializeField] bool isRagDoll = true;

    #region SettersGetters
    public RigBuilder RigBuilder => rigBuilder;
    public TwoBoneIKConstraint LeftHandIK => leftHandIK;
    public TwoBoneIKConstraint RightHandIK => rightHandIK;
    public TwoBoneIKConstraint LeftFootIK => leftFootIK;
    public TwoBoneIKConstraint RightFootIK => rightFootIK;
    public MultiAimConstraint SpineMultiAimConstraint => spineMultiAimConstraint;
    //public bool IsRagDoll => isRagDoll;

    #endregion

    //public void InitializeForRagDoll(Rigidbody _rb, Collider _col, Animator _animator)
    //{
    //    mainBodyRb = _rb;
    //    mainBodyCol = _col;
    //    animator = _animator;
    //    bodyColliders = rigsParentTrans.GetComponentsInChildren<Collider>();
    //    bodyRbs = rigsParentTrans.GetComponentsInChildren<Rigidbody>();
    //    bodyjoints = rigsParentTrans.GetComponentsInChildren<CharacterJoint>();
    //    foreach (var joint in bodyjoints)
    //    {
    //        joint.enableProjection = true;
    //    }
    //    //initializeForRagDoll = true;
    //    //isRagDoll = true;
    //    //SetRagDoll(false);
    //}
    //[Button]
    //public void SetRagDoll(bool value)
    //{
    //    if (!initializeForRagDoll) return;

    //    if (value == isRagDoll)
    //        return;

    //    isRagDoll = value;

    //    if (isRagDoll)
    //    {
    //        animator.enabled = false;
    //        mainBodyRb.isKinematic = true;
    //        mainBodyCol.enabled = false;

    //        foreach (Collider _col in bodyColliders)
    //        {
    //            _col.enabled = true;
    //        }
    //        foreach (Rigidbody _rb in bodyRbs)
    //        {
    //            _rb.isKinematic = false;
    //        }
    //    }
    //    else
    //    {
    //        AlignToRagdollPose();
    //        animator.enabled = true;
    //        mainBodyRb.isKinematic = false;
    //        mainBodyCol.enabled = true;

    //        foreach (Collider _col in bodyColliders)
    //        {
    //            _col.enabled = false;
    //        }
    //        foreach (Rigidbody _rb in bodyRbs)
    //        {
    //            _rb.isKinematic = true;
    //        }
    //    }

    //}
    //void AlignToRagdollPose()
    //{
    //    // Find the main ragdoll body bone (usually hips or chest)
    //    Transform hips = rigsParentTrans; // You should add a way to reference this
    //    if (hips == null) return;

    //    // Move NPC root to match ragdoll's hips position
    //    Vector3 hipBoneOriginalPos = hips.position;
    //    transform.position = hips.position;
    //    hips.position = hipBoneOriginalPos;
    //    // Optional: match rotation too, if needed
    //    Vector3 forward = hips.forward;
    //    forward.y = 0; // Keep only horizontal rotation
    //    if (forward.sqrMagnitude > 0.01f)
    //    {
    //        transform.rotation = Quaternion.LookRotation(forward);
    //    }
    //}
}
