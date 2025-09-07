using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum NatureElementType
{
    Solid,
    Fire,
    Thunder,
    Ice,
    Water,
    Slash,
    Bite,
}

public interface IDamagableInterface
{
    void TakeDamage(float damageValue, Vector3 hitPoint, NatureElementType hitElement, float stunDuration);
}
