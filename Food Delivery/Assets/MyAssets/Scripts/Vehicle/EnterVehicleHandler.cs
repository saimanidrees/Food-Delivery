using Gley.TrafficSystem;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class EnterVehicleHandler : MonoBehaviour
{
    [Header("<============EnterVehicleHandler=============>")]
    [SerializeField] LayerMask vehicleDetectionLayer;
    [SerializeField] Vector3 dectectionStartOffset = Vector3.up;
    [SerializeField] Vector3 boxColliderSize = Vector3.one;
    [SerializeField] bool isInitialize = false;
    [SerializeField] Collider[] colliders = new Collider[3];

    private void Start()
    {
        StartCoroutine(DetectVehicleWithRaycastCoroutine());
        isInitialize = true;
    }
    void OnEnable()
    {
        if (isInitialize)
        {
            StartCoroutine(DetectVehicleWithRaycastCoroutine());
        }
    }
    IEnumerator DetectVehicleWithRaycastCoroutine()
    {
        while (isActiveAndEnabled)
        {
            EnterVehicleComponent enterVehicleComponent = null;

            Vector3 center = transform.position + (transform.forward * dectectionStartOffset.z) + (transform.right * dectectionStartOffset.x) + (transform.up * dectectionStartOffset.y);
            int noOfCollidersDetected = Physics.OverlapBoxNonAlloc(center, boxColliderSize, colliders, Quaternion.LookRotation(transform.forward, Vector3.up), vehicleDetectionLayer);

            if (noOfCollidersDetected > 0)
            {
                for (int i = 0; i < noOfCollidersDetected; i++)
                {
                    if (colliders[i].TryGetComponent(out enterVehicleComponent)) { break; }
                }
            }

            EnterExitVehicleManager.Instance.VehicleDetected(enterVehicleComponent);

            yield return new WaitForSeconds(0.1f);
        }
    }
    private void OnDrawGizmos()
    {
        if (isActiveAndEnabled)
        {
            Vector3 center = transform.position + (transform.forward * dectectionStartOffset.z) + (transform.right * dectectionStartOffset.x) + (transform.up * dectectionStartOffset.y);
            Gizmos.DrawWireCube(center, boxColliderSize);
        }
    }
}
